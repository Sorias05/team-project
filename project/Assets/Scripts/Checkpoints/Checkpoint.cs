using UnityEngine;

namespace PathOfShadows
{
    /// <summary>
    /// Punkt kontrolny. Gdy cień go dotknie, lampa zapala się na niebiesko,
    /// a punkt zgłasza się do menedżera jako ostatni.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    [DisallowMultipleComponent]
    public class Checkpoint : MonoBehaviour
    {
        [Tooltip("Miejsce, w którym pojawi się cień (pozycja jego stóp).")]
        [SerializeField] private Transform spawnPoint;

        [Header("Wygląd")]
        [Tooltip("Lampa na słupku.")]
        [SerializeField] private SpriteRenderer lamp;

        [Tooltip("Poświata widoczna tylko wtedy, gdy punkt jest aktywny.")]
        [SerializeField] private SpriteRenderer glow;

        [SerializeField] private Color activeColor = new Color32(0x6F, 0xB7, 0xFF, 0xFF);
        [SerializeField] private Color inactiveColor = new Color32(0x55, 0x58, 0x6A, 0xFF);

        private CheckpointManager manager;

        /// <summary>Miejsce, w którym pojawi się cień.</summary>
        public Vector2 SpawnPosition => spawnPoint.position;

        // Unity wywołuje Reset przy dodaniu komponentu w edytorze.
        private void Reset()
        {
            GetComponent<BoxCollider2D>().isTrigger = true;
        }

        private void Awake()
        {
            // Punkt kontrolny jest prefabem, więc menedżera szuka na scenie.
            manager = FindAnyObjectByType<CheckpointManager>();
            SetLit(false);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<ShadowPlayerController>() != null)
                manager.Activate(this);
        }

        /// <summary>Zapala albo gasi lampę punktu.</summary>
        public void SetLit(bool isLit)
        {
            lamp.color = isLit ? activeColor : inactiveColor;
            glow.enabled = isLit;
        }

        // Niebieski okrąg w oknie Scene to miejsce, w którym pojawi się cień.
        private void OnDrawGizmosSelected()
        {
            if (spawnPoint == null)
                return;

            Gizmos.color = activeColor;
            Gizmos.DrawWireSphere(spawnPoint.position, 0.15f);
        }
    }
}
