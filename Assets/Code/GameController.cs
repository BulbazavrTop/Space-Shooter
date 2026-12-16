using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameController : MonoBehaviour
{
    public GameObject gameOverUI;
    public static float gameSpeed;
    public GameObject itemSpawner;
    Spawner itemSpawnerS;
    public GameObject obstacleSpawner;
    Spawner obstacleSpawnerS;

    public int score;
    public GameObject scoreObj;
    public TMP_Text scoreText;

    float scoreTimer = 1f;


    public enum GameState
    {
        Playing,
        GameOver
    }

    public GameState gameState = GameState.Playing;

    [Range(0,5)]
    public float gameSpeedRegulator;
    public float speedRate = 0.5f;
    public float gameSpeedMax = 10;

    public static GameController Instance;

    void Awake()
    {
        Instance = this;
        itemSpawnerS = itemSpawner.GetComponent<Spawner>();
        obstacleSpawnerS = obstacleSpawner.GetComponent<Spawner>();
        scoreText = scoreObj.GetComponentInChildren<TMP_Text>();
    }

    public void StartGame()
    {
        gameState = GameState.Playing;
        SceneManager.LoadScene("Game");
    }

    public void GameOver()
    {
        gameState = GameState.GameOver;
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    void Update()
    {
        if (gameState == GameState.Playing)
        {
            if (gameSpeedRegulator < gameSpeedMax)
            {
                gameSpeedRegulator += speedRate * Time.deltaTime;
                itemSpawnerS.spawnInterval += 0.00002f;
                obstacleSpawnerS.spawnInterval -= 0.00007f;
                gameSpeed = gameSpeedRegulator;
            }
            scoreTimer -= Time.deltaTime;
            if (scoreTimer <= 0)
            {
                score += 1;
                scoreTimer = 1;
                scoreText.text = "Score: " + score.ToString();
            }
        }
        if (gameState == GameState.GameOver)
        {
            Debug.Log("GAME OVER UI ACTIVATED");
            gameOverUI.SetActive(true);
            Debug.Log(gameOverUI.activeInHierarchy);
        }
        
        if (Input.GetKeyDown(KeyCode.G))
        {
            gameOverUI.SetActive(!gameOverUI.activeSelf);
        }
    }
}
