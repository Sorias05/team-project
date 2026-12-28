using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

namespace PathOfShadows
{
    /// <summary>
    /// Ekran „Poziom ukończony”: czas, śmierci, punkty kontrolne i przyciski.
    /// Wygląd jest w plikach Result.uxml i Result.uss.
    /// </summary>
    public class ResultScreen : UiScreen
    {
        private const string VisibleClass = "result--visible";

        [Tooltip("Ile sekund po dotarciu do wyjścia pojawia się ekran. W tym czasie widać rozbłysk drzwi.")]
        [SerializeField, Min(0f)] private float showDelay = 0.9f;

        private LevelManager levelManager;
        private VisualElement screen;
        private Button nextButton;
        private Button restartButton;
        private bool isVisible;

        protected override void Awake()
        {
            base.Awake();
            levelManager = FindAnyObjectByType<LevelManager>();
            levelManager.LevelCompleted += OnLevelCompleted;
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            if (levelManager != null)
                levelManager.LevelCompleted -= OnLevelCompleted;
        }

        protected override void OnReady(VisualElement root)
        {
            screen = root.Q("result");
            nextButton = root.Q<Button>("result-next");
            restartButton = root.Q<Button>("result-restart");

            nextButton.clicked += () => levelManager.LoadNextLevel();
            restartButton.clicked += () => levelManager.RestartLevel();
            root.Q<Button>("result-menu").clicked += () => levelManager.LoadMenu();

            if (isVisible)
                Show();
        }

        private void OnLevelCompleted(LevelResult result)
        {
            StartCoroutine(ShowAfterDelay());
        }

        private IEnumerator ShowAfterDelay()
        {
            yield return new WaitForSeconds(showDelay);
            isVisible = true;
            if (screen != null)
                Show();
        }

        private void Show()
        {
            LevelResult result = levelManager.Result;
            screen.Q<Label>("result-level").text = result.LevelName.ToUpperInvariant();
            screen.Q<Label>("result-time").text = result.TimeText;
            screen.Q<Label>("result-deaths").text = result.Deaths.ToString();
            screen.Q<Label>("result-checkpoints").text = $"{result.CheckpointsReached} / {result.CheckpointsTotal}";

            // Po ostatnim poziomie nie ma dokąd iść dalej.
            bool hasNextLevel = levelManager.HasNextLevel;
            nextButton.style.display = hasNextLevel ? DisplayStyle.Flex : DisplayStyle.None;

            screen.AddToClassList(VisibleClass);

            // Zaznaczony przycisk można od razu wcisnąć klawiszem Enter.
            Button firstButton = hasNextLevel ? nextButton : restartButton;
            firstButton.schedule.Execute(() => firstButton.Focus());
        }
    }
}
