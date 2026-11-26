using UnityEngine;
using Chassis.Core;

namespace Game.TileMatch
{
    /// <summary>
    /// Helper component to easily bootstrap and play test the mechanics inside the Main Scene.
    /// Auto-starts the game when GameManager reaches MainMenu. No UI Canvas needed.
    /// IMGUI overlay: Play button, Win/Fail feedback, keyboard shortcuts.
    /// </summary>
    public class TileMatchTestBootstrap : MonoBehaviour
    {
        [Tooltip("Oyun mekaniğini sahneye bağlamak için (otomatik bulunur).")]
        [SerializeField] private TileMatchMechanic mechanic;

        [Tooltip("MainMenu'ye geçince oyunu otomatik başlat.")]
        [SerializeField] private bool autoStart = false;

        private bool _gameStarted = false;
        private string _feedbackMessage = "";
        private float _feedbackTimer = 0f;

        private void Start()
        {
            if (mechanic == null)
                mechanic = FindAnyObjectByType<TileMatchMechanic>();
        }

        private void OnEnable()
        {
            EventBus.Register<RequestStartGameEvent>(OnRequestStartGame);
            EventBus.Register<GameStateChangedEvent>(OnGameStateChanged);
            EventBus.Register<LevelCompletedEvent>(OnLevelCompleted);
            EventBus.Register<LevelFailedEvent>(OnLevelFailed);
        }

        private void OnDisable()
        {
            EventBus.Unregister<RequestStartGameEvent>(OnRequestStartGame);
            EventBus.Unregister<GameStateChangedEvent>(OnGameStateChanged);
            EventBus.Unregister<LevelCompletedEvent>(OnLevelCompleted);
            EventBus.Unregister<LevelFailedEvent>(OnLevelFailed);
        }

        // ── Event Handlers ─────────────────────────────────────

        private void OnGameStateChanged(GameStateChangedEvent ev)
        {
            if (ev.NewState == GameState.MainMenu)
            {
                _gameStarted = false;
                if (autoStart)
                {
                    Debug.Log("[TileMatchTestBootstrap] Auto-start: MainMenu reached, starting game.");
                    // Bir frame bekle — sahne tamamen yüklensin
                    StartCoroutine(StartNextFrame());
                }
            }
        }

        private System.Collections.IEnumerator StartNextFrame()
        {
            yield return null; // 1 frame bekle
            StartGameplay();
        }

        private void OnRequestStartGame(RequestStartGameEvent ev) => StartGameplay();

        private void OnLevelCompleted(LevelCompletedEvent ev)
        {
            ShowFeedback("🏆 KAZANDIN! (score: " + ev.result.score + ")", Color.green);
        }

        private void OnLevelFailed(LevelFailedEvent ev)
        {
            ShowFeedback("💀 KAYBETTİN! (" + ev.result.failReason + ")", Color.red);
        }

        // ── Keyboard Shortcuts ─────────────────────────────────

        private void Update()
        {
            if (_feedbackTimer > 0f)
                _feedbackTimer -= Time.deltaTime;

            if (!_gameStarted && Input.GetKeyDown(KeyCode.Space))
            {
                if (GameManager.Instance != null &&
                    GameManager.Instance.CurrentState == GameState.MainMenu)
                {
                    Debug.Log("[TileMatchTestBootstrap] Space — starting game.");
                    StartGameplay();
                }
            }

            // LevelEnd durumunda klavye geçişleri
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.LevelEnd)
            {
                if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                {
                    Debug.Log("[TileMatchTestBootstrap] Enter — Go to next level.");
                    _gameStarted = false;
                    GameManager.Instance.GoToNextLevel();
                }
                else if (Input.GetKeyDown(KeyCode.R))
                {
                    Debug.Log("[TileMatchTestBootstrap] R — Restart level.");
                    _gameStarted = false;
                    GameManager.Instance.RestartLevel();
                }
            }

#if UNITY_EDITOR
            // W/F sadece Playing durumundayken
            bool isPlaying = GameManager.Instance != null &&
                             GameManager.Instance.CurrentState == GameState.Playing;

            if (isPlaying && Input.GetKeyDown(KeyCode.W))
            {
                Debug.Log("[TileMatchTestBootstrap] W — SimulateWin");
                mechanic?.SimulateWin();
            }
            if (isPlaying && Input.GetKeyDown(KeyCode.F))
            {
                Debug.Log("[TileMatchTestBootstrap] F — SimulateFail");
                mechanic?.SimulateFail();
            }
#endif
        }

        // ── Bootstrap ─────────────────────────────────────────

        public void StartGameplay()
        {
            if (_gameStarted) return;
            BootstrapGame();
        }

