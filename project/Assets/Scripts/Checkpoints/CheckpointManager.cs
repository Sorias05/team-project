using System.Collections.Generic;
using UnityEngine;

namespace PathOfShadows
{
    /// <summary>
    /// Pamięta ostatni aktywny punkt kontrolny. Świeci się zawsze tylko jeden z nich.
    /// </summary>
    [DisallowMultipleComponent]
    public class CheckpointManager : MonoBehaviour
    {
        [Tooltip("Punkt aktywny od początku poziomu.")]
        [SerializeField] private Checkpoint startCheckpoint;

        // Raz użyty punkt nie aktywuje się ponownie, więc powrót nie cofa postępu.
        private readonly HashSet<Checkpoint> usedCheckpoints = new();

        /// <summary>Ostatni aktywny punkt kontrolny.</summary>
        public Checkpoint Current { get; private set; }

        private void Start()
        {
            Activate(startCheckpoint);
        }

        /// <summary>Ustawia punkt jako ostatni, o ile nie był już wcześniej użyty.</summary>
        public void Activate(Checkpoint checkpoint)
        {
            if (!usedCheckpoints.Add(checkpoint))
                return;

            if (Current != null)
                Current.SetLit(false);

            Current = checkpoint;
            Current.SetLit(true);
        }
    }
}
