using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace PathOfShadows
{
    /// <summary>
    /// Menu główne: Graj, Wybór poziomu i Wyjście.
    /// Poziomy to kolejne sceny za menu na liście Scene List w Build Profiles.
    /// </summary>
    public class MainMenu : UiScreen
    {
        private const int FirstLevelIndex = 1;
        private const string HiddenClass = "menu__list--hidden";

        [Tooltip("Zasłona, która ściemnia ekran między scenami.")]
        [SerializeField] private ScreenFader fader;

        private VisualElement mainList;
        private VisualElement levelList;

        protected override void OnReady(VisualElement root)
        {
            mainList = root.Q("menu-main");
            levelList = root.Q("menu-levels");

            // Mysz zaznacza pozycję tak samo jak strzałki na klawiaturze.
            root.Query<Button>().ForEach(button =>
                button.RegisterCallback<PointerEnterEvent>(_ => button.Focus()));

            root.Q<Button>("menu-play").clicked += () => LoadLevel(0);
            root.Q<Button>("menu-choose").clicked += () => ShowLevels(true);
            root.Q<Button>("menu-back").clicked += () => ShowLevels(false);
            root.Q<Button>("menu-quit").clicked += Quit;

            var levelButtons = levelList.Query<Button>(className: "menu__level").ToList();
            for (int i = 0; i < levelButtons.Count; i++)
            {
                int levelNumber = i;
                levelButtons[i].clicked += () => LoadLevel(levelNumber);
            }

            ShowLevels(false);
        }

        private void LoadLevel(int levelNumber)
        {
            fader.LoadScene(SceneUtility.GetScenePathByBuildIndex(FirstLevelIndex + levelNumber));
        }

        private void ShowLevels(bool isLevelList)
        {
            mainList.EnableInClassList(HiddenClass, isLevelList);
            levelList.EnableInClassList(HiddenClass, !isLevelList);

            // Ukryty przycisk nie przyjmie zaznaczenia, więc trzeba poczekać na zmianę wyglądu.
            VisualElement shownList = isLevelList ? levelList : mainList;
            shownList.schedule.Execute(() => shownList.Q<Button>().Focus());
        }

        private static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
