using UnityEngine;
using UnityEngine.UIElements;

namespace PathOfShadows
{
    /// <summary>
    /// Pokazuje na ekranie aktualny tryb, podpowiedzi klawiszy dla tego trybu,
    /// nazwę poziomu i liczbę śmierci.
    /// </summary>
    [RequireComponent(typeof(PanelRenderer))]
    [DisallowMultipleComponent]
    public class HudController : MonoBehaviour
    {
        private const string PerformerClass = "hud--performer";

        [Tooltip("Menedżer trybów z obiektu GameSystems.")]
        [SerializeField] private GameModeManager modeManager;

        private PanelRenderer panelRenderer;
        private LevelManager levelManager;
        private CheckpointManager checkpoints;
        private Label deathsLabel;
        private VisualElement hud;
        private int uiVersion;

        private void Awake()
        {
            panelRenderer = GetComponent<PanelRenderer>();
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
            modeManager.ModeChanged += ShowMode;

            // Wszystkie menedżery są na jednym obiekcie GameSystems.
            levelManager = modeManager.GetComponent<LevelManager>();
            checkpoints = modeManager.GetComponent<CheckpointManager>();
            checkpoints.DeathCountChanged += ShowDeaths;
            levelManager.LevelCompleted += Hide;
        }

        private void OnDestroy()
        {
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);
            if (modeManager != null)
                modeManager.ModeChanged -= ShowMode;
            if (checkpoints != null)
                checkpoints.DeathCountChanged -= ShowDeaths;
            if (levelManager != null)
                levelManager.LevelCompleted -= Hide;
        }

        private void OnUIReload(PanelRenderer source, VisualElement root, int version)
        {
            // Drzewo UI nie zmieniło się od ostatniego razu.
            if (version == uiVersion)
                return;

            uiVersion = version;
            hud = root.Q("hud");
            deathsLabel = root.Q<Label>("level-deaths");
            root.Q<Label>("level-name").text = levelManager.LevelDisplayName;

            ShowMode(modeManager.CurrentMode);
            ShowDeaths(checkpoints.DeathCount);
        }

        // Po ukończeniu poziomu klawisze nie działają, a wynik pokazuje osobny ekran.
        private void Hide(LevelResult result)
        {
            if (hud != null)
                hud.style.display = DisplayStyle.None;
        }

        private void ShowDeaths(int count)
        {
            if (deathsLabel != null)
                deathsLabel.text = $"Śmierci: {count}";
        }

        // Teksty obu trybów są w pliku Hud.uxml, a klasa USS decyduje, które widać.
        private void ShowMode(GameMode mode)
        {
            hud?.EnableInClassList(PerformerClass, mode == GameMode.Performer);
        }
    }
}
