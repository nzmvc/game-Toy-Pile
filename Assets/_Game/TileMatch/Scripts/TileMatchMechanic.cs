using System.Collections.Generic;
using UnityEngine;
using Chassis.Core;
using Chassis.Juice;

namespace Game.TileMatch
{
    /// <summary>
    /// Core mechanic module for the Tile Match game.
    /// Implements IGameMechanic and handles key game loop ticks, interactions, and results generation.
    /// Spawns 3D physical primitives, listens to raycasted taps, feeds tiles to TileBar,
    /// applies explosive shockwaves on match pops, and publishes lifecycle events.
    /// </summary>
    public class TileMatchMechanic : MonoBehaviour, IGameMechanic
    {
        [Tooltip("The collection bar component handling slot placements and matches.")]
        [SerializeField] private TileBar tileBar;

        [Tooltip("Custom 3D prefabs to spawn for each typeId (index matches typeId - 1).")]
        [SerializeField] private List<GameObject> tilePrefabs = new List<GameObject>();

        // Dummy static fields to prevent IL2CPP linker from stripping these collider components on mobile builds
        private static BoxCollider _strippingPreventerBox;
        private static SphereCollider _strippingPreventerSphere;
        private static CapsuleCollider _strippingPreventerCapsule;

        private LevelData _levelData;
        private bool _isPlaying;
        private int _movesMade;
        private int _score;
        private float _timeStarted;
        private int _totalSpawnedCount;

        public int Score => _score;

        private readonly List<TileObject> _spawnedObjects = new List<TileObject>();

        public void Initialize(LevelData levelData)
        {
            _levelData = levelData;
            _movesMade = 0;
            _score = 0;
            _isPlaying = false;

            if (tileBar == null)
            {
                tileBar = FindAnyObjectByType<TileBar>();
            }

            var gameConfig = ServiceLocator.Get<GameConfig>();
            if (tileBar != null)
            {
                tileBar.Initialize(gameConfig != null ? gameConfig.maxBarSlots : 7);
            }
            else
            {
                Debug.LogWarning("[TileMatchMechanic] TileBar component not assigned or found in the scene.");
            }

            // Clean up any lingering objects from previous runs
            ClearSpawnedTiles();

            // Load and parse level configuration
            TileMatchLevelConfig config = ParseLevelConfig(levelData);

            // Spawn the physical objects
            SpawnLevelObjects(config);

            Debug.Log($"[TileMatchMechanic] Initialized mechanic for level: {_levelData.levelId} (Difficulty: {_levelData.difficulty})");
        }

        private void OnEnable()
        {
            EventBus.Register<RequestShuffleEvent>(OnRequestShuffle);
            EventBus.Register<RequestExpandSlotsEvent>(OnRequestExpandSlots);
        }

        private void OnDisable()
        {
            EventBus.Unregister<RequestShuffleEvent>(OnRequestShuffle);
            EventBus.Unregister<RequestExpandSlotsEvent>(OnRequestExpandSlots);
        }

        private void OnRequestShuffle(RequestShuffleEvent ev)
        {
            if (_isPlaying)
            {
                ShufflePile();
            }
        }

        private void OnRequestExpandSlots(RequestExpandSlotsEvent ev)
        {
            if (tileBar != null)
            {
                tileBar.ExpandMaxSlots(ev.newSlotCount);
            }
        }

        public void StartLevel()
        {
            _isPlaying = true;
            _timeStarted = Time.time;
            Debug.Log("[TileMatchMechanic] TileMatch Gameplay Loop Started!");
        }

        public void Tick(float dt)
        {
            // Handle player input (clicks / taps)
            if (Input.GetMouseButtonDown(0))
            {
                Debug.Log($"[TileMatchMechanic] Mouse Click detected! IsPlaying: {_isPlaying}");
                if (_isPlaying)
                {
                    HandleInput();
                }
            }

            if (!_isPlaying) return;

            // Editor simulation hooks to facilitate testing and validation
#if UNITY_EDITOR
            if (Input.GetKeyDown(KeyCode.W))
            {
                SimulateWin();
            }
            else if (Input.GetKeyDown(KeyCode.F))
            {
                SimulateFail();
            }
#endif
        }

