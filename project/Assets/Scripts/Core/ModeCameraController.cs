using UnityEngine;

namespace PathOfShadows
{
    /// <summary>
    /// Kamera zależna od trybu: w trybie Reżysera pokazuje cały poziom,
    /// w trybie Wykonawcy przybliża się i podąża za cieniem.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    [DisallowMultipleComponent]
    public class ModeCameraController : MonoBehaviour
    {
        // Proporcje ekranu, dla których ustawia się widok Reżysera.
        private const float ReferenceAspect = 16f / 9f;

        [Tooltip("Menedżer trybów z obiektu GameSystems.")]
        [SerializeField] private GameModeManager modeManager;

        [Header("Reżyser: cały poziom")]
        [Tooltip("Środek widoku całego poziomu.")]
        [SerializeField] private Vector2 directorPosition;

        [Tooltip("Połowa wysokości widoku w jednostkach świata.")]
        [SerializeField, Min(0.1f)] private float directorSize = 6f;

        [Header("Wykonawca: podążanie za cieniem")]
        [Tooltip("Postać, za którą podąża kamera.")]
        [SerializeField] private Transform performerTarget;

        [Tooltip("Przesunięcie środka widoku względem stóp postaci.")]
        [SerializeField] private Vector2 performerOffset = new(0f, 1.8f);

        [Tooltip("Połowa wysokości widoku w jednostkach świata.")]
        [SerializeField, Min(0.1f)] private float performerSize = 3.375f;

        [Header("Ruch")]
        [Tooltip("Przybliżony czas przejazdu kamery w sekundach.")]
        [SerializeField, Min(0f)] private float smoothTime = 0.25f;

        private Camera cam;
        private Vector2 positionVelocity;
        private float sizeVelocity;

        private void Awake()
        {
            cam = GetComponent<Camera>();
        }

        private void Start()
        {
            // Poziom zaczyna się od razu we właściwym widoku, bez przejazdu.
            GetTargetView(out Vector2 position, out float size);
            ApplyView(position, size);
        }

        private void LateUpdate()
        {
            GetTargetView(out Vector2 targetPosition, out float targetSize);

            Vector2 position = Vector2.SmoothDamp(
                transform.position, targetPosition, ref positionVelocity, smoothTime);
            float size = Mathf.SmoothDamp(
                cam.orthographicSize, targetSize, ref sizeVelocity, smoothTime);

            ApplyView(position, size);
        }

        private void GetTargetView(out Vector2 position, out float size)
        {
            // Na węższym ekranie widok jest wyższy, żeby cały poziom nadal się mieścił.
            float fullSize = directorSize * Mathf.Max(1f, ReferenceAspect / cam.aspect);

            if (modeManager.CurrentMode == GameMode.Director || performerTarget == null)
            {
                position = directorPosition;
                size = fullSize;
                return;
            }

            size = Mathf.Min(performerSize, fullSize);
            position = ClampToLevel((Vector2)performerTarget.position + performerOffset, size, fullSize);
        }

        // Zbliżenie nigdy nie pokazuje niczego poza widokiem całego poziomu.
        private Vector2 ClampToLevel(Vector2 position, float size, float fullSize)
        {
            float maxOffsetY = fullSize - size;
            float maxOffsetX = maxOffsetY * cam.aspect;

            return new Vector2(
                Mathf.Clamp(position.x, directorPosition.x - maxOffsetX, directorPosition.x + maxOffsetX),
                Mathf.Clamp(position.y, directorPosition.y - maxOffsetY, directorPosition.y + maxOffsetY));
        }

        private void ApplyView(Vector2 position, float size)
        {
            transform.position = new Vector3(position.x, position.y, transform.position.z);
            cam.orthographicSize = size;
        }

#if UNITY_EDITOR
        [ContextMenu("Use current camera as Director view")]
        private void UseCurrentCameraAsDirectorView()
        {
            UnityEditor.Undo.RecordObject(this, "Set Director view");
            directorPosition = transform.position;
            directorSize = GetComponent<Camera>().orthographicSize;
            UnityEditor.EditorUtility.SetDirty(this);
        }
#endif
    }
}
