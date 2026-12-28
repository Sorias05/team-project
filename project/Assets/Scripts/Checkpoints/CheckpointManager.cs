using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PathOfShadows
{
    /// <summary>
    /// Pamięta ostatni aktywny punkt kontrolny i przywraca z niego grę
    /// po śmierci cienia albo po wciśnięciu R. Liczy też śmierci na poziomie.
    /// </summary>
    // Start po innych obiektach: światła najpierw ustawiają się na swoich miejscach,
    // a dopiero potem menedżer zapamiętuje ich położenie.
    [DefaultExecutionOrder(100)]
    [RequireComponent(typeof(GameModeManager))]
    [DisallowMultipleComponent]
    public class CheckpointManager : MonoBehaviour
    {
        [Tooltip("Punkt aktywny od początku poziomu.")]
        [SerializeField] private Checkpoint startCheckpoint;

        // Raz użyty punkt nie aktywuje się ponownie, więc powrót nie cofa postępu.
        private readonly HashSet<Checkpoint> usedCheckpoints = new();

        private GameModeManager modeManager;
        private ShadowPlayerController player;
        private LightDetector detector;
        private IResettable[] resettables;

        /// <summary>Wywoływane po każdej śmierci, z nową liczbą śmierci.</summary>
        public event Action<int> DeathCountChanged;

        /// <summary>Ostatni aktywny punkt kontrolny.</summary>
        public Checkpoint Current { get; private set; }

        /// <summary>Ile razy cień zginął na tym poziomie.</summary>
        public int DeathCount { get; private set; }

        /// <summary>Ile punktów kontrolnych aktywował gracz.</summary>
        public int ReachedCount => usedCheckpoints.Count;

        /// <summary>Ile punktów kontrolnych jest na poziomie.</summary>
        public int TotalCount { get; private set; }

        private void Awake()
        {
            modeManager = GetComponent<GameModeManager>();

            // Postać jest prefabem, więc trzeba ją znaleźć na scenie.
            player = FindAnyObjectByType<ShadowPlayerController>();
            detector = player.GetComponent<LightDetector>();
            TotalCount = FindObjectsByType<Checkpoint>().Length;
            resettables = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include)
                .OfType<IResettable>()
                .ToArray();
        }

        private void OnEnable()
        {
            detector.Died += OnDied;
        }

        private void OnDisable()
        {
            if (detector != null)
                detector.Died -= OnDied;
        }

        private void Start()
        {
            Activate(startCheckpoint);
        }

        private void Update()
        {
            bool evaporated = detector.IsDead && detector.DeathProgress >= 1f;
            if (evaporated || GameInput.RestartPressed)
                Respawn();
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

            foreach (IResettable resettable in resettables)
                resettable.SaveState();
        }

        /// <summary>Cofa światła i cień do stanu z ostatniego punktu kontrolnego.</summary>
        public void Respawn()
        {
            foreach (IResettable resettable in resettables)
                resettable.RestoreState();

            player.PlaceAt(Current.SpawnPosition);
            detector.Revive();

            // Gdyby na punkt padało światło, cień ginąłby bez końca.
            // W trybie Reżysera jest bezpieczny, a gracz może przesunąć światło.
            if (modeManager.CurrentMode == GameMode.Performer && detector.IsLit)
                modeManager.TrySwitchMode();
        }

        private void OnDied()
        {
            DeathCount++;
            DeathCountChanged?.Invoke(DeathCount);
        }
    }
}
