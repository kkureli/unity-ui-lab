using UnityEngine;

namespace UILab
{
    public enum AppScreen
    {
        MainMenu,
        Playing,
        Paused
    }

    public class ScreenFlowController : MonoBehaviour
    {
        public AppScreen Current { get; private set; } = AppScreen.MainMenu;

        private GameObject _mainMenu;
        private GameObject _hud;
        private GameObject _pause;
        private UnityEngine.UI.Text _scoreText;
        private int _score;

        public void Bind(GameObject mainMenu, GameObject hud, GameObject pause, UnityEngine.UI.Text scoreText)
        {
            _mainMenu = mainMenu;
            _hud = hud;
            _pause = pause;
            _scoreText = scoreText;
            Show(AppScreen.MainMenu);
        }

        public void Show(AppScreen screen)
        {
            Current = screen;
            Time.timeScale = screen == AppScreen.Paused ? 0f : 1f;

            if (_mainMenu != null) _mainMenu.SetActive(screen == AppScreen.MainMenu);
            if (_hud != null) _hud.SetActive(screen == AppScreen.Playing || screen == AppScreen.Paused);
            if (_pause != null) _pause.SetActive(screen == AppScreen.Paused);
        }

        public void StartGame()
        {
            _score = 0;
            RefreshScore();
            Show(AppScreen.Playing);
        }

        public void Pause() => Show(AppScreen.Paused);

        public void Resume() => Show(AppScreen.Playing);

        public void Restart()
        {
            _score = 0;
            RefreshScore();
            Show(AppScreen.Playing);
        }

        public void QuitToMenu()
        {
            _score = 0;
            RefreshScore();
            Show(AppScreen.MainMenu);
        }

        public void AddScore(int amount)
        {
            if (Current != AppScreen.Playing) return;
            _score += amount;
            RefreshScore();
        }

        private void RefreshScore()
        {
            if (_scoreText != null)
            {
                _scoreText.text = $"Score: {_score}";
            }
        }

        private void Update()
        {
            if (Current == AppScreen.Playing && Input.GetKeyDown(KeyCode.Space))
            {
                AddScore(1);
            }

            if (Current == AppScreen.Playing && Input.GetKeyDown(KeyCode.Escape))
            {
                Pause();
            }
            else if (Current == AppScreen.Paused && Input.GetKeyDown(KeyCode.Escape))
            {
                Resume();
            }
        }
    }
}