        private void BootstrapGame()
        {
            if (GameManager.Instance == null)
            {
                Debug.LogWarning("[Bootstrap] GameManager yok! Boot sahnesinden başlatın.");
                return;
            }

            if (GameManager.Instance.CurrentState != GameState.MainMenu)
            {
                Debug.LogWarning($"[Bootstrap] GameManager state MainMenu değil: {GameManager.Instance.CurrentState}");
                return;
            }

            if (mechanic == null)
            {
                mechanic = FindAnyObjectByType<TileMatchMechanic>();
                if (mechanic == null)
                {
                    Debug.LogError("[Bootstrap] TileMatchMechanic sahnede bulunamadı!");
                    return;
                }
            }

            var levelData = ScriptableObject.CreateInstance<LevelData>();
            levelData.levelId = 1;
            levelData.mechanicId = "tile_match";
            levelData.difficulty = 1;
            levelData.jsonData = "{}";

            _gameStarted = true;
            Debug.Log("[Bootstrap] StartGame çağrılıyor...");
            GameManager.Instance.StartGame(mechanic, levelData);
        }

        // ── IMGUI Overlay ─────────────────────────────────────

        private void OnGUI()
        {
            // Seviye ve Skor Gösterimi (Oynarken)
            if (_gameStarted && GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.Playing && mechanic != null)
            {
                GUIStyle scoreStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 24,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.UpperLeft,
                    normal = { textColor = Color.black }
                };
                string txt = $"SEVİYE {GameManager.Instance.CurrentLevelId}  |  SKOR: {mechanic.Score}";
                GUI.Label(new Rect(20, 20, 500, 40), txt, scoreStyle);
            }

            // Play butonu (sadece MainMenu'deyken göster)
            if (!_gameStarted &&
                GameManager.Instance != null &&
                GameManager.Instance.CurrentState == GameState.MainMenu)
            {
                GUIStyle btnStyle = new GUIStyle(GUI.skin.button)
                {
                    fontSize = 28,
                    fontStyle = FontStyle.Bold
                };
                float bw = 260f, bh = 60f;
                Rect btnRect = new Rect(
                    Screen.width / 2f - bw / 2f,
                    Screen.height / 2f - bh / 2f,
                    bw, bh);

                if (GUI.Button(btnRect, "▶ OYNA  [SPACE]", btnStyle))
                    StartGameplay();
            }

            // Win/Fail feedback banner
            if (_feedbackTimer > 0f && !string.IsNullOrEmpty(_feedbackMessage))
            {
                GUIStyle labelStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 36,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter,
                    normal = { textColor = _feedbackColor }
                };
                Rect fbRect = new Rect(0, 60, Screen.width, 80);
                GUI.Label(fbRect, _feedbackMessage, labelStyle);
            }

            // LevelEnd durumunda geçiş butonları (UI Canvas olmadığı için)
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.LevelEnd)
            {
                GUIStyle btnStyle = new GUIStyle(GUI.skin.button)
                {
                    fontSize = 24,
                    fontStyle = FontStyle.Bold
                };
                float bw = 340f, bh = 60f;
                Rect btnRect = new Rect(
                    Screen.width / 2f - bw / 2f,
                    Screen.height / 2f - bh / 2f + 40f,
                    bw, bh);

                bool wasSuccess = _feedbackColor == Color.green;
                if (wasSuccess)
                {
                    if (GUI.Button(btnRect, "▶ SONRAKİ SEVİYE  [ENTER]", btnStyle))
                    {
                        _gameStarted = false;
                        GameManager.Instance.GoToNextLevel();
                    }
                }
                else
                {
                    if (GUI.Button(btnRect, "🔄 TEKRAR DENE  [R]", btnStyle))
                    {
                        _gameStarted = false;
                        GameManager.Instance.RestartLevel();
                    }
                }
            }

#if UNITY_EDITOR
            // Editor shortcut hint
            if (_gameStarted &&
                GameManager.Instance != null &&
                GameManager.Instance.CurrentState == GameState.Playing)
            {
                GUIStyle hintStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 14,
                    normal = { textColor = new Color(0f, 0f, 0f, 0.6f) }
                };
                GUI.Label(new Rect(8, 8, 300, 24), "[W] Kazandır   [F] Kaybettir", hintStyle);
            }
#endif
        }

        private Color _feedbackColor = Color.white;

        private void ShowFeedback(string message, Color color)
        {
            _feedbackMessage = message;
            _feedbackColor = color;
            _feedbackTimer = 3f;
            Debug.Log("[Bootstrap] Feedback: " + message);
        }
    }
}
