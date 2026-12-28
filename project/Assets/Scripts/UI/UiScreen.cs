using UnityEngine;
using UnityEngine.UIElements;

namespace PathOfShadows
{
    /// <summary>Wspólna podstawa ekranów z przyciskami: czeka, aż Unity wczyta plik UXML.</summary>
    [RequireComponent(typeof(PanelRenderer))]
    [DisallowMultipleComponent]
    public abstract class UiScreen : MonoBehaviour
    {
        private PanelRenderer panelRenderer;
        private int uiVersion;

        protected virtual void Awake()
        {
            panelRenderer = GetComponent<PanelRenderer>();
            panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }

        protected virtual void OnDestroy()
        {
            panelRenderer.UnregisterUIReloadCallback(OnUIReload);
        }

        /// <summary>Wywoływane, gdy elementy ekranu są gotowe do użycia.</summary>
        protected abstract void OnReady(VisualElement root);

        private void OnUIReload(PanelRenderer source, VisualElement root, int version)
        {
            // Drzewo UI nie zmieniło się od ostatniego razu.
            if (version == uiVersion)
                return;

            uiVersion = version;
            OnReady(root);
        }
    }
}
