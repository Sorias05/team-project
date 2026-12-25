using UnityEngine;

namespace PathOfShadows
{
    /// <summary>
    /// Wspólna podstawa świateł, którymi porusza gracz.
    /// Polecenia ruchu przesuwają cel, a światło płynnie do niego dojeżdża.
    /// </summary>
    [RequireComponent(typeof(LightSource))]
    [DisallowMultipleComponent]
    public abstract class LightMover : MonoBehaviour
    {
        [Header("Ruch")]
        [Tooltip("Największa prędkość w jednostkach na sekundę.")]
        [SerializeField, Min(0.1f)] private float moveSpeed = 5f;

        [Tooltip("Przybliżony czas dojazdu do celu w sekundach. Im większy, tym łagodniejszy ruch.")]
        [SerializeField, Min(0f)] private float smoothTime = 0.12f;

        [Header("Wybór")]
        [Tooltip("Obiekt widoczny tylko wtedy, gdy to światło jest wybrane.")]
        [SerializeField] private GameObject selectionHighlight;

        private Vector2 targetPosition;
        private Vector2 velocity;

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
            Vector2 position = Vector2.SmoothDamp(
                transform.position, targetPosition, ref velocity, smoothTime);
            SetPosition(position);
        }

        /// <summary>Przesuwa światło w podanym kierunku. Wywoływać w każdej klatce ruchu.</summary>
        public void Move(Vector2 direction)
        {
            Vector2 step = Vector2.ClampMagnitude(direction, 1f) * (moveSpeed * Time.deltaTime);
            targetPosition = Constrain(targetPosition + step);
        }

        /// <summary>Prowadzi światło w stronę punktu, na przykład kursora. Wywoływać w każdej klatce ruchu.</summary>
        public void MoveTowards(Vector2 point)
        {
            targetPosition = Constrain(
                Vector2.MoveTowards(targetPosition, Constrain(point), moveSpeed * Time.deltaTime));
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

        private void SetPosition(Vector2 position)
        {
            transform.position = new Vector3(position.x, position.y, transform.position.z);
        }
    }
}