        public void EndLevel(LevelResult result)
        {
            _isPlaying = false;
            ClearSpawnedTiles();
            Debug.Log($"[TileMatchMechanic] Tearing down level {result.levelId}. Result Success: {result.isSuccess}");
        }

        private void HandleInput()
        {
            if (Camera.main == null)
            {
                Debug.LogWarning("[TileMatchMechanic] Camera.main is null! Cannot cast raycast.");
                return;
            }

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            Debug.Log($"[TileMatchMechanic] Casting Ray from screen point: {Input.mousePosition}");
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Debug.Log($"[TileMatchMechanic] Raycast HIT: <b>{hit.collider.gameObject.name}</b> at position {hit.point}");
                TileObject tile = hit.collider.GetComponentInParent<TileObject>();
                if (tile != null)
                {
                    Debug.Log($"[TileMatchMechanic] Hit object contains TileObject. TypeId: {tile.TypeId}, IsCollected: {tile.IsCollected}");
                    if (!tile.IsCollected)
                    {
                        Debug.Log($"[TileMatchMechanic] Collecting valid Tile: <b>{tile.gameObject.name}</b>");
                        var gameConfig = ServiceLocator.Get<GameConfig>();
                        float flyDuration = gameConfig != null ? gameConfig.tileFlyDuration : 0.35f;

                    if (tileBar != null)
                    {
                        bool added = tileBar.TryAddTile(
                            tile,
                            flyDuration,
                            OnMatchPopped,
                            OnLevelFailed,
                            OnNearMiss
                        );

                        if (added)
                        {
                            _spawnedObjects.Remove(tile);
                            _movesMade++;

                            // Squash & stretch scale punch on selection
                            TweenHelper.PunchScale(JuicePlayer.Instance, tile.transform, new Vector3(-0.2f, 0.2f, -0.2f), 0.15f);

                            // Trigger click sfx/haptics via JuicePlayer
                            JuicePlayer.Instance.PlayClick(tile.transform.position);
                            
                            // Immediately check if pile is empty and bar is empty
                            CheckWinCondition();
                        }
                    }
                }
            }
        }
    }

        private void OnMatchPopped(TileObject t1, TileObject t2, TileObject t3)
        {
            // Calculate pop center position
            Vector3 popPos = Vector3.zero;
            int count = 0;
            if (t1 != null) { popPos += t1.transform.position; count++; }
            if (t2 != null) { popPos += t2.transform.position; count++; }
            if (t3 != null) { popPos += t3.transform.position; count++; }
            if (count > 0) popPos /= count;

            // Apply shockwave physics effect
            TriggerShockwave(popPos);

            // Trigger match pop particle, audio combo pitch, and haptic rumble
            JuicePlayer.Instance.PlayMatch(popPos);

            // Destroy matched tile game objects
            if (t1 != null) Destroy(t1.gameObject);
            if (t2 != null) Destroy(t2.gameObject);
            if (t3 != null) Destroy(t3.gameObject);

            // Update scores
            var gameConfig = ServiceLocator.Get<GameConfig>();
            int addedScore = gameConfig != null ? gameConfig.matchScore : 100;
            _score += addedScore;

            // Publish popping event to EventBus for visual/juice systems
            EventBus.Publish(new MatchPoppedEvent
            {
                typeId = t1 != null ? t1.TypeId : 0,
                popPosition = popPos,
                scoreAdded = addedScore
            });

            // Chassis-level score event (HUD listens to this, not the game-specific MatchPoppedEvent,
            // to keep Chassis.UI decoupled from Game.TileMatch — see AGENTS.md dependency direction)
            EventBus.Publish(new ScoreChangedEvent { newScore = _score, delta = addedScore });

            // Update progress level bar
            if (_totalSpawnedCount > 0 && tileBar != null)
            {
                float progress = 1f - ((float)(_spawnedObjects.Count + tileBar.ActiveCount) / _totalSpawnedCount);
                EventBus.Publish(new LevelProgressChangedEvent { progress = Mathf.Clamp01(progress) });
            }

            // Re-evaluate win condition after match popped
            CheckWinCondition();
        }

