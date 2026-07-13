using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Chassis.Core;

namespace Chassis.Juice
{
    /// <summary>
    /// Core visual-feedback skin controller overseeing particle pooling, audio pooling, haptic triggers,
    /// camera shake tweening, and pitch combo scaling.
    /// </summary>
    public class JuicePlayer : MonoBehaviour
    {
        public static JuicePlayer Instance { get; private set; }

        [Header("Default Presets")]
        [SerializeField] private JuicePreset clickPreset;
        [SerializeField] private JuicePreset matchPreset;
        [SerializeField] private JuicePreset nearMissPreset;
        [SerializeField] private JuicePreset winPreset;
        [SerializeField] private JuicePreset failPreset;

        [Header("Audio Pool Settings")]
        [SerializeField] private int audioPoolSize = 12;

        private readonly Dictionary<GameObject, Queue<GameObject>> _particlePools = new Dictionary<GameObject, Queue<GameObject>>();
        private readonly List<AudioSource> _audioSources = new List<AudioSource>();

        private int _comboCount = 0;
        private float _lastMatchTime = 0f;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeAudioPool();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void InitializeAudioPool()
        {
            for (int i = 0; i < audioPoolSize; i++)
            {
                GameObject go = new GameObject($"PooledAudioSource_{i}");
                go.transform.SetParent(transform);
                AudioSource source = go.AddComponent<AudioSource>();
                source.playOnAwake = false;
                _audioSources.Add(source);
            }
        }

        public void PlayClick(Vector3 position)
        {
            if (clickPreset != null)
            {
                PlayPreset(clickPreset, position, false);
            }
        }

        public void PlayMatch(Vector3 position)
        {
            if (matchPreset != null)
            {
                int combo = UpdateComboState();
                PlayPreset(matchPreset, position, true, combo);
            }
        }

        public void PlayWin(Vector3 position)
        {
            if (winPreset != null)
            {
                PlayPreset(winPreset, position, false);
                _comboCount = 0; // reset combo on win
            }
        }

        public void PlayFail(Vector3 position)
        {
            if (failPreset != null)
            {
                PlayPreset(failPreset, position, false);
            }
        }

        public void PlayNearMiss(Vector3 position)
        {
            if (nearMissPreset != null)
            {
                PlayPreset(nearMissPreset, position, false);
            }
        }

        /// <summary>
        /// Advances (or resets, if the combo window elapsed) the combo counter. Computed once
        /// per match so pitch, particle scale, and haptic escalation all agree on the same value
        /// (previously only pitch scaled with combo — see 05-GAME_MECHANICS.md Değişiklik Geçmişi).
        /// </summary>
        private int UpdateComboState()
        {
            var config = ServiceLocator.Get<GameConfig>();
            float window = config != null ? config.comboWindow : 2.0f;

            if (Time.time - _lastMatchTime < window)
            {
                _comboCount++;
            }
            else
            {
                _comboCount = 0;
            }
            _lastMatchTime = Time.time;
            return _comboCount;
        }

        public void ShakeCamera(float strength, float duration)
        {
            if (Camera.main != null)
            {
                TweenHelper.ShakePosition(this, Camera.main.transform, strength, duration);
            }
        }

        private void PlayPreset(JuicePreset preset, Vector3 position, bool isMatch, int comboCount = 0)
        {
            if (preset == null) return;

            // 1. Play Particles (Object Pooled) — scale up slightly with combo so the escalation
            // is visible, not just audible (previously only audio pitch reacted to combos).
            if (preset.particlePrefab != null)
            {
                float particleScale = isMatch ? 1f + Mathf.Min(comboCount, 5) * 0.08f : 1f;
                SpawnPooledParticle(preset.particlePrefab, position, preset.particleDuration, particleScale);
            }

            // 2. Play Audio (Audio Source Pooled with Pitch)
            if (preset.audioClip != null)
            {
                PlayAudio(preset.audioClip, preset.volume, isMatch, comboCount);
            }

            // 3. Play Haptics — escalate one tier at combo>=3 so a hot streak is felt, not
            // just heard (capped at Heavy; a preset already at Heavy stays Heavy).
            HapticStrength haptic = preset.hapticStrength;
            if (isMatch && comboCount >= 3 && haptic != HapticStrength.None)
            {
                haptic = HapticStrength.Heavy;
            }
            if (haptic != HapticStrength.None)
            {
                TriggerHaptic(haptic);
            }
        }

        private void SpawnPooledParticle(GameObject prefab, Vector3 position, float duration, float scaleMultiplier = 1f)
        {
            if (!_particlePools.TryGetValue(prefab, out Queue<GameObject> pool))
            {
                pool = new Queue<GameObject>();
                _particlePools.Add(prefab, pool);
            }

            GameObject instance;
            if (pool.Count > 0)
            {
                instance = pool.Dequeue();
                if (instance != null)
                {
                    instance.transform.position = position;
                    instance.SetActive(true);
                }
                else
                {
                    instance = Instantiate(prefab, position, Quaternion.identity, transform);
                }
            }
            else
            {
                instance = Instantiate(prefab, position, Quaternion.identity, transform);
            }

            // Apply combo scale fresh from the prefab's original scale each time (not the
            // pooled instance's current scale) so repeated reuse never compounds the multiplier.
            instance.transform.localScale = prefab.transform.localScale * scaleMultiplier;

            // Start coroutine to return to pool
            StartCoroutine(ReturnToPoolCoroutine(prefab, instance, duration));
        }

        private IEnumerator ReturnToPoolCoroutine(GameObject prefab, GameObject instance, float delay)
        {
            yield return new WaitForSeconds(delay);
            if (instance != null)
            {
                instance.SetActive(false);
                if (_particlePools.TryGetValue(prefab, out Queue<GameObject> pool))
                {
                    pool.Enqueue(instance);
                }
            }
        }

        private void PlayAudio(AudioClip clip, float volume, bool isMatch, int comboCount = 0)
        {
            AudioSource source = GetAvailableAudioSource();
            if (source == null) return;

            source.clip = clip;
            source.volume = volume;

            float pitch;
            if (isMatch)
            {
                var config = ServiceLocator.Get<GameConfig>();
                float step = config != null ? config.comboPitchStep : 0.08f;
                float maxPitch = config != null ? config.comboMaxPitch : 1.5f;

                pitch = 1.0f + (comboCount * step);
                pitch = Mathf.Min(pitch, maxPitch);
            }
            else
            {
                // Simple pitch random variance (±5%)
                pitch = Random.Range(0.95f, 1.05f);
            }

            source.pitch = pitch;
            source.Play();
        }

        private AudioSource GetAvailableAudioSource()
        {
            for (int i = 0; i < _audioSources.Count; i++)
            {
                if (!_audioSources[i].isPlaying)
                {
                    return _audioSources[i];
                }
            }
            // If all are busy, steal the oldest one
            return _audioSources[0];
        }

        private void TriggerHaptic(HapticStrength strength)
        {
            bool hapticsEnabled = PlayerPrefs.GetInt("HapticsEnabled", 1) == 1;
            if (!hapticsEnabled) return;

            Debug.Log($"[JuicePlayer] Haptic Feedback Triggered: <b>{strength}</b>");

#if UNITY_ANDROID || UNITY_IOS
            if (strength == HapticStrength.Heavy)
            {
                Handheld.Vibrate(); // simple fallback for mobile heavy rumble
            }
#endif
        }
    }
}
