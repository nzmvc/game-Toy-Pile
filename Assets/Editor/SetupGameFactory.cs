#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Events;
using TMPro;
using Chassis.UI;
using Chassis.Core;
using Game.TileMatch;
using Chassis.Juice;

public class SetupGameFactory
{
    [MenuItem("GameFactory/Setup UI and Assets")]
    public static void RunSetup()
    {
        // 1. Ensure the Main scene is open
        var activeScene = EditorSceneManager.GetActiveScene();
        if (activeScene.name != "Main")
        {
            EditorSceneManager.OpenScene("Assets/Main.unity");
            activeScene = EditorSceneManager.GetActiveScene();
        }

        // 2. Load font asset and theme asset early to use during hierarchy creation
        var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/_Content/Fonts/Fredoka-Regular SDF.asset");
        var theme = AssetDatabase.LoadAssetAtPath<UITheme>("Assets/_Content/MainUITheme.asset");
        if (theme != null && font != null)
        {
            theme.gameFont = font;
            EditorUtility.SetDirty(theme);
        }

        // 3. Find or Create Canvas
        var canvasGo = GameObject.Find("Canvas");
        if (canvasGo == null)
        {
            canvasGo = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080, 1920);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
        }

        // Ensure EventSystem exists
        var eventSystemGo = GameObject.Find("EventSystem");
        if (eventSystemGo == null)
        {
            eventSystemGo = new GameObject("EventSystem", typeof(UnityEngine.EventSystems.EventSystem), typeof(UnityEngine.EventSystems.StandaloneInputModule));
        }

        // Find UIManager in scene
        var uiManager = GameObject.FindAnyObjectByType<UIManager>();
        if (uiManager == null)
        {
            Debug.LogError("UIManager not found in scene! Make sure it is present.");
            return;
        }

        // Clear existing children of Canvas to start fresh and avoid overlaps
        var children = new List<GameObject>();
        foreach (Transform child in canvasGo.transform)
        {
            children.Add(child.gameObject);
        }
        foreach (var child in children)
        {
            GameObject.DestroyImmediate(child);
        }

        // Main Menu Panel (full screen stretch)
        var mainMenuPanelGo = new GameObject("MainMenuPanel", typeof(RectTransform));
        mainMenuPanelGo.transform.SetParent(canvasGo.transform, false);
        SetupStretch(mainMenuPanelGo);