        private void OnNearMiss()
        {
            Debug.Log("[TileMatchMechanic] Near Miss (6/7 bar slots occupied) detected!");
            EventBus.Publish(new NearMissEvent());
        }

        private void OnLevelFailed()
        {
            _isPlaying = false;

            // Reset win streak on fail
            PlayerPrefs.SetInt("WinStreak", 0);
            PlayerPrefs.Save();

            var result = new LevelResult
            {
                levelId = _levelData.levelId,
                isSuccess = false,
                movesCount = _movesMade,
                score = _score,
                duration = Time.time - _timeStarted,
                failReason = "board_full"
            };

            Debug.Log("[TileMatchMechanic] Level failed: board full.");
            
            // Trigger fail juice preset
            Vector3 camCenter = Camera.main != null ? Camera.main.transform.position + Camera.main.transform.forward * 5f : Vector3.zero;
            JuicePlayer.Instance.PlayFail(camCenter);

            EventBus.Publish(new LevelFailedEvent { result = result });
        }

        private void CheckWinCondition()
        {
            if (_spawnedObjects.Count == 0 && (tileBar == null || tileBar.IsEmpty()))
            {
                _isPlaying = false;

                // Increment win streak on success
                int streak = PlayerPrefs.GetInt("WinStreak", 0) + 1;
                PlayerPrefs.SetInt("WinStreak", streak);
                PlayerPrefs.Save();

                var result = new LevelResult
                {
                    levelId = _levelData.levelId,
                    isSuccess = true,
                    movesCount = _movesMade,
                    score = _score,
                    duration = Time.time - _timeStarted
                };

                Debug.Log("[TileMatchMechanic] Level completed successfully!");

                // Trigger win victory juice preset
                Vector3 camCenter = Camera.main != null ? Camera.main.transform.position + Camera.main.transform.forward * 5f : Vector3.zero;
                JuicePlayer.Instance.PlayWin(camCenter);

                // Streak milestone: every N wins (default 5), a stronger camera shake marks the
                // occasion as more than "just another win" — Zeigarnik needs a felt checkpoint,
                // not only a silent counter (see 04-GDD.md Değişiklik Geçmişi).
                var gameConfig = ServiceLocator.Get<GameConfig>();
                int milestoneInterval = gameConfig != null ? gameConfig.streakMilestoneInterval : 5;
                if (milestoneInterval > 0 && streak % milestoneInterval == 0)
                {
                    float shakeStrength = gameConfig != null ? gameConfig.streakMilestoneCameraShakeStrength : 0.35f;
                    float shakeDuration = gameConfig != null ? gameConfig.streakMilestoneCameraShakeDuration : 0.35f;
                    JuicePlayer.Instance.ShakeCamera(shakeStrength, shakeDuration);
                    EventBus.Publish(new StreakMilestoneEvent { streak = streak });
                }

                EventBus.Publish(new LevelCompletedEvent { result = result });
            }
        }

        private void TriggerShockwave(Vector3 position)
        {
            var gameConfig = ServiceLocator.Get<GameConfig>();
            if (gameConfig == null) return;

            // Trigger camera shake proportional to pop impulse
            JuicePlayer.Instance.ShakeCamera(gameConfig.shockwaveCameraShakeStrength, gameConfig.shockwaveCameraShakeDuration);

            Collider[] colliders = Physics.OverlapSphere(position, gameConfig.shockwaveRadius);
            foreach (var hit in colliders)
            {
                Rigidbody rb = hit.GetComponent<Rigidbody>();
                if (rb != null && !rb.isKinematic)
                {
                    rb.AddExplosionForce(
                        gameConfig.shockwaveForce,
                        position,
                        gameConfig.shockwaveRadius,
                        gameConfig.shockwaveUpwardsModifier,
                        ForceMode.Impulse
                    );
                }
            }
        }

