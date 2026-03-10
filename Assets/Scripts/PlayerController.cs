using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    public float movementSpeed = 5.0f;
    public GameObject LaserPrefab;
    public float fireRate = 0.5f;
    private float nextFireTime = 0.0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    
    void Update()
    {
        if (Input.GetButton("Fire1") && Time.time > nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            Instantiate(LaserPrefab, transform.position, Quaternion.identity);
        }
    }

    private void FixedUpdate()
    {
        float movement = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(movement * movementSpeed, 0);

        float clampedX = Mathf.Clamp(rb.position.x, -8f, 8f);
        rb.position = new Vector2(clampedX, rb.position.y);
    }
}