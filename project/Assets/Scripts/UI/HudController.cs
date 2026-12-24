using UnityEngine;
using UnityEngine.UIElements;

namespace PathOfShadows
{
    /// <summary>Pokazuje na ekranie aktualny tryb i podpowiedzi klawiszy dla tego trybu.</summary>
    [RequireComponent(typeof(PanelRenderer))]
    [DisallowMultipleComponent]
    public class HudController : MonoBehaviour
    {
        private const string PerformerClass = "hud--performer";

        [Tooltip("Menedżer trybów z obiektu GameSystems.")]
        [SerializeField] private GameModeManager modeManager;

        private PanelRenderer panelRenderer;
        private VisualElement hud;
        private int uiVersion;

        private void Awake()
        {
            panelRenderer = GetComponent<PanelRenderer>();
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
            modeManager.ModeChanged += ShowMode;
        }

        private void OnDestroy()
        {
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);
            if (modeManager != null)
                modeManager.ModeChanged -= ShowMode;
        }

        private void OnUIReload(PanelRenderer source, VisualElement root, int version)
        {
            // Drzewo UI nie zmieniło się od ostatniego razu.
            if (version == uiVersion)
                return;

            uiVersion = version;
            hud = root.Q("hud");
            ShowMode(modeManager.CurrentMode);
        }

        // Teksty obu trybów są w pliku Hud.uxml, a klasa USS decyduje, które widać.
        private void ShowMode(GameMode mode)
        {
            hud?.EnableInClassList(PerformerClass, mode == GameMode.Performer);
        }
    }
}
