using System.Collections.Generic;
using UnityEngine;

namespace PathOfShadows
{
    /// <summary>
    /// Sterowanie Reżysera: Q / E wybiera światło, W A S D je przesuwa,
    /// a lewy przycisk myszy przeciąga. W trybie Wykonawcy światła stoją w miejscu.
    /// </summary>
    [DisallowMultipleComponent]
    public class DirectorController : MonoBehaviour
    {
        [Tooltip("Menedżer trybów z obiektu GameSystems.")]
        [SerializeField] private GameModeManager modeManager;

        [Tooltip("Światła w kolejności wybierania. Pusta lista: wszystkie światła ze sceny od lewej do prawej.")]
        [SerializeField] private List<LightMover> lights = new();

        [Tooltip("Jak blisko światła trzeba kliknąć, żeby je złapać (w jednostkach świata).")]
        [SerializeField, Min(0.1f)] private float grabRadius = 0.7f;

        private Camera mainCamera;
        private int selectedIndex;
        private bool isDragging;
        private Vector2 grabOffset;

        private void Awake()
        {
            mainCamera = Camera.main;

            if (lights.Count == 0)
            {
                lights.AddRange(FindObjectsByType<LightMover>());
                lights.Sort((a, b) => a.transform.position.x.CompareTo(b.transform.position.x));
            }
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
            ShowSelection();
        }

        private void Update()
        {
            if (modeManager.CurrentMode != GameMode.Director || lights.Count == 0)
                return;

            if (GameInput.DragStarted)
                TryGrabLight();

            if (isDragging && GameInput.DragHeld)
            {
                lights[selectedIndex].MoveTowards(GetPointerWorldPosition() + grabOffset);
                return;
            }

            isDragging = false;

            if (GameInput.PreviousLightPressed)
                Select(selectedIndex - 1);
            if (GameInput.NextLightPressed)
                Select(selectedIndex + 1);

            lights[selectedIndex].Move(GameInput.Move);
        }

        private void OnModeChanged(GameMode mode)
        {
            isDragging = false;

            if (mode == GameMode.Performer)
            {
                foreach (LightMover lightMover in lights)
                    lightMover.Stop();
            }

            ShowSelection();
        }

        // Po ostatnim świetle wybór wraca do pierwszego i odwrotnie.
        private void Select(int index)
        {
            selectedIndex = (index + lights.Count) % lights.Count;
            ShowSelection();
        }

        private void ShowSelection()
        {
            bool isDirector = modeManager.CurrentMode == GameMode.Director;
            for (int i = 0; i < lights.Count; i++)
                lights[i].SetSelected(isDirector && i == selectedIndex);
        }

        private void TryGrabLight()
        {
            Vector2 pointer = GetPointerWorldPosition();
            int nearestIndex = -1;
            float nearestDistance = grabRadius;

            for (int i = 0; i < lights.Count; i++)
            {
                float distance = Vector2.Distance(pointer, lights[i].transform.position);
                if (distance <= nearestDistance)
                {
                    nearestIndex = i;
                    nearestDistance = distance;
                }
            }

            if (nearestIndex < 0)
                return;

            // Dzięki przesunięciu światło nie przeskakuje środkiem pod kursor.
            grabOffset = (Vector2)lights[nearestIndex].transform.position - pointer;
            isDragging = true;
            Select(nearestIndex);
        }

        private Vector2 GetPointerWorldPosition()
        {
            return mainCamera.ScreenToWorldPoint(GameInput.PointerPosition);
        }
    }
}
