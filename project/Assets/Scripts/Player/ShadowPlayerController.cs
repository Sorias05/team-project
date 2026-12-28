using UnityEngine;

namespace PathOfShadows
{
    /// <summary>
    /// Ruch postaci-cienia w trybie Wykonawcy: A / D prowadzi ją w lewo i w prawo.
    /// W trybie Reżysera cień zamiera w miejscu, nawet w powietrzu.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(CapsuleCollider2D))]
    [DisallowMultipleComponent]
    public class ShadowPlayerController : MonoBehaviour
    {
        [Header("Chodzenie")]
        [Tooltip("Największa prędkość w jednostkach na sekundę.")]
        [SerializeField, Min(0f)] private float moveSpeed = 5f;

        [Tooltip("Jak szybko postać rozpędza się i hamuje (jednostki na sekundę do kwadratu).")]
        [SerializeField, Min(0.1f)] private float acceleration = 50f;

        [Header("Wygląd")]
        [Tooltip("Dziecko z obrazkiem postaci. Odwraca się w stronę ruchu.")]
        [SerializeField] private Transform visual;

        private Rigidbody2D body;
        private GameModeManager modeManager;
        private float moveInput;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();

            // Postać jest prefabem, więc menedżera szuka na scenie.
            modeManager = FindAnyObjectByType<GameModeManager>();
        }

        private void OnEnable()
        {
            modeManager.ModeChanged += OnModeChanged;
        }

        private void OnDisable()
        {
            if (modeManager != null)
                modeManager.ModeChanged -= OnModeChanged;
        }

        private void Start()
        {
            OnModeChanged(modeManager.CurrentMode);
        }

        private void Update()
        {
            if (modeManager.CurrentMode != GameMode.Performer)
                return;

            moveInput = GameInput.Move.x;
            if (moveInput != 0f)
                Face(moveInput);
        }

        private void FixedUpdate()
        {
            if (!body.simulated)
                return;

            Vector2 velocity = body.linearVelocity;
            velocity.x = Mathf.MoveTowards(
                velocity.x, moveInput * moveSpeed, acceleration * Time.fixedDeltaTime);
            body.linearVelocity = velocity;
        }

        // Wyłączona symulacja zatrzymuje cień, ale zachowuje jego prędkość na później.
        private void OnModeChanged(GameMode mode)
        {
            moveInput = 0f;
            body.simulated = mode == GameMode.Performer;
        }

        private void Face(float direction)
        {
            Vector3 scale = visual.localScale;
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(direction);
            visual.localScale = scale;
        }
    }
}
