using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    private Rigidbody2D rb;
    public float movementSpeed = 1.0f;
    public GameManagerScript gameManager;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        transform.position = new Vector2(Random.Range(-8.0f, 8.0f), 6.5f);
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = Vector2.down * movementSpeed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (gameManager != null)
            {
                gameManager.SetGameOver();
            }
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if (transform.position.y < -5.5f)
        {
            if (gameManager != null)
            {
                gameManager.SetGameOver();
            }
            Destroy(gameObject);
        }
    }
}