        private TileMatchLevelConfig ParseLevelConfig(LevelData levelData)
        {
            var config = new TileMatchLevelConfig();
            if (levelData != null && !string.IsNullOrEmpty(levelData.jsonData))
            {
                try
                {
                    config = JsonUtility.FromJson<TileMatchLevelConfig>(levelData.jsonData);
                }
                catch (System.Exception ex)
                {
                    Debug.LogError($"[TileMatchMechanic] Error parsing LevelConfig JSON: {ex.Message}");
                }
            }

            // Fallback content in case level data is missing/empty
            if (config.items == null || config.items.Count == 0)
            {
                config.items = new List<TileItemConfig>
                {
                    new TileItemConfig { typeId = 1, count = 6 },
                    new TileItemConfig { typeId = 2, count = 6 },
                    new TileItemConfig { typeId = 3, count = 6 }
                };
            }

            return config;
        }

        private void SpawnLevelObjects(TileMatchLevelConfig config)
        {
            Random.InitState(_levelData.levelId);

            var gameConfig = ServiceLocator.Get<GameConfig>();
            Vector2 rx = gameConfig != null ? gameConfig.spawnRangeX : new Vector2(-2f, 2f);
            Vector2 ry = gameConfig != null ? gameConfig.spawnRangeY : new Vector2(4f, 8f);
            Vector2 rz = gameConfig != null ? gameConfig.spawnRangeZ : new Vector2(-2f, 2f);

            _spawnedObjects.Clear();
            _totalSpawnedCount = 0;

            foreach (var itemConfig in config.items)
            {
                for (int i = 0; i < itemConfig.count; i++)
                {
                    GameObject go = null;
                    int index = itemConfig.typeId - 1;
                    bool isCustomPrefab = tilePrefabs != null && index >= 0 && index < tilePrefabs.Count && tilePrefabs[index] != null;

                    // If custom prefabs are pre-assigned in inspector, instantiate them
                    if (isCustomPrefab)
                    {
                        go = Instantiate(tilePrefabs[index]);
                    }
                    else
                    {
                        // Fallback primitive logic
                        PrimitiveType primitive = PrimitiveType.Cube;
                        switch (itemConfig.typeId % 4)
                        {
                            case 0: primitive = PrimitiveType.Cube; break;
                            case 1: primitive = PrimitiveType.Sphere; break;
                            case 2: primitive = PrimitiveType.Capsule; break;
                            case 3: primitive = PrimitiveType.Cylinder; break;
                        }
                        go = GameObject.CreatePrimitive(primitive);
                    }

                    go.name = $"Tile_{itemConfig.typeId}_{i}";

                    float px = Random.Range(rx.x, rx.y);
                    float py = Random.Range(ry.x, ry.y);
                    float pz = Random.Range(rz.x, rz.y);
                    go.transform.position = new Vector3(px, py, pz);
                    go.transform.rotation = Random.rotation;
                    
                    // Respect prefab scale if custom model is assigned, otherwise fallback to 2.2f for primitives
                    float scaleMultiplier = gameConfig != null ? gameConfig.tileScaleMultiplier : 2.8f;
                    if (isCustomPrefab)
                    {
                        go.transform.localScale = tilePrefabs[index].transform.localScale * scaleMultiplier;
                    }
                    else
                    {
                        go.transform.localScale = Vector3.one * 2.2f;
                    }

                    Rigidbody rb = go.GetComponent<Rigidbody>();
                    if (rb == null)
                    {
                        rb = go.AddComponent<Rigidbody>();
                    }
                    rb.mass = 1.0f;
                    rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

                    // If custom prefab doesn't have a collider (also check children), dynamic fallback
                    Collider col = go.GetComponentInChildren<Collider>();
                    if (col == null)
                    {
                        col = go.AddComponent<BoxCollider>();
                    }

                    // Apply a satisfying toy physics material (high friction, low bounciness)
                    col.sharedMaterial = new PhysicsMaterial("ToyMaterial")
                    {
                        staticFriction = 0.6f,
                        dynamicFriction = 0.5f,
                        bounciness = 0.1f,
                        frictionCombine = PhysicsMaterialCombine.Maximum,
                        bounceCombine = PhysicsMaterialCombine.Minimum
                    };

                    TileObject tile = go.GetComponent<TileObject>();
                    if (tile == null)
                    {
                        tile = go.AddComponent<TileObject>();
                    }

                    if (tile == null)
                    {
                        Debug.LogError($"[TileMatchMechanic] Failed to add TileObject component to '{go.name}'. Attempting GetComponentInChildren...");
                        tile = go.GetComponentInChildren<TileObject>();
                    }

                    if (tile != null)
                    {
                        Color color = GetColorForType(itemConfig.typeId);
                        // Custom 3D toy prefabs keep their own material (a flat tint makes
                        // textured models look plasticky); only fallback primitives are tinted.
                        tile.Setup(itemConfig.typeId, color, useNaturalMaterial: isCustomPrefab);
                    }
                    else
                    {
                        Debug.LogError($"[TileMatchMechanic] CRITICAL: TileObject component could not be resolved or added to GameObject '{go.name}'!");
                    }

                    _spawnedObjects.Add(tile);
                    _totalSpawnedCount++;
                }
            }

            Debug.Log($"[TileMatchMechanic] Spawned {_totalSpawnedCount} tile physics objects.");
        }

