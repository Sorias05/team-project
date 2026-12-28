#if UNITY_EDITOR
using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace PathOfShadows.Tests
{
    /// <summary>
    /// Sprawdza punkty kontrolne na scenie Sandbox: aktywację, powrót po śmierci,
    /// klawisz R i przywracanie świateł.
    /// </summary>
    public class CheckpointTests
    {
        private const string ScenePath = "Assets/Scenes/Sandbox.unity";
        private const float Tolerance = 0.05f;

        // Miejsce na podłodze, na które na początku pada światło latarki.
        private static readonly Vector2 LitSpot = new(-4.5f, 0.01f);

        // Miejsce w cieniu, tuż przed drugim punktem kontrolnym.
        private static readonly Vector2 BeforeSecondCheckpoint = new(6.8f, 0.01f);

        // Odcina test od prawdziwej klawiatury i myszy.
        private readonly InputTestFixture input = new();

        private Keyboard keyboard;
        private Rigidbody2D shadow;
        private LightDetector detector;
        private GameModeManager modeManager;
        private CheckpointManager checkpoints;
        private Checkpoint first;
        private Checkpoint second;
        private Transform lamp;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            input.Setup();
            keyboard = InputSystem.AddDevice<Keyboard>();

            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;

            detector = Object.FindAnyObjectByType<LightDetector>();
            shadow = detector.GetComponent<Rigidbody2D>();
            modeManager = Object.FindAnyObjectByType<GameModeManager>();
            checkpoints = Object.FindAnyObjectByType<CheckpointManager>();
            first = GameObject.Find("Checkpoint_Start").GetComponent<Checkpoint>();
            second = GameObject.Find("Checkpoint_AfterBridge").GetComponent<Checkpoint>();
            lamp = Object.FindAnyObjectByType<RailLightController>().transform;
        }

        [TearDown]
        public void TearDown()
        {
            input.TearDown();
        }

        [UnityTest]
        public IEnumerator CheckpointActivatesOnTouchOnlyOnce()
        {
            Assert.That(checkpoints.Current, Is.EqualTo(first));

            yield return SwitchToPerformer();
            yield return WalkToSecondCheckpoint();

            // Dotknięcie starego punktu nie cofa postępu.
            shadow.position = first.transform.position;
            yield return new WaitForSeconds(0.2f);
            Assert.That(checkpoints.Current, Is.EqualTo(second));
        }

        [UnityTest]
        public IEnumerator DeadShadowReturnsToCheckpoint()
        {
            yield return SwitchToPerformer();
            yield return DieInLight();
            Assert.That(checkpoints.DeathCount, Is.EqualTo(1));

            yield return WaitForRevival();
            AssertStandsAt(first);
            Assert.That(checkpoints.DeathCount, Is.EqualTo(1));
            Assert.That(modeManager.CurrentMode, Is.EqualTo(GameMode.Performer));

            // Po powrocie cień jest w pełni widoczny i znowu słucha klawiszy.
            foreach (SpriteRenderer part in detector.transform.Find("Visual").GetComponentsInChildren<SpriteRenderer>())
                Assert.That(part.color.a, Is.EqualTo(1f), part.name);

            yield return Hold(0.2f, Key.A);
            Assert.That(shadow.position.x, Is.LessThan(first.SpawnPosition.x - 0.5f));
        }

        [UnityTest]
        public IEnumerator DeadShadowReturnsToLastCheckpoint()
        {
            yield return SwitchToPerformer();
            yield return WalkToSecondCheckpoint();
            yield return DieInLight();
            yield return WaitForRevival();

            AssertStandsAt(second);
        }

        [UnityTest]
        public IEnumerator LightReturnsToPlaceFromCheckpoint()
        {
            Vector2 lampStart = lamp.position;
            yield return Hold(0.3f, Key.D);
            Vector2 lampMoved = lamp.position;
            Assert.That(lampMoved.x, Is.GreaterThan(lampStart.x + 0.5f));

            // Drugi punkt zapamiętuje latarkę w nowym miejscu.
            yield return SwitchToPerformer();
            yield return WalkToSecondCheckpoint();
            yield return Tap(Key.Tab);
            yield return Hold(0.5f, Key.A);
            Assert.That(lamp.position.x, Is.LessThan(lampMoved.x - 0.5f));

            // Po powrocie latarka stoi w miejscu i nie jedzie do dawnego celu.
            yield return Tap(Key.R);
            yield return new WaitForSeconds(0.4f);
            Assert.That(lamp.position.x, Is.EqualTo(lampMoved.x).Within(Tolerance));
        }

        [UnityTest]
        public IEnumerator RestartKeyRescuesFromPitWithoutDeath()
        {
            yield return SwitchToPerformer();
            shadow.position = new Vector2(0f, -2.9f);
            yield return new WaitForSeconds(0.2f);
            Assert.That(shadow.position.y, Is.LessThan(-2f));

            yield return Tap(Key.R);
            yield return WaitFixedSteps(3);

            AssertStandsAt(first);
            Assert.That(detector.IsDead, Is.False);
            Assert.That(checkpoints.DeathCount, Is.EqualTo(0));
        }

        [UnityTest]
        public IEnumerator RestartKeySkipsDeathAnimation()
        {
            yield return SwitchToPerformer();
            yield return DieInLight();
            yield return Tap(Key.R);

            Assert.That(detector.IsDead, Is.False);
            yield return new WaitForSeconds(0.7f);
            AssertStandsAt(first);
            Assert.That(checkpoints.DeathCount, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator LitCheckpointSwitchesToDirector()
        {
            // Oświetlony cień nie może przejść do Wykonawcy, więc stoi z dala od punktu.
            shadow.transform.position = BeforeSecondCheckpoint;
            yield return new WaitForSeconds(0.1f);
            yield return SwitchToPerformer();

            // Punkt pamięta latarkę ustawioną prosto nad miejscem powrotu.
            lamp.position = new Vector3(first.SpawnPosition.x, lamp.position.y, lamp.position.z);
            lamp.GetComponent<ResettableTransform>().SaveState();
            yield return Tap(Key.R);
            yield return new WaitForSeconds(0.7f);

            Assert.That(detector.IsLit, Is.True);
            Assert.That(modeManager.CurrentMode, Is.EqualTo(GameMode.Director));
            Assert.That(checkpoints.DeathCount, Is.EqualTo(0));
        }

        private IEnumerator WalkToSecondCheckpoint()
        {
            shadow.position = BeforeSecondCheckpoint;
            yield return WaitFixedSteps(2);
            Assert.That(checkpoints.Current, Is.EqualTo(first));

            yield return Hold(0.4f, Key.D);
            Assert.That(checkpoints.Current, Is.EqualTo(second));
        }

        private IEnumerator DieInLight()
        {
            shadow.position = LitSpot;
            yield return new WaitForSeconds(0.3f);
            Assert.That(detector.IsDead, Is.True);
        }

        private IEnumerator WaitForRevival()
        {
            float startTime = Time.time;
            while (detector.IsDead && Time.time - startTime < 1f)
                yield return null;

            Assert.That(detector.IsDead, Is.False);
            yield return WaitFixedSteps(3);
        }

        private void AssertStandsAt(Checkpoint checkpoint)
        {
            Assert.That(checkpoints.Current, Is.EqualTo(checkpoint));
            Assert.That(Vector2.Distance(shadow.position, checkpoint.SpawnPosition), Is.LessThan(Tolerance));
        }

        private IEnumerator SwitchToPerformer()
        {
            yield return Tap(Key.Tab);
            Assert.That(modeManager.CurrentMode, Is.EqualTo(GameMode.Performer));
        }

        private IEnumerator Hold(float seconds, params Key[] keys)
        {
            Press(keys);
            yield return new WaitForSeconds(seconds);
            Press();
            yield return new WaitForSeconds(0.3f);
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

        private static IEnumerator WaitFixedSteps(int count)
        {
            for (int i = 0; i < count; i++)
                yield return new WaitForFixedUpdate();
        }

        private void Press(params Key[] keys)
        {
            InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));
        }
    }
}
#endif
