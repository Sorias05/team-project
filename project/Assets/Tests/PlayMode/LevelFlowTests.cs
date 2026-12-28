#if UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace PathOfShadows.Tests
{
    /// <summary>
    /// Sprawdza przebieg gry: menu, przejście obu poziomów samymi klawiszami,
    /// ekran wyniku, następny poziom, pauzę i restart.
    /// </summary>
    public class LevelFlowTests
    {
        private const string Menu = "MainMenu";
        private const string FirstLevel = "Level_01";
        private const string SecondLevel = "Level_02";
        private const float Tolerance = 0.05f;

        // Miejsce w cieniu, tuż przed wyjściem z obu poziomów.
        private static readonly Vector2 BeforeExit = new(7.9f, 0.01f);

        // Odcina test od prawdziwej klawiatury i myszy.
        private readonly InputTestFixture input = new();

        // Główne elementy wszystkich ekranów otwartej sceny.
        private readonly List<VisualElement> screens = new();

        private Keyboard keyboard;
        private Rigidbody2D shadow;
        private Transform lamp;
        private GameModeManager modeManager;
        private CheckpointManager checkpoints;
        private LevelManager levelManager;

        [SetUp]
        public void SetUp()
        {
            input.Setup();
            keyboard = InputSystem.AddDevice<Keyboard>();
        }

        [TearDown]
        public void TearDown()
        {
            input.TearDown();
            Time.timeScale = 1f;
        }

        [UnityTest]
        public IEnumerator MenuOpensChosenLevel()
        {
            yield return Load(Menu);
            Submit("menu-play");
            yield return WaitForScene(FirstLevel);

            yield return Load(Menu);
            Submit("menu-choose");
            yield return null;
            Assert.That(Find("menu-levels").resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));

            Submit(Find("menu-levels").Query<Button>().AtIndex(1));
            yield return WaitForScene(SecondLevel);
        }

        [UnityTest]
        public IEnumerator FirstLevelIsCompletedWithKeysAndOpensSecond()
        {
            yield return Load(FirstLevel);

            // Latarka w prawo: droga do środka poziomu jest w cieniu.
            yield return HoldUntil(() => lamp.position.x > 5.9f, Key.D);
            yield return SwitchTo(GameMode.Performer);
            yield return HoldUntil(() => shadow.position.x > -0.3f, Key.D);

            // Latarka w lewo: ciemno jest aż do wyjścia.
            yield return SwitchTo(GameMode.Director);
            yield return HoldUntil(() => lamp.position.x < -6.9f, Key.A);
            yield return SwitchTo(GameMode.Performer);
            yield return HoldUntil(() => levelManager.IsCompleted, Key.D);

            AssertCleanResult("Poziom 1 · Pierwszy krok");
            yield return WaitForResultScreen();
            Assert.That(Text("result-time"), Is.EqualTo(levelManager.Result.TimeText));
            Assert.That(Text("result-deaths"), Is.EqualTo("0"));
            Assert.That(Text("result-checkpoints"), Is.EqualTo("2 / 2"));

            Submit("result-next");
            yield return WaitForScene(SecondLevel);
            Assert.That(levelManager.IsCompleted, Is.False);
        }

        [UnityTest]
        public IEnumerator SecondLevelIsCompletedWithKeysAndIsLast()
        {
            yield return Load(SecondLevel);
            Transform flame = Object.FindAnyObjectByType<ZoneLightController>().transform;

            // Dojście do krawędzi przepaści.
            yield return HoldUntil(() => lamp.position.x > 5.9f, Key.D);
            yield return SwitchTo(GameMode.Performer);
            yield return HoldUntil(() => shadow.position.x > -2f, Key.D);

            // Latarka nad skrzynią: jej cień zakrywa most.
            yield return SwitchTo(GameMode.Director);
            yield return HoldUntil(() => lamp.position.x < 0.4f, Key.A);
            Assert.That(lamp.position.x, Is.InRange(-0.5f, 0.1f));
            yield return SwitchTo(GameMode.Performer);
            yield return HoldUntil(() => shadow.position.x > 1.4f, Key.D);

            // Latarka daleko w lewo, a płomyk do góry: ciemno jest aż do wyjścia.
            yield return SwitchTo(GameMode.Director);
            yield return HoldUntil(() => lamp.position.x < -6.9f, Key.A);
            yield return Tap(Key.E);
            yield return HoldUntil(() => flame.position.y > 4.4f, Key.W);
            yield return SwitchTo(GameMode.Performer);
            yield return HoldUntil(() => levelManager.IsCompleted, Key.D);

            AssertCleanResult("Poziom 2 · Most");
            yield return WaitForResultScreen();
            Assert.That(levelManager.HasNextLevel, Is.False);
            Assert.That(Find("result-next").resolvedStyle.display, Is.EqualTo(DisplayStyle.None));

            Submit("result-menu");
            yield return WaitForScene(Menu);
        }

        [UnityTest]
        public IEnumerator ControlsStopAfterCompletion()
        {
            yield return Load(FirstLevel);
            yield return FinishLevel();
            Vector2 exitPosition = shadow.position;
            float finishTime = levelManager.ElapsedTime;

            yield return Tap(Key.Tab);
            yield return Tap(Key.R);
            yield return Tap(Key.Escape);
            Press(Key.A, Key.Space);
            yield return new WaitForSeconds(0.3f);
            Press();

            Assert.That(modeManager.CurrentMode, Is.EqualTo(GameMode.Performer));
            Assert.That(shadow.position, Is.EqualTo(exitPosition));
            Assert.That(levelManager.ElapsedTime, Is.EqualTo(finishTime));
            Assert.That(Time.timeScale, Is.EqualTo(1f));
        }

        [UnityTest]
        public IEnumerator RepeatButtonRestartsLevel()
        {
            yield return Load(FirstLevel);
            yield return FinishLevel();
            yield return WaitForResultScreen();

            LevelManager finishedLevel = levelManager;
            Submit("result-restart");
            yield return WaitForReload(finishedLevel);
            AssertFreshLevel();
        }

        [UnityTest]
        public IEnumerator EscapePausesAndResumes()
        {
            yield return Load(SecondLevel);
            Press(Key.D);
            yield return new WaitForSeconds(0.3f);
            yield return Tap(Key.Escape);
            Assert.That(Find("pause").resolvedStyle.display, Is.EqualTo(DisplayStyle.Flex));

            // W pauzie stoi czas i światło, a klawisze gry nie działają.
            float time = levelManager.ElapsedTime;
            Vector3 lampPosition = lamp.position;
            Press(Key.D);
            yield return new WaitForSecondsRealtime(0.3f);
            yield return Tap(Key.Tab);
            Assert.That(levelManager.ElapsedTime, Is.EqualTo(time));
            Assert.That(lamp.position, Is.EqualTo(lampPosition));
            Assert.That(modeManager.CurrentMode, Is.EqualTo(GameMode.Director));

            yield return Tap(Key.Escape);
            yield return new WaitForSeconds(0.2f);
            Assert.That(Find("pause").resolvedStyle.display, Is.EqualTo(DisplayStyle.None));
            Assert.That(levelManager.ElapsedTime, Is.GreaterThan(time));

            yield return HoldUntil(() => lamp.position.x > lampPosition.x + 0.5f, Key.D);
        }

        [UnityTest]
        public IEnumerator RestartFromPauseResetsLevel()
        {
            yield return Load(SecondLevel);

            // Śmierć i nowy punkt kontrolny, żeby było co zerować.
            yield return SwitchTo(GameMode.Performer);
            shadow.position = new Vector2(-4.5f, 0.01f);
            yield return WaitUntil(() => checkpoints.DeathCount == 1);
            yield return new WaitForSeconds(0.7f);
            shadow.position = new Vector2(7.4f, 0.01f);
            yield return WaitUntil(() => checkpoints.ReachedCount == 2);

            LevelManager oldLevel = levelManager;
            yield return Tap(Key.Escape);
            Submit("pause-restart");
            yield return WaitForReload(oldLevel);

            AssertFreshLevel();
            Assert.That(Time.timeScale, Is.EqualTo(1f));
            yield return SwitchTo(GameMode.Performer);
        }

        private IEnumerator Load(string sceneName)
        {
            // Sceny gry są na liście Scene List, a numer z tej listy wyznacza następny poziom.
            yield return SceneManager.LoadSceneAsync($"Assets/Scenes/{sceneName}.unity");
            yield return FindObjects();
        }

        private IEnumerator FindObjects()
        {
            // Unity podaje elementy ekranu dopiero w tym zdarzeniu, najpóźniej w następnej klatce.
            screens.Clear();
            foreach (PanelRenderer panel in Object.FindObjectsByType<PanelRenderer>())
                panel.RegisterUIReloadCallback((_, root, _) => screens.Add(root));

            yield return null;
            yield return null;

            levelManager = Object.FindAnyObjectByType<LevelManager>();
            if (levelManager == null)
                yield break;

            modeManager = levelManager.GetComponent<GameModeManager>();
            checkpoints = levelManager.GetComponent<CheckpointManager>();
            shadow = Object.FindAnyObjectByType<ShadowPlayerController>().GetComponent<Rigidbody2D>();
            lamp = Object.FindAnyObjectByType<RailLightController>().transform;
        }

        private IEnumerator WaitForScene(string sceneName)
        {
            yield return WaitUntil(() => SceneManager.GetActiveScene().name == sceneName);
            yield return FindObjects();
        }

        private IEnumerator WaitForReload(LevelManager oldLevel)
        {
            string sceneName = SceneManager.GetActiveScene().name;
            yield return WaitUntil(() => oldLevel == null);
            yield return WaitForScene(sceneName);
        }

        private IEnumerator WaitForResultScreen()
        {
            yield return WaitUntil(() => Find("result").resolvedStyle.display == DisplayStyle.Flex);
            yield return null;
        }

        private IEnumerator FinishLevel()
        {
            yield return SwitchTo(GameMode.Performer);
            shadow.position = BeforeExit;
            yield return HoldUntil(() => levelManager.IsCompleted, Key.D);
        }

        private void AssertCleanResult(string levelName)
        {
            LevelResult result = levelManager.Result;
            Assert.That(result.LevelName, Is.EqualTo(levelName));
            Assert.That(result.Deaths, Is.EqualTo(0));
            Assert.That(result.CheckpointsReached, Is.EqualTo(result.CheckpointsTotal));
            Assert.That(result.Time, Is.GreaterThan(1f));
        }

        private void AssertFreshLevel()
        {
            Assert.That(levelManager.IsCompleted, Is.False);
            Assert.That(levelManager.ElapsedTime, Is.LessThan(0.5f));
            Assert.That(checkpoints.DeathCount, Is.EqualTo(0));
            Assert.That(checkpoints.ReachedCount, Is.EqualTo(1));
            Assert.That(shadow.position.x, Is.EqualTo(checkpoints.Current.SpawnPosition.x).Within(Tolerance));
        }

        private IEnumerator SwitchTo(GameMode mode)
        {
            yield return Tap(Key.Tab);
            Assert.That(modeManager.CurrentMode, Is.EqualTo(mode));
        }

        private IEnumerator HoldUntil(Func<bool> condition, Key key)
        {
            Press(key);
            yield return WaitUntil(condition);
            Press();
            yield return new WaitForSeconds(0.3f);
        }

        private static IEnumerator WaitUntil(Func<bool> condition)
        {
            float startTime = Time.realtimeSinceStartup;
            while (!condition())
            {
                Assert.That(Time.realtimeSinceStartup - startTime, Is.LessThan(6f), "Minął czas oczekiwania.");
                yield return null;
            }
        }

        private IEnumerator Tap(Key key)
        {
            Press(key);
            yield return null;
            yield return null;
            Press();
            yield return null;
            yield return null;
        }

        private void Press(params Key[] keys)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
        }

        // Szuka elementu na wszystkich ekranach otwartej sceny.
        private VisualElement Find(string elementName)
        {
            foreach (VisualElement screen in screens)
            {
                VisualElement element = screen.Q(elementName);
                if (element != null)
                    return element;
            }

            Assert.Fail($"Nie ma elementu „{elementName}”.");
            return null;
        }

        private string Text(string elementName) => ((Label)Find(elementName)).text;

        private void Submit(string buttonName) => Submit((Button)Find(buttonName));

        // To samo zdarzenie wysyła Enter na zaznaczonym przycisku.
        private static void Submit(Button button)
        {
            using NavigationSubmitEvent submit = NavigationSubmitEvent.GetPooled();
            submit.target = button;
            button.SendEvent(submit);
        }
    }
}
#endif
