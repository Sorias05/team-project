using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace PathOfShadows
{
    /// <summary>
    /// Jedyne miejsce, w którym gra odczytuje klawiaturę i mysz.
    /// Właściwości z końcówką „Pressed” są prawdziwe tylko w klatce wciśnięcia klawisza.
    /// </summary>
    [AutoStaticsCleanup]
    public static partial class GameInput
    {
        /// <summary>Podczas pauzy działa tylko klawisz Esc, a reszta sterowania milczy.</summary>
        public static bool IsPaused { get; set; }

        /// <summary>Tab: zmiana trybu Reżyser / Wykonawca.</summary>
        public static bool SwitchModePressed => WasPressed(Keyboard.current?.tabKey);

        /// <summary>Spacja: skok cienia.</summary>
        public static bool JumpPressed => WasPressed(Keyboard.current?.spaceKey);

        /// <summary>Q: poprzednie źródło światła.</summary>
        public static bool PreviousLightPressed => WasPressed(Keyboard.current?.qKey);

        /// <summary>E: następne źródło światła.</summary>
        public static bool NextLightPressed => WasPressed(Keyboard.current?.eKey);

        /// <summary>R: powrót do punktu kontrolnego.</summary>
        public static bool RestartPressed => WasPressed(Keyboard.current?.rKey);

        /// <summary>Esc: pauza.</summary>
        public static bool PausePressed => IsDown(Keyboard.current?.escapeKey);

        /// <summary>Ruch W A S D: x to lewo / prawo, y to dół / góra, każda oś od -1 do 1.</summary>
        public static Vector2 Move
        {
            get
            {
                Keyboard keyboard = Keyboard.current;
                if (keyboard == null || IsPaused)
                    return Vector2.zero;

                return new Vector2(
                    Axis(keyboard.aKey, keyboard.dKey),
                    Axis(keyboard.sKey, keyboard.wKey));
            }
        }

        /// <summary>Lewy przycisk myszy został właśnie wciśnięty (początek przeciągania światła).</summary>
        public static bool DragStarted => WasPressed(Mouse.current?.leftButton);

        /// <summary>Lewy przycisk myszy jest przytrzymany.</summary>
        public static bool DragHeld => !IsPaused && Mouse.current != null && Mouse.current.leftButton.isPressed;

        /// <summary>Pozycja kursora na ekranie w pikselach.</summary>
        public static Vector2 PointerPosition =>
            Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;

        private static bool WasPressed(ButtonControl button) =>
            !IsPaused && IsDown(button);

        private static bool IsDown(ButtonControl button) =>
            button != null && button.wasPressedThisFrame;

        private static float Axis(ButtonControl negative, ButtonControl positive) =>
            (positive.isPressed ? 1f : 0f) - (negative.isPressed ? 1f : 0f);
    }
}
