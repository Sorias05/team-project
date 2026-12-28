using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace PathOfShadows
{
    /// <summary>
    /// Oznacza Light 2D jako światło groźne dla cienia.
    /// Światło może też migać: przez pewien czas świeci, potem gaśnie.
    /// </summary>
    [RequireComponent(typeof(Light2D))]
    [DisallowMultipleComponent]
    public class LightSource : MonoBehaviour
    {
        // Każde światło samo dodaje się i usuwa z listy, więc nie trzeba jej czyścić.
        [NoAutoStaticsCleanup]
        private static readonly List<LightSource> activeSources = new();

        [Header("Miganie")]
        [Tooltip("Czy światło ma się samo włączać i wyłączać.")]
        [SerializeField] private bool isBlinking;

        [Tooltip("Ile sekund światło świeci.")]
        [SerializeField, Min(0.05f)] private float onDuration = 2f;

        [Tooltip("Ile sekund światło jest zgaszone.")]
        [SerializeField, Min(0.05f)] private float offDuration = 1f;

        private Light2D light2D;
        private float blinkTimer;

        /// <summary>Wszystkie włączone źródła światła na scenie.</summary>
        [NoAutoStaticsCleanup]
        public static IReadOnlyList<LightSource> ActiveSources => activeSources;

        /// <summary>Czy światło w tej chwili świeci.</summary>
        public bool IsLit => light2D.enabled;

        /// <summary>Punkt, z którego wychodzi światło.</summary>
        public Vector2 Origin => transform.position;

        /// <summary>Kierunek środka stożka światła.</summary>
        public Vector2 Direction => transform.up;

        /// <summary>Zasięg światła w jednostkach świata.</summary>
        public float Radius => light2D.pointLightOuterRadius;

        /// <summary>Pełny kąt stożka w stopniach (360 to światło we wszystkie strony).</summary>
        public float Angle => light2D.pointLightOuterAngle;

        private void Awake()
        {
            light2D = GetComponent<Light2D>();
        }

        private void OnEnable()
        {
            activeSources.Add(this);
        }

        private void OnDisable()
        {
            activeSources.Remove(this);
        }

        private void Update()
        {
            if (!isBlinking)
                return;

            blinkTimer += Time.deltaTime;
            float currentDuration = light2D.enabled ? onDuration : offDuration;
            if (blinkTimer < currentDuration)
                return;

            blinkTimer -= currentDuration;
            light2D.enabled = !light2D.enabled;
        }
    }
}
