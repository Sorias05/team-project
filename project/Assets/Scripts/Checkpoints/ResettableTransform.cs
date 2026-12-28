using UnityEngine;

namespace PathOfShadows
{
    /// <summary>Zapamiętuje i przywraca położenie obiektu, na przykład światła.</summary>
    [DisallowMultipleComponent]
    public class ResettableTransform : MonoBehaviour, IResettable
    {
        private Vector3 savedPosition;

        public void SaveState()
        {
            savedPosition = transform.position;
        }

        public void RestoreState()
        {
            transform.position = savedPosition;

            // Bez zatrzymania światło wróciłoby do celu, do którego jechało wcześniej.
            if (TryGetComponent(out LightMover mover))
                mover.Stop();
        }
    }
}
