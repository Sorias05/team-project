using UnityEngine;

namespace PathOfShadows
{
    /// <summary>
    /// Wspólna podstawa świateł, którymi porusza gracz.
    /// Polecenia ruchu przesuwają cel, a światło płynnie do niego dojeżdża.
    /// Ani cel, ani światło nie przechodzą przez przeszkody.
    /// </summary>
    [RequireComponent(typeof(LightSource))]
    [DisallowMultipleComponent]
    public abstract class LightMover : MonoBehaviour
    {
        // Mały odstęp od ściany, żeby światło nigdy się w nią nie wbiło.
        private const float WallGap = 0.01f;

        // Ruch prawie równoległy do dotykanej ściany nie jest wjazdem w ścianę.
        private const float TouchTolerance = 0.01f;

        [Header("Ruch")]
        [Tooltip("Największa prędkość w jednostkach na sekundę.")]
        [SerializeField, Min(0.1f)] private float moveSpeed = 5f;

        [Tooltip("Przybliżony czas dojazdu do celu w sekundach. Im większy, tym łagodniejszy ruch.")]
        [SerializeField, Min(0f)] private float smoothTime = 0.12f;

        [Tooltip("Promień obudowy: w takiej odległości światło zatrzymuje się przed ścianą.")]
        [SerializeField, Min(0.05f)] private float bodyRadius = 0.3f;

        [Header("Wybór")]
        [Tooltip("Obiekt widoczny tylko wtedy, gdy to światło jest wybrane.")]
        [SerializeField] private GameObject selectionHighlight;

        private Vector2 targetPosition;
        private Vector2 velocity;

        /// <summary>Czy światło zatrzymane przez ścianę może przesuwać się wzdłuż niej.</summary>
        protected abstract bool SlidesAlongWalls { get; }

        protected virtual void Awake()
        {
            SetSelected(false);
        }

        protected virtual void Start()
        {
            // Światło ustawione na scenie poza dozwolonym miejscem od razu do niego wraca.
            targetPosition = Constrain(transform.position);
            SetPosition(targetPosition);
        }

        private void LateUpdate()
        {
            Vector2 position = transform.position;
            Vector2 nextPosition = Vector2.SmoothDamp(position, targetPosition, ref velocity, smoothTime);
            SetPosition(MoveUntilWall(position, nextPosition));
        }

        /// <summary>Przesuwa światło w podanym kierunku. Wywoływać w każdej klatce ruchu.</summary>
        public void Move(Vector2 direction)
        {
            Vector2 step = Vector2.ClampMagnitude(direction, 1f) * (moveSpeed * Time.deltaTime);
            MoveTarget(targetPosition + step);
        }

        /// <summary>Prowadzi światło w stronę punktu, na przykład kursora. Wywoływać w każdej klatce ruchu.</summary>
        public void MoveTowards(Vector2 point)
        {
            MoveTarget(Vector2.MoveTowards(targetPosition, Constrain(point), moveSpeed * Time.deltaTime));
        }

        /// <summary>Zatrzymuje światło dokładnie tam, gdzie teraz jest.</summary>
        public void Stop()
        {
            targetPosition = transform.position;
            velocity = Vector2.zero;
        }

        /// <summary>Włącza lub wyłącza podświetlenie wybranego światła.</summary>
        public void SetSelected(bool isSelected)
        {
            if (selectionHighlight != null)
                selectionHighlight.SetActive(isSelected);
        }

        /// <summary>Zwraca najbliższe miejsce, w którym światło może się znaleźć.</summary>
        protected abstract Vector2 Constrain(Vector2 position);

        private void MoveTarget(Vector2 position)
        {
            targetPosition = MoveUntilWall(targetPosition, Constrain(position));
        }

        // Zwraca miejsce, do którego światło dotrze po drodze z jednego punktu do drugiego.
        private Vector2 MoveUntilWall(Vector2 from, Vector2 to)
        {
            if (!HitsWall(from, to, out Vector2 stopPosition, out Vector2 wallNormal) || !SlidesAlongWalls)
                return stopPosition;

            // Reszta ruchu idzie wzdłuż ściany, a w rogu zatrzymuje ją druga ściana.
            Vector2 remaining = to - stopPosition;
            Vector2 slide = remaining - Vector2.Dot(remaining, wallNormal) * wallNormal;
            HitsWall(stopPosition, Constrain(stopPosition + slide), out stopPosition, out _);
            return stopPosition;
        }

        private bool HitsWall(Vector2 from, Vector2 to, out Vector2 stopPosition, out Vector2 wallNormal)
        {
            stopPosition = to;
            wallNormal = Vector2.zero;

            Vector2 path = to - from;
            float distance = path.magnitude;
            if (distance < Mathf.Epsilon)
                return false;

            Vector2 direction = path / distance;
            RaycastHit2D hit = Physics2D.CircleCast(
                from, bodyRadius, direction, distance + WallGap, LightQuery.ObstacleMask);
            if (!hit)
                return false;

            // Światło już dotyka ściany: może się od niej odsunąć albo jechać wzdłuż niej.
            if (hit.distance <= 0f)
            {
                Vector2 awayFromWall = (from - hit.collider.ClosestPoint(from)).normalized;
                if (Vector2.Dot(awayFromWall, direction) >= -TouchTolerance)
                    return false;

                stopPosition = from;
                wallNormal = awayFromWall;
                return true;
            }

            stopPosition = from + direction * Mathf.Max(0f, hit.distance - WallGap);
            wallNormal = hit.normal;
            return true;
        }

        private void SetPosition(Vector2 position)
        {
            transform.position = new Vector3(position.x, position.y, transform.position.z);
        }
    }
}
