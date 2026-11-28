using UnityEngine;
using UnityEngine.SceneManagement;

namespace FPS
{
    public class GameManager : MonoBehaviour
    {
        #region UNITY INSPECTOR FIELDS

        // ============================================================================================
        //  UNITY INSPECTOR FIELDS
        // ============================================================================================

        [Header("Game Parameters")]

        [SerializeField]
        private FPS.LifeManager _lifeManager;

        [SerializeField]
        private FPS.ScoreManager _scoreManager;

        [Header("Scene Manager")]

        [SerializeField]
        private string _mainMenuScene = string.Empty;

        [SerializeField]
        private string _firstLevelScene = string.Empty;

        [SerializeField]
        private string _victoryScene = string.Empty;

        [SerializeField]
        private string _defeatScene = string.Empty;

        #endregion

        #region PRIVATE MEMBERS

        // ============================================================================================
        //  PRIVATE MEMBERS
        // ============================================================================================

        private GameObject _playerReference;

        private bool _isPaused = false;

        #endregion

        #region PUBLIC MEMBERS

        // ============================================================================================
        //  PUBLIC MEMBERS
        // ============================================================================================

        public static GameManager Instance { get; private set; }

        public FPS.LifeManager LifeManager => _lifeManager;

        public FPS.ScoreManager ScoreManager => _scoreManager;

        public GameObject PlayerReference => _playerReference;

        public bool IsPaused => _isPaused;

        #endregion

        #region PRIVATE METHODS

        // ============================================================================================
        //  PRIVATE METHODS
        // ============================================================================================

        private void HandleOnGameOver()
        {
            LoseGame();
        }

        private void HandleOnDeath()
        {
            _lifeManager.LoseLives(1);

            if (_lifeManager.IsGameOver == false)
            {
                RestartLevel();
            }
        }

        private void HandlePausePressed()
        {
            TogglePause();
        }

        private void BindReferences()
        {
            _playerReference = GameObject.FindGameObjectWithTag("Player");

            if (_playerReference != null)
            {
                FPS.HealthSystem playerHealthSystemComponent = _playerReference.GetComponent<FPS.HealthSystem>();

                if (playerHealthSystemComponent != null)
                {
                    playerHealthSystemComponent.OnDeath += HandleOnDeath;
                }

                FPS.PlayerInputController playerInputControllerComponent = _playerReference.GetComponent<FPS.PlayerInputController>();

                if (playerInputControllerComponent != null)
                {
                    playerInputControllerComponent.PausePressed += HandlePausePressed;
                }
            }
        }

        private void UnbindReferences()
        {
            if (_playerReference != null)
            {
                FPS.HealthSystem playerHealthSystemComponent = _playerReference.GetComponent<FPS.HealthSystem>();

                if (playerHealthSystemComponent != null)
                {
                    playerHealthSystemComponent.OnDeath -= HandleOnDeath;
                }

                FPS.PlayerInputController playerInputControllerComponent = _playerReference.GetComponent<FPS.PlayerInputController>();

                if (playerInputControllerComponent != null)
                {
                    playerInputControllerComponent.PausePressed -= HandlePausePressed;
                }

                _playerReference = null;
            }
        }

        private void HandleOnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            UnbindReferences();

            BindReferences();
        }

        #endregion

        #region PUBLIC METHODS

        // ============================================================================================
        //  PUBLIC METHODS
        // ============================================================================================

        public void SetPause(bool pause)
        {
            _isPaused = pause;

            Time.timeScale = pause ? 0.0f : 1.0f;
        }

        public void TogglePause()
        {
            SetPause(!_isPaused);
        }

        public void StartGame()
        {
            SetPause(false);

            _lifeManager.ResetLives();

            SceneManager.LoadScene(_firstLevelScene);
        }

        public void WinGame()
        {
            SetPause(false);

            SceneManager.LoadScene(_victoryScene);
        }

        public void LoseGame()
        {
            SetPause(false);

            SceneManager.LoadScene(_defeatScene);
        }

        public void NextLevel()
        {
            SetPause(false);

            Scene currentScene = SceneManager.GetActiveScene();

            int nextSceneIndex = currentScene.buildIndex + 1;

            if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(nextSceneIndex);
            }
            else
            {
                WinGame();
            }
        }

        public void RestartLevel()
        {
            SetPause(false);

            Scene currentScene = SceneManager.GetActiveScene();

            SceneManager.LoadScene(currentScene.buildIndex);
        }

        public void ReturnToMainMenu()
        {
            SetPause(false);

            SceneManager.LoadScene(_mainMenuScene);
        }

        public void QuitGame()
        {
            #if UNITY_EDITOR

            UnityEditor.EditorApplication.isPlaying = false;

            #else

            Application.Quit();

            #endif
        }

        #endregion

        #region UNITY MONOBEHAVIOUR METHODS

        // ============================================================================================
        //  UNITY MONOBEHAVIOUR METHODS
        // ============================================================================================

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);

                return;
            }

            Instance = this;


            DontDestroyOnLoad(gameObject);

            _lifeManager.Initialize();

            _scoreManager.Initialize();
        }

        private void OnEnable()
        {
            _lifeManager.OnGameOver += HandleOnGameOver;

            SceneManager.sceneLoaded += HandleOnSceneLoaded;
        }

        private void OnDisable()
        {
            _lifeManager.OnGameOver -= HandleOnGameOver;

            SceneManager.sceneLoaded -= HandleOnSceneLoaded;
        }

        #endregion
    }
}
