using UnityEngine;
using UnityEngine.SceneManagement;

public class scriptVara : MonoBehaviour
{
    public float speed = 3f;
    private bool facingRight = true;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }
    }

    void Update()
    {
        if (rb != null)
        {
            rb.MovePosition(rb.position + Vector2.right * speed * Time.deltaTime);
        }
        else
        {
            transform.Translate(Vector2.right * speed * Time.deltaTime);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider != null && collision.collider.GetComponentInParent<scriptWoody>() != null)
        {
            SceneManager.LoadScene("GameOver");
            return;
        }

        InverterDirecao();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other != null && other.GetComponentInParent<scriptWoody>() != null)
        {
            SceneManager.LoadScene("GameOver");
            return;
        }

        InverterDirecao();
    }

    void InverterDirecao()
    {
        speed *= -1f;
        facingRight = !facingRight;

        Vector3 scale = transform.localScale;
        scale.x *= -1f;
        transform.localScale = scale;
    }
}
