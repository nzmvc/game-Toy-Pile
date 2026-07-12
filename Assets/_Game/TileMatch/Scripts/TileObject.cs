using System;
using System.Collections;
using UnityEngine;
using Chassis.Juice;

namespace Game.TileMatch
{
    /// <summary>
    /// Component attached to each matching item in the physics pile.
    /// Manages physical state, visual property initialization, and flying/tweening animations.
    /// </summary>
    public class TileObject : MonoBehaviour
    {
        public int TypeId { get; private set; }
        public bool IsCollected { get; private set; }

        private Rigidbody _rigidbody;
        private Collider _collider;
        private Renderer _renderer;
        private Coroutine _flyCoroutine;
        private Color _typeColor = Color.white;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _collider = GetComponent<Collider>();
            _renderer = GetComponent<Renderer>();
        }

        /// <summary>
        /// Initializes the tile's data, sets physics active, and applies custom color.
        /// </summary>
        /// <param name="useNaturalMaterial">
        /// True for custom 3D toy prefabs: their own material/texture is kept untouched
        /// (a flat tint on a textured model looks plasticky). False for fallback primitives
        /// (Cube/Sphere/Capsule/Cylinder), which have no texture of their own and rely
        /// entirely on this color for type differentiation.
        /// </param>
        public void Setup(int typeId, Color typeColor, bool useNaturalMaterial = false)
        {
            TypeId = typeId;
            IsCollected = false;
            _typeColor = typeColor;

            if (_rigidbody != null)
            {
                _rigidbody.isKinematic = false;
                _rigidbody.linearVelocity = Vector3.zero;
                _rigidbody.angularVelocity = Vector3.zero;
            }

            if (_collider != null)
            {
                _collider.enabled = true;
            }

            if (_renderer != null)
            {
                var block = new MaterialPropertyBlock();
                block.SetColor("_Color", useNaturalMaterial ? Color.white : typeColor);
                _renderer.SetPropertyBlock(block);
            }
        }

        /// <summary>
        /// Disables physics and starts a coroutine to fly this tile into the bar slots.
        /// </summary>
        public void Collect(Transform targetSlot, float duration, Action onComplete)
        {
            if (IsCollected) return;
            IsCollected = true;

            // Turn off physics simulation and collision response
            if (_rigidbody != null)
            {
                _rigidbody.linearVelocity = Vector3.zero;
                _rigidbody.angularVelocity = Vector3.zero;
                _rigidbody.isKinematic = true;
            }

            if (_collider != null)
            {
                _collider.enabled = false;
            }

            // Setup TrailRenderer dynamically for flight path feedback
            SetupTrail();

            if (_flyCoroutine != null)
            {
                StopCoroutine(_flyCoroutine);
            }

            _flyCoroutine = StartCoroutine(FlyToSlotCoroutine(targetSlot, duration, true, onComplete));
        }

        private void SetupTrail()
        {
            var trail = gameObject.GetComponent<TrailRenderer>();
            if (trail == null)
            {
                trail = gameObject.AddComponent<TrailRenderer>();
            }

            trail.time = 0.25f;
            trail.startWidth = 0.2f;
            trail.endWidth = 0f;
            trail.autodestruct = false;

            var shader = Shader.Find("Sprites/Default");
            if (shader != null)
            {
                trail.material = new Material(shader);
            }

            // Use the type's color for the trail regardless of whether the material itself
            // was tinted (custom 3D prefabs keep their natural material — see Setup()).
            trail.startColor = _typeColor;
            trail.endColor = new Color(_typeColor.r, _typeColor.g, _typeColor.b, 0f);
            trail.enabled = true;
        }

        /// <summary>
        /// Smoothly moves the tile to a slot position (used when shifting in the bar).
        /// </summary>
        public void MoveToSlot(Transform targetSlot, float duration)
        {
            if (_flyCoroutine != null)
            {
                StopCoroutine(_flyCoroutine);
            }
            _flyCoroutine = StartCoroutine(FlyToSlotCoroutine(targetSlot, duration, false, null));
        }

        private IEnumerator FlyToSlotCoroutine(Transform targetSlot, float duration, bool useArc, Action onComplete)
        {
            Vector3 startPosition = transform.position;
            Quaternion startRotation = transform.rotation;
            float elapsed = 0f;

            // Determine arc height based on the distance between start and target positions
            float distance = Vector3.Distance(startPosition, targetSlot.position);
            float arcHeight = useArc ? Mathf.Max(1.0f, distance * 0.35f) : 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);

                // Cubic ease-out fly animation
                float tEase = 1f - Mathf.Pow(1f - t, 3f);

                if (targetSlot != null)
                {
                    // Calculate base linear position
                    Vector3 linearPos = Vector3.Lerp(startPosition, targetSlot.position, tEase);
                    
                    // Add parabolic arc offset (sine curve peaks at t = 0.5)
                    if (useArc)
                    {
                        float arcOffset = Mathf.Sin(tEase * Mathf.PI) * arcHeight;
                        linearPos.y += arcOffset;
                    }

                    transform.position = linearPos;
                    transform.rotation = Quaternion.Slerp(startRotation, targetSlot.rotation, tEase);
                }
                else
                {
                    yield break;
                }

                yield return null;
            }

            if (targetSlot != null)
            {
                transform.position = targetSlot.position;
                transform.rotation = targetSlot.rotation;
            }

            // Disable trail renderer upon arrival
            var trail = GetComponent<TrailRenderer>();
            if (trail != null)
            {
                trail.enabled = false;
            }

            _flyCoroutine = null;
            onComplete?.Invoke();
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (IsCollected) return;

            // Only squash if it hits with significant force to avoid endless jittering
            if (collision.relativeVelocity.magnitude > 1.5f)
            {
                // Squash and stretch scale punch (e.g. compress along Y, expand along X and Z on impact)
                float forceFactor = Mathf.Clamp01(collision.relativeVelocity.magnitude / 8f);
                Vector3 punchScale = new Vector3(0.12f, -0.12f, 0.12f) * forceFactor;
                TweenHelper.PunchScale(JuicePlayer.Instance, transform, punchScale, 0.15f);
            }
        }
    }
}
