using UnityEngine;

namespace PathOfShadows
{
    /// <summary>Latarka na szynie: porusza się tylko po odcinku między dwoma punktami.</summary>
    public class RailLightController : LightMover
    {
        [Header("Szyna")]
        [Tooltip("Początek szyny. Nie może być dzieckiem latarki, bo jeździłby razem z nią.")]
        [SerializeField] private Transform railStart;

        [Tooltip("Koniec szyny. Nie może być dzieckiem latarki, bo jeździłby razem z nią.")]
        [SerializeField] private Transform railEnd;

        // Latarka nie może zjechać z szyny, więc przed ścianą po prostu staje.
        protected override bool SlidesAlongWalls => false;

        protected override Vector2 Constrain(Vector2 position)
        {
            Vector2 start = railStart.position;
            Vector2 rail = (Vector2)railEnd.position - start;
            if (rail.sqrMagnitude < Mathf.Epsilon)
                return start;

            // Rzut na szynę: 0 to początek, 1 to koniec.
            float progress = Mathf.Clamp01(Vector2.Dot(position - start, rail) / rail.sqrMagnitude);
            return start + rail * progress;
        }

        private void OnDrawGizmos()
        {
            if (railStart == null || railEnd == null)
                return;

            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(railStart.position, railEnd.position);
        }
    }
}
