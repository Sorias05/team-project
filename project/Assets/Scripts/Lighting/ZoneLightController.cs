using UnityEngine;

namespace PathOfShadows
{
    /// <summary>
    /// Wolny płomyk: porusza się we wszystkie strony w obrębie prostokątnej strefy.
    /// Środkiem strefy jest miejsce, w którym płomyk stoi na scenie.
    /// </summary>
    public class ZoneLightController : LightMover
    {
        [Header("Strefa")]
        [Tooltip("Szerokość i wysokość strefy w jednostkach świata.")]
        [SerializeField] private Vector2 zoneSize = new(6f, 3f);

        private Vector2 zoneCenter;

        protected override bool SlidesAlongWalls => true;

        protected override void Awake()
        {
            base.Awake();
            zoneCenter = transform.position;
        }

        protected override Vector2 Constrain(Vector2 position)
        {
            Vector2 halfSize = zoneSize * 0.5f;
            return new Vector2(
                Mathf.Clamp(position.x, zoneCenter.x - halfSize.x, zoneCenter.x + halfSize.x),
                Mathf.Clamp(position.y, zoneCenter.y - halfSize.y, zoneCenter.y + halfSize.y));
        }

        private void OnDrawGizmos()
        {
            // W trakcie gry płomyk się rusza, ale jego strefa stoi w miejscu.
            Vector3 center = Application.isPlaying ? (Vector3)zoneCenter : transform.position;

            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(center, zoneSize);
        }
    }
}
