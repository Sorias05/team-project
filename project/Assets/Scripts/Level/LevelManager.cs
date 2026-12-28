using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PathOfShadows
{
    /// <summary>
    /// Mierzy czas poziomu i kończy go, gdy cień dotrze do wyjścia.
    /// Po ukończeniu poziomu sterowanie jest wyłączone, a ekran ciemnieje i scena ładuje się od nowa.
    /// </summary>
    [RequireComponent(typeof(GameModeManager))]
    [RequireComponent(typeof(CheckpointManager))]
    [RequireComponent(typeof(DirectorController))]
    [DisallowMultipleComponent]
    public class LevelManager : MonoBehaviour
    {
        [Tooltip("Nazwa pokazywana graczowi.")]
        [SerializeField] private string levelDisplayName = "Poziom 1";

        [Header("Przejście")]
        [Tooltip("Zasłona, która ściemnia ekran między scenami.")]
        [SerializeField] private ScreenFader fader;

        [Tooltip("Ile sekund po dotarciu do wyjścia ekran zaczyna ciemnieć.")]
        [SerializeField, Min(0f)] private float loadDelay = 2f;

        /// <summary>Wywoływane raz, gdy cień dotrze do wyjścia.</summary>
        public event Action<LevelResult> LevelCompleted;

        /// <summary>Nazwa pokazywana graczowi.</summary>
        public string LevelDisplayName => levelDisplayName;

        /// <summary>Czas od początku poziomu w sekundach.</summary>
        public float ElapsedTime { get; private set; }

        /// <summary>Wynik poziomu albo null, jeśli poziom jeszcze trwa.</summary>
        public LevelResult Result { get; private set; }

        /// <summary>Czy cień dotarł już do wyjścia.</summary>
        public bool IsCompleted => Result != null;

        private void Update()
        {
            if (!IsCompleted)
                ElapsedTime += Time.deltaTime;
        }

        /// <summary>Kończy poziom. Kolejne wywołania nic nie robią.</summary>
        public void CompleteLevel()
        {
            if (IsCompleted)
                return;

            CheckpointManager checkpoints = GetComponent<CheckpointManager>();
            Result = new LevelResult(
                levelDisplayName,
                ElapsedTime,
                checkpoints.DeathCount,
                checkpoints.ReachedCount,
                checkpoints.TotalCount);

            DisableControls(checkpoints);

            Debug.Log($"Poziom ukończony: {Result.LevelName}, czas {Result.TimeText}, śmierci: {Result.Deaths}");
            LevelCompleted?.Invoke(Result);
            StartCoroutine(LeaveLevel());
        }

        private IEnumerator LeaveLevel()
        {
            yield return new WaitForSeconds(loadDelay);
            fader.LoadScene(SceneManager.GetActiveScene().path);
        }

        // Po ukończeniu poziomu cień stoi i jest bezpieczny, a Tab, R i światła nie działają.
        private void DisableControls(CheckpointManager checkpoints)
        {
            GetComponent<GameModeManager>().enabled = false;
            GetComponent<DirectorController>().enabled = false;
            checkpoints.enabled = false;

            ShadowPlayerController player = FindAnyObjectByType<ShadowPlayerController>();
            player.GetComponent<LightDetector>().enabled = false;
            player.enabled = false;
        }
    }
}
