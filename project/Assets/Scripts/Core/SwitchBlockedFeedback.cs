using UnityEngine;

namespace PathOfShadows
{
    /// <summary>
    /// Postać miga na czerwono, gdy zmiana trybu została zablokowana,
    /// na przykład dlatego, że cień stoi w świetle.
    /// </summary>
    [DisallowMultipleComponent]
    public class SwitchBlockedFeedback : MonoBehaviour
    {
        [Tooltip("Sprite, który ma migać (ciało postaci).")]
        [SerializeField] private SpriteRenderer target;

        [Tooltip("Kolor ostrzeżenia.")]
        [SerializeField] private Color flashColor = new Color32(0xE2, 0x57, 0x4C, 0xFF);

        [Tooltip("Liczba mignięć.")]
        [SerializeField, Min(1)] private int flashCount = 3;

        [Tooltip("Czas całego migania w sekundach.")]
        [SerializeField, Min(0.05f)] private float duration = 0.6f;

        private GameModeManager modeManager;
        private Color normalColor;
        private float elapsed;
        private bool isFlashing;

        private void Awake()
        {
            // Postać jest prefabem, więc menedżera szuka na scenie.
            modeManager = FindAnyObjectByType<GameModeManager>();
            normalColor = target.color;
        }

        private void OnEnable()
        {
            if (modeManager != null)
                modeManager.SwitchBlocked += StartFlash;
        }

        private void OnDisable()
        {
            if (modeManager != null)
                modeManager.SwitchBlocked -= StartFlash;

            StopFlash();
        }

        private void Update()
        {
            if (!isFlashing)
                return;

            elapsed += Time.deltaTime;
            if (elapsed >= duration)
            {
                StopFlash();
                return;
            }

            // Każde mignięcie zaczyna się czerwienią i płynnie wraca do zwykłego koloru.
            float flashProgress = Mathf.Repeat(elapsed / duration * flashCount, 1f);
            target.color = Color.Lerp(flashColor, normalColor, flashProgress);
        }

        private void StartFlash()
        {
            elapsed = 0f;
            isFlashing = true;
            target.color = flashColor;
        }

        private void StopFlash()
        {
            isFlashing = false;
            if (target != null)
                target.color = normalColor;
        }
    }
}
