using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

namespace PathOfShadows
{
    /// <summary>
    /// Pauza na klawisz Esc: Kontynuuj, Restart całego poziomu i powrót do menu.
    /// Wygląd jest w plikach Pause.uxml i Pause.uss.
    /// </summary>
    public class PauseMenu : UiScreen
    {
        private const string VisibleClass = "pause--visible";

        [Tooltip("Zasłona, która ściemnia ekran między scenami.")]
        [SerializeField] private ScreenFader fader;

        private LevelManager levelManager;
        private VisualElement screen;
        private Button resumeButton;

        /// <summary>Czy gra jest teraz zatrzymana.</summary>
        public bool IsPaused { get; private set; }

        protected override void Awake()
        {
            base.Awake();
            levelManager = FindAnyObjectByType<LevelManager>();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();

            // Restart i wyjście do menu zostawiają pauzę aż do zmiany sceny.
            SetPaused(false);
        }

        protected override void OnReady(VisualElement root)
        {
            screen = root.Q("pause");
            resumeButton = root.Q<Button>("pause-resume");

            resumeButton.clicked += () => StartCoroutine(ResumeNextFrame());
            root.Q<Button>("pause-restart").clicked += () => levelManager.RestartLevel();
            root.Q<Button>("pause-menu").clicked += () => levelManager.LoadMenu();

            ShowScreen();
        }

        private void Update()
        {
            // Podczas przejścia i na ekranie wyniku pauza nie ma sensu.
            if (!GameInput.PausePressed || fader.IsLoading || levelManager.IsCompleted)
                return;

            SetPaused(!IsPaused);
            ShowScreen();
        }

        // Dzięki tej klatce spacja wciśnięta na przycisku nie staje się skokiem.
        private IEnumerator ResumeNextFrame()
        {
            yield return null;
            if (fader.IsLoading)
                yield break;

            SetPaused(false);
            ShowScreen();
        }

        private void SetPaused(bool isPaused)
        {
            IsPaused = isPaused;
            GameInput.IsPaused = isPaused;
            Time.timeScale = isPaused ? 0f : 1f;
        }

        private void ShowScreen()
        {
            if (screen == null)
                return;

            screen.EnableInClassList(VisibleClass, IsPaused);

            // Ukryty przycisk nie może reagować na Enter i spację.
            if (IsPaused)
                resumeButton.schedule.Execute(() => resumeButton.Focus());
            else
                (screen.focusController?.focusedElement as VisualElement)?.Blur();
        }
    }
}
