using System;
using UnityEngine;

namespace PathOfShadows
{
    /// <summary>
    /// Sprawdza, czy na cień pada światło. W trybie Wykonawcy cień ginie po krótkim czasie
    /// tolerancji, a w trybie Reżysera oświetlony cień blokuje przejście do Wykonawcy.
    /// </summary>
    [RequireComponent(typeof(ShadowPlayerController))]
    [DisallowMultipleComponent]
    public class LightDetector : MonoBehaviour
    {
        [Header("Wykrywanie światła")]
        [Tooltip("Sprawdzane punkty względem stóp postaci: nogi, środek i głowa.")]
        [SerializeField] private Vector2[] checkPoints =
        {
            new Vector2(0f, 0.1f),
            new Vector2(0f, 0.5f),
            new Vector2(0f, 0.9f)
        };

        [Tooltip("Ile sekund cień wytrzymuje w świetle.")]
        [SerializeField, Min(0f)] private float graceTime = 0.15f;

        [Header("Śmierć")]
        [Tooltip("Dziecko z obrazkiem postaci, które rozpływa się po śmierci.")]
        [SerializeField] private Transform visualRoot;

        [Tooltip("Czas rozpływania się w sekundach.")]
        [SerializeField, Min(0.05f)] private float deathDuration = 0.5f;

        [Tooltip("Jak wysoko cień unosi się, gdy się rozpływa.")]
        [SerializeField, Min(0f)] private float deathRise = 0.6f;

        [Tooltip("Cząsteczki, które unoszą się z cienia po śmierci.")]
        [SerializeField] private ParticleSystem evaporateEffect;

        [Tooltip("Czerwony okrąg wokół miejsca śmierci.")]
        [SerializeField] private SpriteRenderer deathRing;

        private ShadowPlayerController controller;
        private GameModeManager modeManager;
        private SpriteRenderer[] renderers;
        private float litTimer;
        private float deathTimer;

        /// <summary>Wywoływane w chwili śmierci cienia.</summary>
        public event Action Died;

        /// <summary>Czy cień już zginął.</summary>
        public bool IsDead { get; private set; }

        /// <summary>Jaka część rozpływania się już minęła, od 0 do 1.</summary>
        public float DeathProgress => IsDead ? Mathf.Clamp01(deathTimer / deathDuration) : 0f;

        /// <summary>Czy światło pada na choć jeden ze sprawdzanych punktów.</summary>
        public bool IsLit
        {
            get
            {
                foreach (Vector2 point in checkPoints)
                {
                    if (LightQuery.IsPointLit(transform.TransformPoint(point)))
                        return true;
                }

                return false;
            }
        }

        private void Awake()
        {
            controller = GetComponent<ShadowPlayerController>();
            renderers = visualRoot.GetComponentsInChildren<SpriteRenderer>();

            // Postać jest prefabem, więc menedżera szuka na scenie.
            modeManager = FindAnyObjectByType<GameModeManager>();
        }

        private void OnEnable()
        {
            modeManager.AddSwitchBlocker(IsSwitchBlocked);
        }

        private void OnDisable()
        {
            if (modeManager != null)
                modeManager.RemoveSwitchBlocker(IsSwitchBlocked);
        }

        private void FixedUpdate()
        {
            if (IsDead)
                return;

            // W trybie Reżysera cień nie ginie. Każde wyjście ze światła zeruje licznik.
            if (modeManager.CurrentMode != GameMode.Performer || !IsLit)
            {
                litTimer = 0f;
                return;
            }

            litTimer += Time.fixedDeltaTime;
            if (litTimer >= graceTime)
                Die();
        }

        private void Update()
        {
            if (!IsDead || deathTimer >= deathDuration)
                return;

            deathTimer += Time.deltaTime;
            UpdateVisual();
        }

        /// <summary>Przywraca cień do życia tam, gdzie teraz stoi.</summary>
        public void Revive()
        {
            IsDead = false;
            litTimer = 0f;
            UpdateVisual();

            evaporateEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            deathRing.enabled = false;
            controller.enabled = true;
        }

        private void Die()
        {
            IsDead = true;
            deathTimer = 0f;

            // Wyłączone sterowanie zatrzymuje też ciało postaci.
            controller.enabled = false;

            evaporateEffect.Play();
            deathRing.enabled = true;
            Died?.Invoke();
        }

        // Żywy cień ma postęp 0, więc wraca na miejsce i jest w pełni widoczny.
        private void UpdateVisual()
        {
            visualRoot.localPosition = Vector3.up * (deathRise * DeathProgress);

            float alpha = 1f - DeathProgress;
            foreach (SpriteRenderer spriteRenderer in renderers)
                SetAlpha(spriteRenderer, alpha);

            SetAlpha(deathRing, alpha);
        }

        private static void SetAlpha(SpriteRenderer spriteRenderer, float alpha)
        {
            Color color = spriteRenderer.color;
            color.a = alpha;
            spriteRenderer.color = color;
        }

        private bool IsSwitchBlocked(GameMode nextMode) =>
            nextMode == GameMode.Performer && !IsDead && IsLit;

        // Błękitne kropki w oknie Scene to sprawdzane punkty.
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            foreach (Vector2 point in checkPoints)
                Gizmos.DrawSphere(transform.TransformPoint(point), 0.05f);
        }
    }
}
