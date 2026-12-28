using UnityEngine;

namespace PathOfShadows
{
    /// <summary>
    /// Ruch postaci-cienia w trybie Wykonawcy: A / D prowadzi ją w lewo i w prawo,
    /// a Spacja podrywa do skoku. W trybie Reżysera cień zamiera w miejscu, nawet w powietrzu.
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

        [Header("Skok")]
        [Tooltip("Wysokość skoku w jednostkach.")]
        [SerializeField, Min(0.1f)] private float jumpHeight = 2.5f;

        [Tooltip("Ile sekund po zejściu z krawędzi można jeszcze skoczyć.")]
        [SerializeField, Min(0f)] private float coyoteTime = 0.1f;

        [Tooltip("Ile sekund przed lądowaniem gra pamięta wciśniętą Spację.")]
        [SerializeField, Min(0f)] private float jumpBufferTime = 0.1f;

        [Header("Ziemia")]
        [Tooltip("Punkt przy stopach, wokół którego szukana jest ziemia.")]
        [SerializeField] private Transform groundCheck;

        [Tooltip("Rozmiar szukanego obszaru. Węższy niż postać, żeby ściana obok nie liczyła się jako ziemia.")]
        [SerializeField] private Vector2 groundCheckSize = new Vector2(0.4f, 0.1f);

        [Tooltip("Warstwy, po których można chodzić.")]
        [SerializeField] private LayerMask groundMask;

        [Header("Wygląd")]
        [Tooltip("Dziecko z obrazkiem postaci. Odwraca się w stronę ruchu.")]
        [SerializeField] private Transform visual;

        private Rigidbody2D body;
        private GameModeManager modeManager;
        private float moveInput;
        private float coyoteTimer;
        private float jumpBufferTimer;

        /// <summary>Czy cień stoi teraz na ziemi.</summary>
        public bool IsGrounded { get; private set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();

            // Postać jest prefabem, więc menedżera szuka na scenie.
            modeManager = FindAnyObjectByType<GameModeManager>();
        }

        private void OnEnable()
        {
            modeManager.ModeChanged += OnModeChanged;
            OnModeChanged(modeManager.CurrentMode);
        }

        private void OnDisable()
        {
            if (modeManager != null)
                modeManager.ModeChanged -= OnModeChanged;

            // Bez sterowania (na przykład po śmierci) postać zostaje w miejscu.
            body.linearVelocity = Vector2.zero;
            body.simulated = false;
        }

        private void Start()
        {
            // Przy pierwszym OnEnable menedżer mógł jeszcze nie znać trybu początkowego.
            OnModeChanged(modeManager.CurrentMode);
        }

        private void Update()
        {
            if (modeManager.CurrentMode != GameMode.Performer)
                return;

            moveInput = GameInput.Move.x;
            if (moveInput != 0f)
                Face(moveInput);

            if (GameInput.JumpPressed)
                jumpBufferTimer = jumpBufferTime;
        }

        private void FixedUpdate()
        {
            if (!body.simulated)
                return;

            Vector2 velocity = body.linearVelocity;
            velocity.x = Mathf.MoveTowards(
                velocity.x, moveInput * moveSpeed, acceleration * Time.fixedDeltaTime);

            UpdateGround(velocity.y);
            if (jumpBufferTimer > 0f && coyoteTimer > 0f)
            {
                velocity.y = JumpVelocity();

                // Wyzerowane liczniki nie pozwalają skoczyć drugi raz w powietrzu.
                jumpBufferTimer = 0f;
                coyoteTimer = 0f;
            }

            jumpBufferTimer -= Time.fixedDeltaTime;
            body.linearVelocity = velocity;
        }

        /// <summary>Przenosi cień w podane miejsce i zatrzymuje go.</summary>
        public void PlaceAt(Vector2 position)
        {
            transform.position = position;
            body.position = position;
            body.linearVelocity = Vector2.zero;
            coyoteTimer = 0f;
            jumpBufferTimer = 0f;
        }

        private void UpdateGround(float verticalVelocity)
        {
            // Postać lecąca w górę dopiero oderwała się od ziemi, więc już na niej nie stoi.
            IsGrounded = verticalVelocity <= 0.01f
                && Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0f, groundMask);

            coyoteTimer = IsGrounded ? coyoteTime : coyoteTimer - Time.fixedDeltaTime;
        }

        // Prędkość startowa, przy której postać wzniesie się na jumpHeight.
        // Drugi składnik wyrównuje stratę wysokości wynikającą z kroków fizyki.
        private float JumpVelocity()
        {
            float gravity = -Physics2D.gravity.y * body.gravityScale;
            return Mathf.Sqrt(2f * gravity * jumpHeight) + gravity * Time.fixedDeltaTime * 0.5f;
        }

        // Wyłączona symulacja zatrzymuje cień, ale zachowuje jego prędkość na później.
        private void OnModeChanged(GameMode mode)
        {
            moveInput = 0f;
            jumpBufferTimer = 0f;
            body.simulated = mode == GameMode.Performer;
        }

        private void Face(float direction)
        {
            Vector3 scale = visual.localScale;
            scale.x = Mathf.Abs(scale.x) * Mathf.Sign(direction);
            visual.localScale = scale;
        }

        // Zielona ramka w oknie Scene pokazuje, gdzie szukana jest ziemia.
        private void OnDrawGizmosSelected()
        {
            if (groundCheck == null)
                return;

            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
        }
    }
}
