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
    /// Sprawdza sterowanie światłem w trybie Reżysera na scenie Sandbox.
    /// Testy naciskają wirtualne klawisze i mysz, tak jak robi to gracz.
    /// </summary>
    public class DirectorModeTests
    {
        private const string ScenePath = "Assets/Scenes/Sandbox.unity";
        private const float Tolerance = 0.05f;

        // Odcina test od prawdziwej klawiatury i myszy.
        private readonly InputTestFixture input = new();

        private Keyboard keyboard;
        private Mouse mouse;
        private Transform lamp;
        private Transform flame;
        private GameModeManager modeManager;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            input.Setup();
            keyboard = InputSystem.AddDevice<Keyboard>();
            mouse = InputSystem.AddDevice<Mouse>();

            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;

            lamp = GameObject.Find("Lamp").transform;
            flame = GameObject.Find("Flame").transform;
            modeManager = Object.FindAnyObjectByType<GameModeManager>();
        }

        [TearDown]
        public void TearDown()
        {
            input.TearDown();
        }

        [UnityTest]
        public IEnumerator LampStopsAtBothRailEnds()
        {
            Vector2 railStart = GameObject.Find("RailStart").transform.position;
            Vector2 railEnd = GameObject.Find("RailEnd").transform.position;

            yield return Hold(3.5f, Key.D);
            Assert.That(Vector2.Distance(lamp.position, railEnd), Is.LessThan(Tolerance));

            yield return Hold(4f, Key.A);
            Assert.That(Vector2.Distance(lamp.position, railStart), Is.LessThan(Tolerance));
        }

        [UnityTest]
        public IEnumerator LampMovesSmoothly()
        {
            Press(Key.D);
            float previousX = lamp.position.x;

            for (float time = 0f; time < 0.6f; time += Time.deltaTime)
            {
                yield return new WaitForEndOfFrame();
                float step = lamp.position.x - previousX;
                Assert.That(step, Is.LessThanOrEqualTo(6f * Time.deltaTime + 0.001f), "Światło przeskoczyło.");
                previousX = lamp.position.x;
            }

            Press();
            Assert.That(previousX, Is.GreaterThan(0.5f));
        }

        [UnityTest]
        public IEnumerator LampStopsBeforeWall()
        {
            GameObject wall = new("Wall") { layer = LayerMask.NameToLayer("Obstacle") };
            wall.transform.position = new Vector3(3f, lamp.position.y, 0f);
            wall.AddComponent<BoxCollider2D>();

            yield return Hold(2f, Key.D);

            // Lewa krawędź ściany jest w x = 2,5.
            Assert.That(lamp.position.x, Is.InRange(2f, 2.5f));
        }

        [UnityTest]
        public IEnumerator FlameIsSelectedWithEAndStaysInZone()
        {
            Vector2 lampPosition = lamp.position;
            Vector2 center = flame.position;

            yield return Tap(Key.E);
            yield return Hold(1.5f, Key.D, Key.W);

            Assert.That(flame.position.x, Is.EqualTo(center.x + 3f).Within(Tolerance));
            Assert.That(flame.position.y, Is.EqualTo(center.y + 1.5f).Within(Tolerance));
            Assert.That(Vector2.Distance(lamp.position, lampPosition), Is.LessThan(Tolerance));
        }

        [UnityTest]
        public IEnumerator MouseDragsLight()
        {
            float startX = lamp.position.x;

            MovePointer(lamp.position, true);
            yield return null;
            MovePointer((Vector2)lamp.position + new Vector2(-3f, -2f), true);
            yield return new WaitForSeconds(1.5f);
            MovePointer(Vector2.zero, false);
            yield return null;

            Assert.That(lamp.position.x, Is.EqualTo(startX - 3f).Within(Tolerance));
        }

        [UnityTest]
        public IEnumerator LightsAreFrozenInPerformerMode()
        {
            yield return Tap(Key.Tab);
            Assert.That(modeManager.CurrentMode, Is.EqualTo(GameMode.Performer));

            Vector2 lampPosition = lamp.position;
            Vector2 flamePosition = flame.position;
            yield return Hold(0.5f, Key.D, Key.W);
            yield return Tap(Key.E);
            yield return Hold(0.5f, Key.D, Key.W);

            Assert.That((Vector2)lamp.position, Is.EqualTo(lampPosition));
            Assert.That((Vector2)flame.position, Is.EqualTo(flamePosition));
        }

        [UnityTest]
        public IEnumerator CrateCastsShadow()
        {
            Vector2 aboveCrate = new(lamp.position.x, 5.5f);
            Vector2 underCrate = new(lamp.position.x, 1f);

            Assert.That(LightQuery.IsPointLit(aboveCrate), Is.True);
            Assert.That(LightQuery.IsPointLit(underCrate), Is.False);

            // Po przesunięciu latarki cień skrzyni też się przesuwa.
            yield return Hold(1.2f, Key.A);
            Assert.That(LightQuery.IsPointLit(new Vector2(lamp.position.x, 1f)), Is.True);
        }

        private IEnumerator Hold(float seconds, params Key[] keys)
        {
            Press(keys);
            yield return new WaitForSeconds(seconds);
            Press();
            yield return new WaitForSeconds(0.6f);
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

        private void MovePointer(Vector2 worldPosition, bool isPressed)
        {
            MouseState state = new() { position = Camera.main.WorldToScreenPoint(worldPosition) };
            InputSystem.QueueStateEvent(mouse, state.WithButton(MouseButton.Left, isPressed));
        }
    }
}
#endif
