using UnityEngine;

namespace PathOfShadows
{
    /// <summary>Wynik ukończonego poziomu, gotowy do pokazania na ekranie.</summary>
    public class LevelResult
    {
        /// <summary>Nazwa poziomu, na przykład „Poziom 2 · Most”.</summary>
        public string LevelName { get; }

        /// <summary>Czas przejścia w sekundach.</summary>
        public float Time { get; }

        /// <summary>Ile razy zginął cień.</summary>
        public int Deaths { get; }

        /// <summary>Ile punktów kontrolnych aktywował gracz.</summary>
        public int CheckpointsReached { get; }

        /// <summary>Ile punktów kontrolnych jest na poziomie.</summary>
        public int CheckpointsTotal { get; }

        /// <summary>Czas w postaci minuty:sekundy, na przykład 01:12.</summary>
        public string TimeText
        {
            get
            {
                int seconds = Mathf.FloorToInt(Time);
                return $"{seconds / 60:00}:{seconds % 60:00}";
            }
        }

        public LevelResult(string levelName, float time, int deaths, int checkpointsReached, int checkpointsTotal)
        {
            LevelName = levelName;
            Time = time;
            Deaths = deaths;
            CheckpointsReached = checkpointsReached;
            CheckpointsTotal = checkpointsTotal;
        }
    }
}
