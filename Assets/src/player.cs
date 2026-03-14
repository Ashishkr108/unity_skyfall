using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public float moveSpeed = 5f;
    public GameObject enemyPrefab;
    public float spawnInterval = 2f;
    public float enemyFallSpeed = 2f;

    public GameObject gameOverText;

    bool gameOver = false;

    void Start()
    {
        InvokeRepeating(nameof(SpawnEnemy), 1f, spawnInterval);

        if (gameOverText != null)
            gameOverText.SetActive(false);
    }

    void Update()
    {
        if (!gameOver)
        {
            MovePlayer();
        }

        if (gameOver)
        {
            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }

    void MovePlayer()
    {
        float move = 0f;

        var keyboard = Keyboard.current;

        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            move -= 1f;

        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            move += 1f;

        transform.Translate(Vector2.right * move * moveSpeed * Time.deltaTime);
    }

    void SpawnEnemy()
    {
        if (gameOver) return;

        float screenWidth = Camera.main.orthographicSize * Camera.main.aspect;

        float randomX = Random.Range(-screenWidth, screenWidth);

        Vector3 spawnPos = new Vector3(randomX, Camera.main.orthographicSize + 1f, 0f);

        GameObject enemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

        EnemyMover mover = enemy.AddComponent<EnemyMover>();
        mover.speed = enemyFallSpeed;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            GameOver();
        }
    }

    void GameOver()
    {
        gameOver = true;

        CancelInvoke(nameof(SpawnEnemy));

        if (gameOverText != null)
            gameOverText.SetActive(true);
    }
}
