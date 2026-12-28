using UnityEngine;

namespace PathOfShadows
{
    /// <summary>
    /// Cienisty most. Jest twardy tylko wtedy, gdy cały leży w cieniu.
    /// Oświetlony staje się półprzezroczysty i nie da się na nim stanąć.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    [DisallowMultipleComponent]
    public class ShadowBridge : MonoBehaviour
    {
        [Tooltip("Obrazek mostu.")]
        [SerializeField] private SpriteRenderer visual;

        [Tooltip("Odstęp między sprawdzanymi punktami w jednostkach świata.")]
        [SerializeField, Min(0.05f)] private float checkSpacing = 0.25f;

        [Tooltip("Przezroczystość mostu, gdy pada na niego światło.")]
        [SerializeField, Range(0f, 1f)] private float litAlpha = 0.5f;

        private BoxCollider2D box;

        /// <summary>Czy po moście można teraz przejść.</summary>
        public bool IsSolid => box.enabled;

        private void Awake()
        {
            box = GetComponent<BoxCollider2D>();
        }

        private void Start()
        {
            SetSolid(!IsAnyPointLit());
        }

        private void FixedUpdate()
        {
            bool isSolid = !IsAnyPointLit();
            if (isSolid != IsSolid)
                SetSolid(isSolid);
        }

        private void SetSolid(bool isSolid)
        {
            box.enabled = isSolid;

            Color color = visual.color;
            color.a = isSolid ? 1f : litAlpha;
            visual.color = color;
        }

        // Sprawdza punkty wzdłuż górnej krawędzi mostu, razem z oboma końcami.
        private bool IsAnyPointLit()
        {
            Vector2 topLeft = transform.TransformPoint(box.offset + new Vector2(-box.size.x, box.size.y) * 0.5f);
            Vector2 topRight = transform.TransformPoint(box.offset + box.size * 0.5f);
            int segments = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(topLeft, topRight) / checkSpacing));

            for (int i = 0; i <= segments; i++)
            {
                if (LightQuery.IsPointLit(Vector2.Lerp(topLeft, topRight, (float)i / segments)))
                    return true;
            }

            return false;
        }
    }
}