        // Background Image (full screen stretch, child of MainMenuPanel so it deactivates in gameplay)
        var bgPanelGo = new GameObject("BackgroundPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        bgPanelGo.transform.SetParent(mainMenuPanelGo.transform, false);
        SetupStretch(bgPanelGo);
        bgPanelGo.transform.SetAsFirstSibling();
        var bgImage = bgPanelGo.GetComponent<Image>();
        bgImage.color = new Color(0.98f, 0.94f, 0.87f, 1f);

        var playBtn = CreateButton("PlayButton", mainMenuPanelGo.transform, "PLAY", 300f, 100f, font);
        SetupRect(playBtn.gameObject, new Vector2(300f, 100f), new Vector2(0f, -100f));
        UnityEventTools.AddPersistentListener(playBtn.onClick, uiManager.OnPlayClicked);

        var settingsBtn = CreateButton("SettingsButton", mainMenuPanelGo.transform, "SETTINGS", 160f, 60f, font);
        SetupRect(settingsBtn.gameObject, new Vector2(160f, 60f), new Vector2(0f, -300f));
        UnityEventTools.AddPersistentListener(settingsBtn.onClick, uiManager.OnOpenSettingsClicked);

        var streakText = CreateText("StreakText", mainMenuPanelGo.transform, "Streak: 0", 36f, font);
        SetupRect(streakText.gameObject, new Vector2(600f, 100f), new Vector2(0f, 300f));

        // HUD Panel (anchored top)
        var hudPanelGo = new GameObject("HUDPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        hudPanelGo.transform.SetParent(canvasGo.transform, false);
        var hudRect = SetupRect(hudPanelGo.gameObject, new Vector2(1080f, 250f), new Vector2(0f, 835f));
        hudRect.anchorMin = new Vector2(0.5f, 1f);
        hudRect.anchorMax = new Vector2(0.5f, 1f);
        var hudImage = hudPanelGo.GetComponent<Image>();
        hudImage.color = new Color(1f, 0.98f, 0.94f, 0.85f);

        var levelNoText = CreateText("LevelNoText", hudPanelGo.transform, "Level 1", 30f, font);
        SetupRect(levelNoText.gameObject, new Vector2(300f, 80f), new Vector2(-350f, 40f));

        var scoreText = CreateText("ScoreText", hudPanelGo.transform, "0", 40f, font);
        SetupRect(scoreText.gameObject, new Vector2(300f, 80f), new Vector2(350f, 40f));

        var progressBar = CreateSlider("ProgressBar", hudPanelGo.transform);
        SetupRect(progressBar.gameObject, new Vector2(600f, 30f), new Vector2(0f, -40f));

        var shuffleButton = CreateButton("ShuffleButton", hudPanelGo.transform, "Shuffle", 180f, 70f, font);
        SetupRect(shuffleButton.gameObject, new Vector2(180f, 70f), new Vector2(-200f, -120f));
        UnityEventTools.AddPersistentListener(shuffleButton.onClick, uiManager.OnShuffleClicked);

        var addSlotButton = CreateButton("AddSlotButton", hudPanelGo.transform, "+1 Slot", 180f, 70f, font);
        SetupRect(addSlotButton.gameObject, new Vector2(180f, 70f), new Vector2(200f, -120f));
        UnityEventTools.AddPersistentListener(addSlotButton.onClick, uiManager.OnAddSlotClicked);
        AddAdBadge(addSlotButton, font);

        // Win Panel (Full-screen dark overlay)
        var winPanelGo = new GameObject("WinPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        winPanelGo.transform.SetParent(canvasGo.transform, false);
        SetupStretch(winPanelGo);
        var winBgImage = winPanelGo.GetComponent<Image>();
        winBgImage.color = new Color(0f, 0f, 0f, 0.6f); // 60% opacity dark overlay

        // Win Dialog Box (Centered colored modal)
        var winDialogGo = new GameObject("DialogBox", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        winDialogGo.transform.SetParent(winPanelGo.transform, false);
        SetupRect(winDialogGo, new Vector2(850f, 1050f), Vector2.zero);
        var winImage = winDialogGo.GetComponent<Image>();
        winImage.color = new Color(0.3f, 0.75f, 0.45f, 0.95f);

        var winTitle = CreateText("WinTitle", winDialogGo.transform, "LEVEL COMPLETE", 48f, font);
        SetupRect(winTitle.gameObject, new Vector2(750f, 100f), new Vector2(0f, 320f));
        winTitle.color = Color.white;

        var winCoinsText = CreateText("WinCoinsText", winDialogGo.transform, "+0 Coins", 36f, font);
        SetupRect(winCoinsText.gameObject, new Vector2(750f, 80f), new Vector2(0f, 170f));
        winCoinsText.color = Color.white;

        var win2xButton = CreateButton("Win2xButton", winDialogGo.transform, "Double Reward", 320f, 80f, font);
        SetupRect(win2xButton.gameObject, new Vector2(320f, 80f), new Vector2(0f, -50f));
        UnityEventTools.AddPersistentListener(win2xButton.onClick, uiManager.OnWin2xClicked);
        AddAdBadge(win2xButton, font);

        var nextLevelButton = CreateButton("NextLevelButton", winDialogGo.transform, "Next Level", 320f, 80f, font);
        SetupRect(nextLevelButton.gameObject, new Vector2(320f, 80f), new Vector2(0f, -180f));
        UnityEventTools.AddPersistentListener(nextLevelButton.onClick, uiManager.OnNextLevelClicked);

        // Fail Panel (Full-screen dark overlay)
        var failPanelGo = new GameObject("FailPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        failPanelGo.transform.SetParent(canvasGo.transform, false);
        SetupStretch(failPanelGo);
        var failBgImage = failPanelGo.GetComponent<Image>();
        failBgImage.color = new Color(0f, 0f, 0f, 0.6f); // 60% opacity dark overlay

        // Fail Dialog Box (Centered colored modal)
        var failDialogGo = new GameObject("DialogBox", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        failDialogGo.transform.SetParent(failPanelGo.transform, false);
        SetupRect(failDialogGo, new Vector2(850f, 1050f), Vector2.zero);
        var failImage = failDialogGo.GetComponent<Image>();
        failImage.color = new Color(0.9f, 0.4f, 0.38f, 0.95f);

        var failTitle = CreateText("FailTitle", failDialogGo.transform, "LEVEL FAILED", 48f, font);
        SetupRect(failTitle.gameObject, new Vector2(750f, 100f), new Vector2(0f, 320f));
        failTitle.color = Color.white;

        var continueFailButton = CreateButton("ContinueFailButton", failDialogGo.transform, "Continue", 320f, 80f, font);
        SetupRect(continueFailButton.gameObject, new Vector2(320f, 80f), new Vector2(0f, -50f));
        UnityEventTools.AddPersistentListener(continueFailButton.onClick, uiManager.OnContinueFailClicked);
        AddAdBadge(continueFailButton, font);

        var retryButton = CreateButton("RetryButton", failDialogGo.transform, "Retry", 320f, 80f, font);
        SetupRect(retryButton.gameObject, new Vector2(320f, 80f), new Vector2(0f, -180f));
        UnityEventTools.AddPersistentListener(retryButton.onClick, uiManager.OnRetryClicked);

        // Settings Panel (Full-screen dark overlay)
        var settingsPanelGo = new GameObject("SettingsPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        settingsPanelGo.transform.SetParent(canvasGo.transform, false);
        SetupStretch(settingsPanelGo);
        var settingsBgImage = settingsPanelGo.GetComponent<Image>();
        settingsBgImage.color = new Color(0f, 0f, 0f, 0.6f); // 60% opacity dark overlay

        // Settings Dialog Box (Centered modal)
        var settingsDialogGo = new GameObject("DialogBox", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        settingsDialogGo.transform.SetParent(settingsPanelGo.transform, false);
        SetupRect(settingsDialogGo, new Vector2(850f, 850f), Vector2.zero);
        var settingsImage = settingsDialogGo.GetComponent<Image>();
        settingsImage.color = new Color(0.15f, 0.15f, 0.15f, 0.95f);

        var settingsTitle = CreateText("SettingsTitle", settingsDialogGo.transform, "SETTINGS", 36f, font);
        SetupRect(settingsTitle.gameObject, new Vector2(700f, 80f), new Vector2(0f, 250f));
        settingsTitle.color = Color.white;

        var soundToggle = CreateToggle("SoundToggle", settingsDialogGo.transform, "Sound", font);
        SetupRect(soundToggle.gameObject, new Vector2(250f, 50f), new Vector2(0f, 100f));

        var hapticsToggle = CreateToggle("HapticsToggle", settingsDialogGo.transform, "Haptic", font);
        SetupRect(hapticsToggle.gameObject, new Vector2(250f, 50f), new Vector2(0f, 0f));

        var privacyBtn = CreateButton("PrivacyButton", settingsDialogGo.transform, "Privacy Policy", 300f, 60f, font);
        SetupRect(privacyBtn.gameObject, new Vector2(300f, 60f), new Vector2(0f, -100f));
        UnityEventTools.AddPersistentListener(privacyBtn.onClick, uiManager.OnPrivacyPolicyClicked);

        var closeSettingsBtn = CreateButton("CloseSettingsButton", settingsDialogGo.transform, "Close", 200f, 60f, font);
        SetupRect(closeSettingsBtn.gameObject, new Vector2(200f, 60f), new Vector2(0f, -220f));
        UnityEventTools.AddPersistentListener(closeSettingsBtn.onClick, uiManager.OnCloseSettingsClicked);

        // Configure UIManager fields
        var serializedUI = new SerializedObject(uiManager);
        serializedUI.FindProperty("mainMenuPanel").objectReferenceValue = mainMenuPanelGo;
        serializedUI.FindProperty("hudPanel").objectReferenceValue = hudPanelGo;
        serializedUI.FindProperty("winPanel").objectReferenceValue = winPanelGo;
        serializedUI.FindProperty("failPanel").objectReferenceValue = failPanelGo;
        serializedUI.FindProperty("settingsPanel").objectReferenceValue = settingsPanelGo;

        serializedUI.FindProperty("streakText").objectReferenceValue = streakText;
        serializedUI.FindProperty("levelNoText").objectReferenceValue = levelNoText;
        serializedUI.FindProperty("scoreText").objectReferenceValue = scoreText;
        serializedUI.FindProperty("progressBar").objectReferenceValue = progressBar;
        serializedUI.FindProperty("shuffleButton").objectReferenceValue = shuffleButton;
        serializedUI.FindProperty("addSlotButton").objectReferenceValue = addSlotButton;

        serializedUI.FindProperty("winCoinsText").objectReferenceValue = winCoinsText;
        serializedUI.FindProperty("win2xButton").objectReferenceValue = win2xButton;
        serializedUI.FindProperty("continueFailButton").objectReferenceValue = continueFailButton;

        serializedUI.FindProperty("soundToggle").objectReferenceValue = soundToggle;
        serializedUI.FindProperty("hapticsToggle").objectReferenceValue = hapticsToggle;
        serializedUI.ApplyModifiedProperties();

        // 4. Setup UIThemeApplier
        var applier = canvasGo.GetComponent<UIThemeApplier>() ?? canvasGo.AddComponent<UIThemeApplier>();
        var serializedApplier = new SerializedObject(applier);
        serializedApplier.FindProperty("theme").objectReferenceValue = theme;

        // Populate lists in UIThemeApplier
        SetListProperty(serializedApplier.FindProperty("backgroundImages"), new List<Image> { bgImage });
        SetListProperty(serializedApplier.FindProperty("hudPanelImages"), new List<Image> { hudImage });
        SetListProperty(serializedApplier.FindProperty("primaryButtonImages"), new List<Image> { 
            playBtn.GetComponent<Image>(), 
            nextLevelButton.GetComponent<Image>(), 
            retryButton.GetComponent<Image>(), 
            closeSettingsBtn.GetComponent<Image>() 
        });
        SetListProperty(serializedApplier.FindProperty("secondaryButtonImages"), new List<Image> { 
            settingsBtn.GetComponent<Image>(), 
            shuffleButton.GetComponent<Image>(), 
            addSlotButton.GetComponent<Image>(), 
            win2xButton.GetComponent<Image>(), 
            continueFailButton.GetComponent<Image>(), 
            privacyBtn.GetComponent<Image>() 
        });
        SetListProperty(serializedApplier.FindProperty("winImages"), new List<Image> { winImage });
        SetListProperty(serializedApplier.FindProperty("failImages"), new List<Image> { failImage });

        SetListProperty(serializedApplier.FindProperty("themedTexts"), new List<TMP_Text> { 
            streakText, levelNoText, scoreText, winTitle, winCoinsText, failTitle, settingsTitle 
        });
        SetListProperty(serializedApplier.FindProperty("buttonTexts"), new List<TMP_Text> { 
            playBtn.GetComponentInChildren<TMP_Text>(),
            settingsBtn.GetComponentInChildren<TMP_Text>(),
            shuffleButton.GetComponentInChildren<TMP_Text>(),
            addSlotButton.GetComponentInChildren<TMP_Text>(),
            win2xButton.GetComponentInChildren<TMP_Text>(),
            nextLevelButton.GetComponentInChildren<TMP_Text>(),
            continueFailButton.GetComponentInChildren<TMP_Text>(),
            retryButton.GetComponentInChildren<TMP_Text>(),
            privacyBtn.GetComponentInChildren<TMP_Text>(),
            closeSettingsBtn.GetComponentInChildren<TMP_Text>(),
            soundToggle.GetComponentInChildren<TMP_Text>(),
            hapticsToggle.GetComponentInChildren<TMP_Text>()
        });
        serializedApplier.ApplyModifiedProperties();

        // Deactivate all panels in the Editor by default to keep the workspace clean
        hudPanelGo.SetActive(false);
        winPanelGo.SetActive(false);
        failPanelGo.SetActive(false);
        settingsPanelGo.SetActive(false);
        mainMenuPanelGo.SetActive(true);

        // 5. Physics walls setup
        var floor = GameObject.Find("Floor");
        if (floor != null)
        {
            floor.transform.position = new Vector3(0f, 0f, 0f);
            floor.transform.localScale = new Vector3(6.0f, 0.2f, 8.0f);
            if (floor.GetComponent<Collider>() == null) floor.AddComponent<BoxCollider>();

            SetupWall("wall_left", new Vector3(-3.05f, 1f, 0f), new Vector3(0.1f, 2f, 8.2f));
            SetupWall("Wall_Right", new Vector3(3.05f, 1f, 0f), new Vector3(0.1f, 2f, 8.2f));
            SetupWall("Wall_Back", new Vector3(0f, 1f, 4.05f), new Vector3(6.2f, 2f, 0.1f));
            SetupWall("Wall_Front", new Vector3(0f, 1f, -4.05f), new Vector3(6.2f, 2f, 0.1f));
        }

        // 6. GameConfig Setup
        var config = AssetDatabase.LoadAssetAtPath<GameConfig>("Assets/_Content/GameConfig.asset");
        if (config != null)
        {
            config.spawnRangeX = new Vector2(-2.2f, 2.2f);
            config.spawnRangeZ = new Vector2(-3.2f, 3.2f);
            config.spawnRangeY = new Vector2(4.0f, 10.0f);
            config.totalObjectsCurve = AnimationCurve.Linear(1f, 36f, 100f, 90f);
            config.typeCountCurve = AnimationCurve.Linear(1f, 5f, 100f, 15f);
            EditorUtility.SetDirty(config);
        }

        // 7. tilePrefabs expansion
        var mechanic = GameObject.FindAnyObjectByType<TileMatchMechanic>();
        if (mechanic != null)
        {
            var serializedMech = new SerializedObject(mechanic);
            var prefabsProp = serializedMech.FindProperty("tilePrefabs");
            prefabsProp.arraySize = 15;
            prefabsProp.GetArrayElementAtIndex(5).objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Low-Poly_Objects_Pack/Prefabs/URP/crown.prefab");
            prefabsProp.GetArrayElementAtIndex(6).objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Low-Poly_Objects_Pack/Prefabs/URP/bomb.prefab");
            prefabsProp.GetArrayElementAtIndex(7).objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Low-Poly_Objects_Pack/Prefabs/URP/soccer_boot.prefab");
            prefabsProp.GetArrayElementAtIndex(8).objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Low-Poly_Objects_Pack/Prefabs/URP/headphones.prefab");
            prefabsProp.GetArrayElementAtIndex(9).objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Low-Poly_Objects_Pack/Prefabs/URP/dice_blue.prefab");
            prefabsProp.GetArrayElementAtIndex(10).objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Low-Poly_Objects_Pack/Prefabs/URP/bitcoin.prefab");
            prefabsProp.GetArrayElementAtIndex(11).objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Low-Poly_Objects_Pack/Prefabs/URP/backpack.prefab");
            prefabsProp.GetArrayElementAtIndex(12).objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Low-Poly_Objects_Pack/Prefabs/URP/dynamite.prefab");
            prefabsProp.GetArrayElementAtIndex(13).objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Low-Poly_Objects_Pack/Prefabs/URP/piggy_bank.prefab");
            prefabsProp.GetArrayElementAtIndex(14).objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Low-Poly_Objects_Pack/Prefabs/URP/watering_can.prefab");
            serializedMech.ApplyModifiedProperties();
        }

        // 8. FailPreset sound & particles
        var failPreset = AssetDatabase.LoadAssetAtPath<JuicePreset>("Assets/_Content/FailPreset.asset");
        if (failPreset != null)
        {
            failPreset.audioClip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Casual Game Sounds U6/CasualGameSounds/DM-CGS-26.wav");
            
            // Create a simple pop particle and clone it as fail particle
            var popParticle = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Content/PopParticle.prefab");
            if (popParticle == null)
            {
                popParticle = CreateParticlePrefab("PopParticle", new Color(1f, 0.8f, 0.2f), 5f);
            }
            
            // Set it to matchPreset if matchPreset is null/empty
            var matchPreset = AssetDatabase.LoadAssetAtPath<JuicePreset>("Assets/_Content/MatchPreset.asset");
            if (matchPreset != null && matchPreset.particlePrefab == null)
            {
                matchPreset.particlePrefab = popParticle;
                EditorUtility.SetDirty(matchPreset);
            }

            var failParticle = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Content/FailParticle.prefab");
            if (failParticle == null)
            {
                failParticle = CreateParticlePrefab("FailParticle", new Color(0.9f, 0.1f, 0.1f), 3f);
            }
            failPreset.particlePrefab = failParticle;
            EditorUtility.SetDirty(failPreset);
        }

        // 9. Camera framing starter recommendation values (apply to scene and solid color background)
        var cameraGo = GameObject.Find("Main Camera");
        if (cameraGo != null)
        {
            cameraGo.transform.position = new Vector3(0f, 13.5f, -4.7f);
            cameraGo.transform.rotation = Quaternion.Euler(70f, 0f, 0f);
            var cam = cameraGo.GetComponent<Camera>();
            if (cam != null)
            {
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color(0.98f, 0.94f, 0.87f, 1f); // #FAF0DE cream
                cam.fieldOfView = 50f;

                // Reposition slots Slot_0..Slot_6 dynamically using ViewportPointToRay
                for (int i = 0; i < 7; i++)
                {
                    var slotGo = GameObject.Find($"Slot_{i}");
                    if (slotGo != null)
                    {
                        float x = Mathf.Lerp(0.14f, 0.86f, i / 6.0f);
                        float y = 0.12f;
                        Ray ray = cam.ViewportPointToRay(new Vector3(x, y, 0f));
                        Vector3 worldPos = ray.GetPoint(6f);
                        slotGo.transform.position = worldPos;
                        slotGo.transform.rotation = cam.transform.rotation;
                        EditorUtility.SetDirty(slotGo.transform);
                    }
                }
            }

            // Add CameraFramer (T-512) and configure it
            var framer = cameraGo.GetComponent<CameraFramer>() ?? cameraGo.AddComponent<CameraFramer>();
            var serializedFramer = new SerializedObject(framer);
            serializedFramer.FindProperty("floorHalfWidth").floatValue = 3.0f;
            serializedFramer.FindProperty("margin").floatValue = 1.1f;
            serializedFramer.ApplyModifiedProperties();
        }

        AssetDatabase.SaveAssets();
        EditorSceneManager.MarkSceneDirty(activeScene);
        EditorSceneManager.SaveScene(activeScene);
        Debug.Log("GameFactory: Setup completed successfully! All UI hierarchy built and references wired.");
    }

    private static void SetupWall(string name, Vector3 pos, Vector3 scale)
    {
        var wall = GameObject.Find(name);
        if (wall == null)
        {
            wall = new GameObject(name, typeof(BoxCollider));
        }
        wall.transform.position = pos;
        wall.transform.localScale = scale;
        if (wall.GetComponent<BoxCollider>() == null) wall.AddComponent<BoxCollider>();
        
        var renderer = wall.GetComponent<MeshRenderer>();
        if (renderer != null) renderer.enabled = false;
        var filter = wall.GetComponent<MeshFilter>();
        if (filter != null) GameObject.DestroyImmediate(filter);
    }

    private static void SetListProperty<T>(SerializedProperty listProp, List<T> items) where T : Object
    {
        listProp.ClearArray();
        for (int i = 0; i < items.Count; i++)
        {
            listProp.InsertArrayElementAtIndex(i);
            listProp.GetArrayElementAtIndex(i).objectReferenceValue = items[i];
        }
    }

    private static RectTransform SetupRect(GameObject go, Vector2 size, Vector2 anchoredPosition)
    {
        var rect = go.GetComponent<RectTransform>() ?? go.AddComponent<RectTransform>();
        rect.sizeDelta = size;
        rect.anchoredPosition = anchoredPosition;
        return rect;
    }

    private static RectTransform SetupStretch(GameObject go)
    {
        var rect = go.GetComponent<RectTransform>() ?? go.AddComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        return rect;
    }

    private static TextMeshProUGUI CreateText(string name, Transform parent, string textStr, float fontSize, TMP_FontAsset font)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var text = go.GetComponent<TextMeshProUGUI>();
        text.text = textStr;
        text.fontSize = fontSize;
        if (font != null) text.font = font;
        text.color = Color.black;
        text.alignment = TextAlignmentOptions.Center;
        return text;
    }

    private static Button CreateButton(string name, Transform parent, string labelText, float width, float height, TMP_FontAsset font)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        var img = go.GetComponent<Image>();
        img.color = Color.white;
        var btn = go.GetComponent<Button>();

        var textGo = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        textGo.transform.SetParent(go.transform, false);
        SetupStretch(textGo);
        var text = textGo.GetComponent<TextMeshProUGUI>();
        text.text = labelText;
        text.fontSize = 20;
        if (font != null) text.font = font;
        text.color = Color.black;
        text.alignment = TextAlignmentOptions.Center;

        SetupRect(go, new Vector2(width, height), Vector2.zero);
        return btn;
    }

    private static Toggle CreateToggle(string name, Transform parent, string labelText, TMP_FontAsset font)
    {
        var toggleGo = new GameObject(name, typeof(RectTransform), typeof(Toggle));
        toggleGo.transform.SetParent(parent, false);
        var toggle = toggleGo.GetComponent<Toggle>();

        var bgGo = new GameObject("Background", typeof(RectTransform), typeof(Image));
        bgGo.transform.SetParent(toggleGo.transform, false);
        var bgImage = bgGo.GetComponent<Image>();
        bgImage.color = Color.gray;
        SetupRect(bgGo, new Vector2(40, 40), Vector2.zero);

        var checkGo = new GameObject("Checkmark", typeof(RectTransform), typeof(Image));
        checkGo.transform.SetParent(bgGo.transform, false);
        var checkImage = checkGo.GetComponent<Image>();
        checkImage.color = Color.white;
        SetupRect(checkGo, new Vector2(30, 30), Vector2.zero);

        var labelGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        labelGo.transform.SetParent(toggleGo.transform, false);
        var label = labelGo.GetComponent<TextMeshProUGUI>();
        label.text = labelText;
        label.fontSize = 20;
        if (font != null) label.font = font;
        label.color = Color.white;
        SetupRect(labelGo, new Vector2(100, 40), new Vector2(80, 0));

        toggle.targetGraphic = bgImage;
        toggle.graphic = checkImage;
        return toggle;
    }

    private static Slider CreateSlider(string name, Transform parent)
    {
        var sliderGo = new GameObject(name, typeof(RectTransform), typeof(Slider));
        sliderGo.transform.SetParent(parent, false);
        var slider = sliderGo.GetComponent<Slider>();

        var bgGo = new GameObject("Background", typeof(RectTransform), typeof(Image));
        bgGo.transform.SetParent(sliderGo.transform, false);
        SetupStretch(bgGo);
        var bgImage = bgGo.GetComponent<Image>();
        bgImage.color = new Color(0.8f, 0.8f, 0.8f, 0.5f);

        var fillAreaGo = new GameObject("Fill Area", typeof(RectTransform));
        fillAreaGo.transform.SetParent(sliderGo.transform, false);
        SetupStretch(fillAreaGo);

        var fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
        fillGo.transform.SetParent(fillAreaGo.transform, false);
        var fillImage = fillGo.GetComponent<Image>();
        fillImage.color = Color.green;
        var fillRect = fillGo.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = new Vector2(0f, 1f);
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;

        slider.targetGraphic = bgImage;
        slider.fillRect = fillRect;
        slider.direction = Slider.Direction.LeftToRight;
        slider.minValue = 0f;
        slider.maxValue = 1f;
        return slider;
    }

    private static void AddAdBadge(Button button, TMP_FontAsset font)
    {
        var badgeGo = new GameObject("AdBadge", typeof(RectTransform), typeof(TextMeshProUGUI));
        badgeGo.transform.SetParent(button.transform, false);
        var rect = badgeGo.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(1f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(40, 30);
        rect.anchoredPosition = new Vector2(-20, -15);

        var text = badgeGo.GetComponent<TextMeshProUGUI>();
        text.text = "AD"; // Standard Latin characters 'AD' to prevent missing unicode symbol box '□'
        text.fontSize = 14;
        if (font != null) text.font = font;
        text.color = new Color(0.9f, 0.1f, 0.1f, 1f);
        text.alignment = TextAlignmentOptions.Center;
    }

    private static GameObject CreateParticlePrefab(string name, Color color, float speed)
    {
        var go = new GameObject(name, typeof(ParticleSystem));
        var ps = go.GetComponent<ParticleSystem>();
        var main = ps.main;
        main.duration = 1.0f;
        main.loop = false;
        main.startSpeed = speed;
        main.startSize = 0.25f;
        main.maxParticles = 50;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        var burst = new ParticleSystem.Burst(0.0f, 30);
        emission.SetBursts(new ParticleSystem.Burst[] { burst });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.5f;

        var colorModule = ps.colorOverLifetime;
        colorModule.enabled = true;
        var grad = new Gradient();
        grad.SetKeys(
            new GradientColorKey[] { new GradientColorKey(color, 0.0f), new GradientColorKey(color * 0.5f, 1.0f) },
            new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(0.0f, 1.0f) }
        );
        colorModule.color = new ParticleSystem.MinMaxGradient(grad);

        var path = $"Assets/_Content/{name}.prefab";
        var prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        GameObject.DestroyImmediate(go);
        return prefab;
    }

    [MenuItem("GameFactory/Verify Levels 1-30")]
    public static void VerifyLevels()
    {
        var config = AssetDatabase.LoadAssetAtPath<GameConfig>("Assets/_Content/GameConfig.asset");
        if (config == null)
        {
            Debug.LogError("GameConfig not found at Assets/_Content/GameConfig.asset!");
            return;
        }

        // Apply updated curves if not done
        config.totalObjectsCurve = AnimationCurve.Linear(1f, 36f, 100f, 90f);
        config.typeCountCurve = AnimationCurve.Linear(1f, 5f, 100f, 15f);
        EditorUtility.SetDirty(config);
        AssetDatabase.SaveAssets();

        int solvedCount = 0;
        string folderPath = "Assets/_Content/Levels";
        if (!System.IO.Directory.Exists(folderPath))
        {
            System.IO.Directory.CreateDirectory(folderPath);
        }

        for (int lvl = 1; lvl <= 30; lvl++)
        {
            DifficultyService.Parameters param = DifficultyService.GetParameters(lvl, config);
            bool levelCreated = false;

            for (int attempt = 0; attempt < 100; attempt++)
            {
                int seed = lvl + (attempt * 1000);
                TileMatchLevelConfig levelConfig = new TileMatchLevelConfig();
                levelConfig.items = GenerateVerifyItems(param.totalObjects, param.typeCount, seed);

                if (SolvabilityBot.IsSolvable(levelConfig, seed, config, out int moves))
                {
                    SaveVerifyLevelAsset(lvl, levelConfig, folderPath);
                    Debug.Log($"[Verification] Level {lvl} verified and saved! Seed: {seed}, Moves: {moves}, Total Objects: {param.totalObjects}, Type Count: {param.typeCount}");
                    levelCreated = true;
                    solvedCount++;
                    break;
                }
            }

            if (!levelCreated)
            {
                Debug.LogError($"[Verification] Level {lvl} could NOT be solved with the new curves!");
                return;
            }
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"[Verification] Solvability Bot successfully solved and saved 30/30 levels with new difficulty curves!");
    }

    private static List<TileItemConfig> GenerateVerifyItems(int totalObjects, int typeCount, int seed)
    {
        var random = new System.Random(seed);
        var items = new List<TileItemConfig>();

        for (int t = 1; t <= typeCount; t++)
        {
            items.Add(new TileItemConfig { typeId = t, count = 3 });
        }

        int remaining = totalObjects - (typeCount * 3);
        while (remaining > 0)
        {
            int randIndex = random.Next(0, typeCount);
            items[randIndex].count += 3;
            remaining -= 3;
        }

        return items;
    }

    private static void SaveVerifyLevelAsset(int levelId, TileMatchLevelConfig config, string folderPath)
    {
        string assetPath = $"{folderPath}/Level_{levelId}.asset";
        LevelData asset = AssetDatabase.LoadAssetAtPath<LevelData>(assetPath);
        bool isNew = false;

        if (asset == null)
        {
            asset = ScriptableObject.CreateInstance<LevelData>();
            isNew = true;
        }

        asset.levelId = levelId;
        asset.mechanicId = "tile_match";
        asset.difficulty = config.items.Count;
        asset.jsonData = JsonUtility.ToJson(config, true);

        if (isNew)
        {
            AssetDatabase.CreateAsset(asset, assetPath);
        }
        else
        {
            EditorUtility.SetDirty(asset);
        }
    }
}
#endif

