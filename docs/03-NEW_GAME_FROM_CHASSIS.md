# Creating a New Game From Chassis

This document outlines the step-by-step developer guidelines to spawn a brand new gameplay module inside the **GameFactoryChassis** framework without modifying the core chassis code.

---

## 🛠️ Step 1: Directory Structure

Every new game mechanic module must live entirely under its own subfolder in `Assets/_Game`. Do not touch `Assets/_Chassis`.

Create the following layout:
```
Assets/_Game/YourNewMechanic/
├── Scripts/
│   ├── YourMechanicController.cs
│   └── YourMechanicEvents.cs (Optional)
├── Prefabs/
│   └── YourMechanicSceneRoot.prefab (Optional)
└── Game.YourNewMechanic.asmdef
```

### Assembly Definition (.asmdef)
Your new Assembly Definition must reference the Chassis assemblies:
* `Chassis.Core` (Required for lifecycle, ServiceLocator, and EventBus)
* `Chassis.Juice` (Optional, if triggering custom particles or audio)
* `Chassis.UI` (Optional, if interacting with visual controllers)

---

## 🔄 Step 2: Implementing `IGameMechanic`

Every game module must implement the `IGameMechanic` contract located under `Chassis.Core`. This contract binds the mechanic into the global lifecycle of `GameManager` (Transitions: `MainMenu` → `Playing` → `LevelEnd`).

Here is a boiler-plate template for a new game mechanic:

```csharp
using UnityEngine;
using Chassis.Core;
using Chassis.Juice; // If using juice presets

namespace Game.YourNewMechanic
{
    public class YourNewMechanicController : MonoBehaviour, IGameMechanic
    {
        private LevelData _levelData;
        private bool _isPlaying;
        private float _timeStarted;
        private int _score;

        public void Initialize(LevelData levelData)
        {
            _levelData = levelData;
            _isPlaying = false;
            _score = 0;

            // 1. Clean up old game state
            ClearScene();

            // 2. Parse configuration from JSON
            var config = JsonUtility.FromJson<YourLevelConfig>(levelData.jsonData);

            // 3. Spawn objects or setup puzzle board
            SetupBoard(config);

            Debug.Log($"[NewMechanic] Initialized level: {levelData.levelId}");
        }

        public void StartLevel()
        {
            _isPlaying = true;
            _timeStarted = Time.time;
        }

        public void Tick(float dt)
        {
            if (!_isPlaying) return;

            // Handle your custom input and gameplay logic here
            HandleInput();
        }

        public void EndLevel(LevelResult result)
        {
            _isPlaying = false;
            ClearScene();
        }

        private void HandleInput()
        {
            // Detect user interactions...
        }

        private void CompleteLevel()
        {
            _isPlaying = false;

            var result = new LevelResult
            {
                levelId = _levelData.levelId,
                isSuccess = true,
                score = _score,
                duration = Time.time - _timeStarted
            };

            // Publish completed event to trigger Win Screen
            EventBus.Publish(new LevelCompletedEvent { result = result });
        }

        private void FailLevel(string reason)
        {
            _isPlaying = false;

            var result = new LevelResult
            {
                levelId = _levelData.levelId,
                isSuccess = false,
                score = _score,
                duration = Time.time - _timeStarted,
                failReason = reason
            };

            // Publish failed event to trigger Fail Screen
            EventBus.Publish(new LevelFailedEvent { result = result });
        }

        private void UpdateProgress(float ratio)
        {
            // Publish progress updates to update the HUD progress bar slider
            EventBus.Publish(new LevelProgressChangedEvent { progress = Mathf.Clamp01(ratio) });
        }

        private void ClearScene()
        {
            // Cleanup spawned assets
        }

        private void SetupBoard(YourLevelConfig config)
        {
            // Instantiation logic
        }
    }

    [System.Serializable]
    public class YourLevelConfig
    {
        // Define your custom JSON schema here
        public int objectCount;
        public float gameSpeed;
    }
}
```

---

## ⚡ Step 3: Architecture Integration & Events

To keep the codebase decoupled, your mechanic must never talk directly to UI screens or the GameManager. Instead, it must publish and subscribe to events via the global `EventBus`.

### Outgoing Events (Published by your Mechanic)

* **`LevelCompletedEvent`**: Informs `GameManager` to transit to the Win panel and updates the current level stats.
* **`LevelFailedEvent`**: Informs `GameManager` to transit to the Fail panel.
* **`LevelProgressChangedEvent`**: Informs `UIManager` to update the slider progress value (`0f` to `1f`).

### Incoming Events (Subscribed by your Mechanic)

If your mechanic supports standard features, listen to the following events:
* **`RequestShuffleEvent`**: Triggered when the user watches a rewarded ad to shuffle the layout.
* **`RequestExpandSlotsEvent`**: Triggered when the user expands their available slots (e.g., in grid or bar match games).

---

## 📦 Step 4: Hooking into GameManager

Once your controller class is compiled:

1. Open your main game bootstrap scene (e.g. `Main` or `Gameplay` scene).
2. Place a GameObject in the hierarchy and attach your `YourNewMechanicController` component.
3. Open `GameManager` config or the Bootstrapper component in the scene, and assign the game mechanic reference slot to your new controller.
4. Ensure your levels are saved under `Assets/_Content` as `LevelData` ScriptableObjects, and populate the `jsonData` field with your JSON schema payload.
