using UnityEngine;
using UnityEngine.UIElements;

namespace PathOfShadows
{
    /// <summary>
    /// Po śmierci cienia pokazuje komunikat i pasek, który odmierza czas do powrotu.
    /// Wygląd ekranu jest w plikach Hud.uxml i Hud.uss.
    /// </summary>
    [RequireComponent(typeof(PanelRenderer))]
    [DisallowMultipleComponent]
    public class DeathScreen : MonoBehaviour
    {
        private const string VisibleClass = "death--visible";

        private PanelRenderer panelRenderer;
        private LightDetector detector;
        private VisualElement screen;
        private VisualElement progressFill;
        private int uiVersion;

        private void Awake()
        {
            // Postać jest prefabem, więc trzeba ją znaleźć na scenie.
            detector = FindAnyObjectByType<LightDetector>();

            panelRenderer = GetComponent<PanelRenderer>();
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }

        private void OnDestroy()
        {
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);
        }

        private void Update()
        {
            if (screen == null || detector == null)
                return;

            screen.EnableInClassList(VisibleClass, detector.IsDead);
            if (detector.IsDead)
                progressFill.style.width = Length.Percent(detector.DeathProgress * 100f);
        }

        private void OnUIReload(PanelRenderer source, VisualElement root, int version)
        {
            // Drzewo UI nie zmieniło się od ostatniego razu.
            if (version == uiVersion)
                return;

            uiVersion = version;
            screen = root.Q("death");
            progressFill = root.Q("death-progress-fill");
        }
    }
}