        private Color GetColorForType(int typeId)
        {
            float hue = (typeId * 0.1618f) % 1.0f;
            return Color.HSVToRGB(hue, 0.85f, 0.9f);
        }

        private void ClearSpawnedTiles()
        {
            foreach (var tile in _spawnedObjects)
            {
                if (tile != null)
                {
                    Destroy(tile.gameObject);
                }
            }
            _spawnedObjects.Clear();

            if (tileBar != null)
            {
                tileBar.ClearBar();
            }

            // Cleanup any stray objects that might have been spawned dynamically in previous play tests
            var existingObjects = FindObjectsByType<TileObject>(FindObjectsSortMode.None);
            foreach (var tile in existingObjects)
            {
                if (tile != null)
                {
                    Destroy(tile.gameObject);
                }
            }
        }

        /// <summary>
        /// Shuffles the positions of all uncollected tiles currently in the physics pile.
        /// Applies a random impulse to let them drop and settle naturally.
        /// </summary>
        public void ShufflePile()
        {
            var gameConfig = ServiceLocator.Get<GameConfig>();
            if (gameConfig == null) return;

            Vector2 rx = gameConfig.spawnRangeX;
            Vector2 ry = gameConfig.spawnRangeY;
            Vector2 rz = gameConfig.spawnRangeZ;

            // Re-seed randomly for the shuffle positioning
            Random.InitState((int)(Time.time * 1000f));

            foreach (var tile in _spawnedObjects)
            {
                if (tile == null || tile.IsCollected) continue;

                float px = Random.Range(rx.x, rx.y);
                float py = Random.Range(ry.x, ry.y);
                float pz = Random.Range(rz.x, rz.y);

                tile.transform.position = new Vector3(px, py, pz);
                tile.transform.rotation = Random.rotation;

                Rigidbody rb = tile.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.isKinematic = false;
                    rb.linearVelocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;
                    // Apply a tiny random dispersion force
                    rb.AddForce(Random.insideUnitSphere * 2.0f, ForceMode.Impulse);
                }
            }

            Debug.Log($"[TileMatchMechanic] Shuffled {_spawnedObjects.Count} uncollected tiles.");
        }

        public void SimulateWin()
        {
            var result = new LevelResult
            {
                levelId = _levelData.levelId,
                isSuccess = true,
                movesCount = _movesMade,
                score = _score + 500,
                duration = Time.time - _timeStarted
            };
            EventBus.Publish(new LevelCompletedEvent { result = result });
        }

        public void SimulateFail()
        {
            var result = new LevelResult
            {
                levelId = _levelData.levelId,
                isSuccess = false,
                movesCount = _movesMade,
                score = _score,
                duration = Time.time - _timeStarted,
                failReason = "simulated"
            };
            EventBus.Publish(new LevelFailedEvent { result = result });
        }
    }
}
