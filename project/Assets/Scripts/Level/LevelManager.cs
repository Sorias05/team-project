using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PathOfShadows
{
    /// <summary>
    /// Mierzy czas poziomu i kończy go, gdy cień dotrze do wyjścia.
    /// Po ukończeniu poziomu sterowanie jest wyłączone. Stąd gra przechodzi do innych scen:
    /// kolejność poziomów to kolejność na liście Scene List w Build Profiles.
    /// </summary>
    [RequireComponent(typeof(GameModeManager))]
    [RequireComponent(typeof(CheckpointManager))]
    [RequireComponent(typeof(DirectorController))]
    [DisallowMultipleComponent]
    public class LevelManager : MonoBehaviour
    {
        private const string MenuScenePath = "Assets/Scenes/MainMenu.unity";
        private const string LevelPathPrefix = "Assets/Scenes/Level_";

        [Tooltip("Nazwa pokazywana graczowi.")]
        [SerializeField] private string levelDisplayName = "Poziom 1";

        [Tooltip("Zasłona, która ściemnia ekran między scenami.")]
        [SerializeField] private ScreenFader fader;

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

        /// <summary>Czy po tym poziomie jest następny.</summary>
        public bool HasNextLevel => NextLevelPath != null;

        // Ścieżka następnej sceny z listy albo null, jeśli to nie poziom lub obecnej sceny nie ma na liście.
        private static string NextLevelPath
        {
            get
            {
                int index = SceneManager.GetActiveScene().buildIndex;
                if (index < 0 || index + 1 >= SceneManager.sceneCountInBuildSettings)
                    return null;

                string path = SceneUtility.GetScenePathByBuildIndex(index + 1);
                return path.StartsWith(LevelPathPrefix, StringComparison.Ordinal) ? path : null;
            }
        }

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
        }

        /// <summary>Ładuje następny poziom, a po ostatnim menu główne.</summary>
        public void LoadNextLevel()
        {
            if (HasNextLevel)
                fader.LoadScene(NextLevelPath);
            else
                LoadMenu();
        }

        /// <summary>Zaczyna ten sam poziom od nowa.</summary>
        public void RestartLevel()
        {
            fader.LoadScene(SceneManager.GetActiveScene().path);
        }

        /// <summary>Wraca do menu głównego.</summary>
        public void LoadMenu()
        {
            fader.LoadScene(MenuScenePath);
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
