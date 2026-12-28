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
    /// Sprawdza sterowanie cieniem w trybie Wykonawcy na scenie Sandbox:
    /// chodzenie, skok, śmierć w świetle, blokadę klawisza Tab i cienisty most.
    /// </summary>
    public class PerformerModeTests
    {
        private const string ScenePath = "Assets/Scenes/Sandbox.unity";
        private const float Tolerance = 0.05f;

        // Miejsce na podłodze, na które na początku pada światło latarki.
        private static readonly Vector2 LitSpot = new(-4.5f, 0.01f);

        // Odcina test od prawdziwej klawiatury i myszy.
        private readonly InputTestFixture input = new();

        private Keyboard keyboard;
        private Rigidbody2D shadow;
        private ShadowPlayerController controller;
        private LightDetector detector;
        private ShadowBridge bridge;
        private GameModeManager modeManager;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            input.Setup();
            keyboard = InputSystem.AddDevice<Keyboard>();

            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;

            controller = Object.FindAnyObjectByType<ShadowPlayerController>();
            shadow = controller.GetComponent<Rigidbody2D>();
            detector = controller.GetComponent<LightDetector>();
            bridge = Object.FindAnyObjectByType<ShadowBridge>();
            modeManager = Object.FindAnyObjectByType<GameModeManager>();
        }

        [TearDown]
        public void TearDown()
        {
            input.TearDown();
        }

        [UnityTest]
        public IEnumerator ShadowWalksLeftAndRight()
        {
            yield return SwitchToPerformer();
            float startX = shadow.position.x;

            yield return Hold(0.5f, Key.A);
            float leftX = shadow.position.x;
            Assert.That(leftX, Is.LessThan(startX - 1.5f));

            yield return Hold(0.4f, Key.D);
            Assert.That(shadow.position.x, Is.GreaterThan(leftX + 1.2f));
            Assert.That(shadow.linearVelocity.x, Is.EqualTo(0f).Within(Tolerance));
        }

        [UnityTest]
        public IEnumerator ShadowIsFrozenInDirectorMode()
        {
            Vector2 start = shadow.position;

            yield return Hold(0.5f, Key.A, Key.Space);

            Assert.That(shadow.position, Is.EqualTo(start));
        }

        [UnityTest]
        public IEnumerator ShadowJumpsOnlyFromGround()
        {
            yield return SwitchToPerformer();
            yield return new WaitForSeconds(0.2f);
            Assert.That(controller.IsGrounded, Is.True);

            Press(Key.Space);
            float highest = 0f;
            bool pressedInAir = false;

            for (float time = 0f; time < 1.2f; time += Time.fixedDeltaTime)
            {
                yield return new WaitForFixedUpdate();
                highest = Mathf.Max(highest, shadow.position.y);

                // W powietrzu Spacja jest puszczana i wciskana jeszcze raz.
                if (!pressedInAir && time > 0.2f)
                {
                    Press();
                    yield return null;
                    yield return null;
                    Press(Key.Space);
                    pressedInAir = true;
                }
            }

            Assert.That(highest, Is.EqualTo(2.5f).Within(0.1f));
            Assert.That(controller.IsGrounded, Is.True);
        }

        [UnityTest]
        public IEnumerator ShadowDiesInLightAfterGraceTime()
        {
            yield return SwitchToPerformer();
            shadow.position = LitSpot;
            float startTime = Time.fixedTime;

            while (!detector.IsDead && Time.fixedTime - startTime < 1f)
                yield return new WaitForFixedUpdate();

            Assert.That(detector.IsDead, Is.True);
            Assert.That(Time.fixedTime - startTime, Is.InRange(0.12f, 0.22f));

            // Martwy cień nie reaguje na klawisze.
            Vector2 deathPosition = shadow.position;
            Press(Key.D, Key.Space);
            yield return new WaitForSeconds(0.3f);
            Assert.That(detector.IsDead, Is.True);
            Assert.That(shadow.position, Is.EqualTo(deathPosition));
            Press();
        }

        [UnityTest]
        public IEnumerator ShadowSurvivesShortTouchOfLight()
        {
            yield return SwitchToPerformer();
            Vector2 darkSpot = shadow.position;

            // Razem dłużej niż czas tolerancji, ale z przerwami w cieniu.
            for (int i = 0; i < 4; i++)
            {
                shadow.position = LitSpot;
                yield return WaitFixedSteps(4);
                Assert.That(detector.IsLit, Is.True);

                shadow.position = darkSpot;
                yield return WaitFixedSteps(4);
            }

            Assert.That(detector.IsDead, Is.False);
        }

        [UnityTest]
        public IEnumerator SwitchIsBlockedWhileShadowIsLit()
        {
            int blockedCount = 0;
            modeManager.SwitchBlocked += () => blockedCount++;
            Vector2 darkSpot = shadow.transform.position;

            shadow.transform.position = LitSpot;
            yield return new WaitForSeconds(0.4f);
            yield return Tap(Key.Tab);

            Assert.That(blockedCount, Is.EqualTo(1));
            Assert.That(modeManager.CurrentMode, Is.EqualTo(GameMode.Director));
            Assert.That(detector.IsDead, Is.False, "W trybie Reżysera cień nie ginie.");

            shadow.transform.position = darkSpot;
            yield return SwitchToPerformer();
        }

        [UnityTest]
        public IEnumerator BridgeInShadowCarriesCharacter()
        {
            yield return SwitchToPerformer();
            shadow.position = new Vector2(-1.75f, 0.01f);
            yield return WaitFixedSteps(2);
            Assert.That(bridge.IsSolid, Is.True);

            yield return Hold(0.5f, Key.D);

            Assert.That(shadow.position.x, Is.GreaterThan(0f));
            Assert.That(shadow.position.y, Is.EqualTo(0f).Within(Tolerance));
            Assert.That(detector.IsDead, Is.False);
        }

        [UnityTest]
        public IEnumerator LitBridgeDropsCharacter()
        {
            // Latarka jedzie w prawo i oświetla koniec mostu.
            yield return Hold(2.5f, Key.D);
            Assert.That(bridge.IsSolid, Is.False);

            yield return SwitchToPerformer();
            shadow.position = new Vector2(-1f, 0.2f);
            yield return new WaitForSeconds(1f);

            Assert.That(shadow.position.y, Is.LessThan(-2f));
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
