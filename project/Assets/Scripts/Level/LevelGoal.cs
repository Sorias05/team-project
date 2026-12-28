using UnityEngine;

namespace PathOfShadows
{
    /// <summary>
    /// Wyjście z poziomu. Gdy cień go dotknie, poziom jest ukończony, a wyjście rozbłyskuje.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    [DisallowMultipleComponent]
    public class LevelGoal : MonoBehaviour
    {
        [Header("Rozbłysk")]
        [Tooltip("Jasne wnętrze drzwi, niewidoczne do końca poziomu.")]
        [SerializeField] private SpriteRenderer doorLight;

        [Tooltip("Poświata wokół drzwi.")]
        [SerializeField] private SpriteRenderer glow;

        [Tooltip("Czas rozbłysku w sekundach.")]
        [SerializeField, Min(0.05f)] private float flashDuration = 0.5f;

        [Tooltip("Krycie wnętrza drzwi po rozbłysku.")]
        [SerializeField, Range(0f, 1f)] private float doorLightAlpha = 0.8f;

        [Tooltip("Krycie poświaty po rozbłysku.")]
        [SerializeField, Range(0f, 1f)] private float glowAlpha = 0.06f;

        [Tooltip("Ile razy poświata urośnie po rozbłysku.")]
        [SerializeField, Min(1f)] private float glowGrowth = 1.6f;

        private LevelManager levelManager;
        private Vector3 glowStartScale;
        private float glowStartAlpha;
        private float flashTimer;

        // Unity wywołuje Reset przy dodaniu komponentu w edytorze.
        private void Reset()
        {
            GetComponent<BoxCollider2D>().isTrigger = true;
        }

        private void Awake()
        {
            // Wyjście jest prefabem, więc menedżera szuka na scenie.
            levelManager = FindAnyObjectByType<LevelManager>();
            glowStartScale = glow.transform.localScale;
            glowStartAlpha = glow.color.a;
            ShowFlash(0f);
        }

        private void Update()
        {
            if (!levelManager.IsCompleted || flashTimer >= flashDuration)
                return;

            flashTimer += Time.deltaTime;
            ShowFlash(Mathf.Clamp01(flashTimer / flashDuration));
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<ShadowPlayerController>() != null)
                levelManager.CompleteLevel();
        }

        // 0 to zwykły wygląd drzwi, 1 to pełny rozbłysk.
        private void ShowFlash(float progress)
        {
            float eased = Mathf.SmoothStep(0f, 1f, progress);
            SetAlpha(doorLight, doorLightAlpha * eased);
            SetAlpha(glow, Mathf.Lerp(glowStartAlpha, glowAlpha, eased));
            glow.transform.localScale = glowStartScale * Mathf.Lerp(1f, glowGrowth, eased);
        }

        private static void SetAlpha(SpriteRenderer spriteRenderer, float alpha)
        {
            Color color = spriteRenderer.color;
            color.a = alpha;
            spriteRenderer.color = color;
        }
    }
}
