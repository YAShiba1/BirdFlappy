using UnityEngine;

public class Game : MonoBehaviour
{
    [SerializeField] private Player _player;
    [SerializeField] private EnemySpawner _enemySpawner;
    [SerializeField] private SawSpawner _playerSawSpawner;
    [SerializeField] private SawSpawner _enemySawSpawner;
    [SerializeField] private StartScreen _startScreen;
    [SerializeField] private EndScreen _endScreen;

    private void OnEnable()
    {
        _startScreen.PlayButtonClicked += OnPlayButtonClick;
        _endScreen.RestartButtonClicked += OnRestartButtonClick;
        _player.Died += OnGameOver;
    }

    private void OnDisable()
    {
        _startScreen.PlayButtonClicked -= OnPlayButtonClick;
        _endScreen.RestartButtonClicked -= OnRestartButtonClick;
        _player.Died -= OnGameOver;
    }

    private void Start()
    {
        Time.timeScale = 0;
        _startScreen.Open();
    }

    private void OnGameOver()
    {
        Time.timeScale = 0;
        _endScreen.Open();
    }

    private void OnRestartButtonClick()
    {
        _endScreen.Close();

        StartGame();
    }

    private void OnPlayButtonClick()
    {
        _startScreen.Close();

        StartGame();
    }

    private void StartGame()
    {
        _player.ResetState();

        _enemySpawner.ResetSpawner();
        _playerSawSpawner.ResetSpawner();
        _enemySawSpawner.ResetSpawner();

        Time.timeScale = 1;
    }
}