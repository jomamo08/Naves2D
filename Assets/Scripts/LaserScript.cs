using UnityEngine;

public class LaserScript : MonoBehaviour
{
    private Rigidbody2D rb;
    public float laserSpeed = 10.0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = Vector2.up * laserSpeed;
    }

    void Update()
    {
        if (transform.position.y > 10.0f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}