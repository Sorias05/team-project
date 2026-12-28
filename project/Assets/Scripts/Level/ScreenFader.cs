using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace PathOfShadows
{
    /// <summary>
    /// Płynne przejścia między scenami: ekran ciemnieje, ładuje się scena,
    /// a nowa scena odsłania się z czerni.
    /// </summary>
    [RequireComponent(typeof(PanelRenderer))]
    [DisallowMultipleComponent]
    public class ScreenFader : MonoBehaviour
    {
        // Pierwsza klatka po załadowaniu sceny bywa długa i zjadłaby całe odsłanianie.
        private const float MaxFrameTime = 1f / 30f;

        [Tooltip("Czas ściemniania i czas odsłaniania w sekundach.")]
        [SerializeField, Min(0.05f)] private float fadeDuration = 0.5f;

        private PanelRenderer panelRenderer;
        private VisualElement overlay;
        private int uiVersion;

        /// <summary>Jak bardzo ekran jest zasłonięty: 0 to pełny widok, 1 to czerń.</summary>
        public float Darkness { get; private set; } = 1f;

        /// <summary>Czy trwa przejście do innej sceny.</summary>
        public bool IsLoading { get; private set; }

        private void Awake()
        {
            panelRenderer = GetComponent<PanelRenderer>();
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }

        private void OnDestroy()
        {
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);
        }

        private void Start()
        {
            StartCoroutine(FadeTo(0f));
        }

        /// <summary>
        /// Ściemnia ekran i ładuje scenę. Zwraca false, jeśli inne przejście już trwa
        /// albo sceny nie ma na liście Scene List w Build Profiles.
        /// </summary>
        public bool LoadScene(string scenePath)
        {
            if (IsLoading)
                return false;

            if (!Application.CanStreamedLevelBeLoaded(scenePath))
            {
                Debug.LogWarning($"Sceny „{scenePath}” nie ma na liście Scene List w Build Profiles.");
                return false;
            }

            IsLoading = true;
            StopAllCoroutines();
            StartCoroutine(FadeOutAndLoad(scenePath));
            return true;
        }

        private IEnumerator FadeOutAndLoad(string scenePath)
        {
            yield return FadeTo(1f);
            yield return SceneManager.LoadSceneAsync(scenePath);
        }

        // Czas bez skali: przejście działa też wtedy, gdy gra jest zatrzymana.
        private IEnumerator FadeTo(float target)
        {
            ShowOverlay();
            while (!Mathf.Approximately(Darkness, target))
            {
                yield return null;
                float frameTime = Mathf.Min(Time.unscaledDeltaTime, MaxFrameTime);
                Darkness = Mathf.MoveTowards(Darkness, target, frameTime / fadeDuration);
                ShowOverlay();
            }
        }

        private void OnUIReload(PanelRenderer source, VisualElement root, int version)
        {
            // Drzewo UI nie zmieniło się od ostatniego razu.
            if (version == uiVersion)
                return;

            uiVersion = version;
            overlay = root.Q("fade");
            ShowOverlay();
        }

        private void ShowOverlay()
        {
            if (overlay == null)
                return;

            overlay.style.opacity = Darkness;

            // W trakcie przejścia zasłona zatrzymuje kliknięcia w przyciski pod spodem.
            overlay.pickingMode = IsLoading ? PickingMode.Position : PickingMode.Ignore;
        }
    }
}
