using UnityEngine;
using System.Collections;

public class BalloonMovement : MonoBehaviour
{
    public float speed = 2f;
    private Vector2 direction;
    private SpriteRenderer sr;
    private Collider2D col;

    public float growthRate = 0.1f;
    public float growthInterval = 2f;
    public float maxSize = 3f;

    private bool isTriggered = false; 

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();

        float dirX = Random.value > 0.5f ? 1 : -1;
        float dirY = Random.value > 0.5f ? 1 : -1;
        direction = new Vector2(dirX, dirY);

        InvokeRepeating(nameof(GrowBalloon), growthInterval, growthInterval);
    }

    void Update()
    {
        if (isTriggered) return;

        transform.Translate(direction * speed * Time.deltaTime);

        Vector2 pos = Camera.main.WorldToViewportPoint(transform.position);
        
        if (pos.x > 1f) direction.x = -Mathf.Abs(direction.x);
        if (pos.x < 0f) direction.x = Mathf.Abs(direction.x);
        if (pos.y > 1f) direction.y = -Mathf.Abs(direction.y);
        if (pos.y < 0f) direction.y = Mathf.Abs(direction.y);

        
        if (pos.x > 1.1f || pos.x < -0.1f || pos.y > 1.1f || pos.y < -0.1f)
        {
            TriggerRestart("off-screen");
        }

        
        if (transform.localScale.x >= maxSize)
        {
            TriggerRestart("max-size");
        }
    }

    void GrowBalloon()
    {
        if (isTriggered) return;
        transform.localScale += new Vector3(growthRate, growthRate, 0f);
    }

    private void TriggerRestart(string reason)
    {
        if (isTriggered) return;
        isTriggered = true;

        Debug.Log($"Balloon triggered restart due to: {reason}");

        
        if (sr != null) sr.enabled = false;
        if (col != null) col.enabled = false;

        
        LevelManager.EnsureExists();
        LevelManager.Instance.RestartLevelDelayed(0.2f);

        
        Destroy(gameObject, 0.25f);
    }
}