using System;
using System.Collections.Generic;
using UnityEngine;

namespace PathOfShadows
{
    /// <summary>
    /// Pamięta aktualny tryb gry, przełącza go klawiszem Tab
    /// i powiadamia o zmianie pozostałe skrypty.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    [DisallowMultipleComponent]
    public class GameModeManager : MonoBehaviour
    {
        [Tooltip("Tryb, w którym zaczyna się poziom.")]
        [SerializeField] private GameMode startMode = GameMode.Director;

        // Każda funkcja zwraca true, jeśli zabrania przejścia do podanego trybu.
        private readonly List<Func<GameMode, bool>> switchBlockers = new();

        /// <summary>Wywoływane po każdej zmianie trybu, z nowym trybem.</summary>
        public event Action<GameMode> ModeChanged;

        /// <summary>Wywoływane, gdy zmiana trybu została zablokowana.</summary>
        public event Action SwitchBlocked;

        /// <summary>Aktualny tryb gry.</summary>
        public GameMode CurrentMode { get; private set; }

        private void Awake()
        {
            CurrentMode = startMode;
        }

        private void Update()
        {
            if (GameInput.SwitchModePressed)
                TrySwitchMode();
        }

        /// <summary>
        /// Przełącza na drugi tryb. Zwraca false, jeśli któryś z obiektów na to nie pozwala.
        /// </summary>
        public bool TrySwitchMode()
        {
            GameMode nextMode = CurrentMode == GameMode.Director
                ? GameMode.Performer
                : GameMode.Director;

            foreach (Func<GameMode, bool> isBlocked in switchBlockers)
            {
                if (isBlocked(nextMode))
                {
                    SwitchBlocked?.Invoke();
                    return false;
                }
            }

            CurrentMode = nextMode;
            ModeChanged?.Invoke(CurrentMode);
            return true;
        }

        /// <summary>Dodaje warunek, który może zabronić zmiany trybu.</summary>
        public void AddSwitchBlocker(Func<GameMode, bool> isBlocked)
        {
            switchBlockers.Add(isBlocked);
        }

        /// <summary>Usuwa warunek dodany przez <see cref="AddSwitchBlocker"/>.</summary>
        public void RemoveSwitchBlocker(Func<GameMode, bool> isBlocked)
        {
            switchBlockers.Remove(isBlocked);
        }
    }
}
