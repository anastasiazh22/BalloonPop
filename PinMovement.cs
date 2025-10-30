using UnityEngine;

public class PinMovement : MonoBehaviour
{
    public float speed = 10f;
    public bool movingRight = true;
    public AudioClip popSound;
    public AudioClip beeHitSound;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float moveDir = movingRight ? 1f : -1f;
        rb.linearVelocity = new Vector2(moveDir * speed, rb.linearVelocity.y);

        Vector2 pos = Camera.main.WorldToViewportPoint(transform.position);
        if (pos.x > 1.1f || pos.x < -0.1f)
            Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Balloon"))
        {
            float scale = other.transform.localScale.x;
            int points = Mathf.RoundToInt(10f * (50f / scale));
            GameManager.Instance.AddScore(points);

            if (popSound != null)
                AudioSource.PlayClipAtPoint(popSound, transform.position, 1f);

            LevelManager.EnsureExists();
            LevelManager.Instance.LoadNextLevelDelayed(0.2f);

            Destroy(other.gameObject);
            Destroy(gameObject);
        }
        
        else if (other.CompareTag("Bee"))
        {
            GameManager.Instance.AddScore(-5);

            if (beeHitSound != null)
                AudioSource.PlayClipAtPoint(beeHitSound, transform.position, 1f);

            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}