using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PancakeSpawner : MonoBehaviour
{
    public GameObject[] pancakePrefabs; // There are some different pancake prefabs, so I used an array to hold them. You can assign these in the Unity Inspector.
    public float spawnInterval = 2f;
    public float minSpawnInterval = 0.5f;
    public float speedIncreaseRate = 0.05f;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private int score = 3;

    private float timer;

    void Start()
    {
        if (scoreText != null)
            scoreText.text = "Remains: " + score;
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            SpawnPancake();
            timer = 0f;
        }
        if (spawnInterval > minSpawnInterval)
        {
            spawnInterval -= speedIncreaseRate * Time.deltaTime;
        }
        // I used AI to generate the code above. The spawn interval decreases over time, making the game progressively harder as pancakes spawn more frequently. This adds a dynamic challenge for the player, keeping them engaged as they must react faster to catch the pancakes.
    }

    void SpawnPancake()
    {
        if (pancakePrefabs == null || pancakePrefabs.Length == 0) return;

        int randomIndex = Random.Range(0, pancakePrefabs.Length);
        Vector3 spawnPosition = new Vector3(Random.Range(-8f, 8f), 18f, Random.Range(-8f, 8f));
        Instantiate(pancakePrefabs[randomIndex], spawnPosition, pancakePrefabs[randomIndex].transform.rotation);
    }
    public void DecreaseScore()
    {
        score -= 1;
        if (scoreText != null)
            scoreText.text = "Remains: " + score;

        if (score <= 0) 
        {
            RestartGame();
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}