using UnityEngine;

public class BalloonMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float speed = 2f;
    private Vector2 direction;

    private SpriteRenderer sr;
    private Collider2D col;
    private Animator anim;

    [Header("Growth Settings")]
    public Vector3 initialScale = new Vector3(31.913f, 29.567f, 1f);
    public Vector3 maxScale = new Vector3(50f, 50f, 1f);              
    public float growthDuration = 8f;                                 

    [Header("Scoring Settings")]
    public int basePoints = 100; 

    private bool isTriggered = false;
    private float growthTimer = 0f;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        anim = GetComponent<Animator>();

        float dirX = Random.value > 0.5f ? 1 : -1;
        float dirY = Random.value > 0.5f ? 1 : -1;
        direction = new Vector2(dirX, dirY);

        transform.localScale = initialScale;

        if (anim != null)
            anim.enabled = false;
    }

    void Update()
    {
        if (isTriggered) return;

        float difficultyMultiplier = 1f;
        if (DifficultySettings.difficulty == 0) difficultyMultiplier = 0.75f;
        if (DifficultySettings.difficulty == 1) difficultyMultiplier = 1f;
        if (DifficultySettings.difficulty == 2) difficultyMultiplier = 1.5f;

        transform.Translate(direction * speed * difficultyMultiplier * Time.deltaTime);

        Vector2 pos = Camera.main.WorldToViewportPoint(transform.position);

        if (pos.x > 1f) direction.x = -Mathf.Abs(direction.x);
        if (pos.x < 0f) direction.x = Mathf.Abs(direction.x);
        if (pos.y > 1f) direction.y = -Mathf.Abs(direction.y);
        if (pos.y < 0f) direction.y = Mathf.Abs(direction.y);

        if (pos.x > 1.1f || pos.x < -0.1f || pos.y > 1.1f || pos.y < -0.1f)
            TriggerRestart("off-screen");

        if (growthTimer < growthDuration)
        {
            growthTimer += Time.deltaTime;
            float t = growthTimer / growthDuration;
            transform.localScale = Vector3.Lerp(initialScale, maxScale, t);
        }
        else
        {
            TriggerRestart("max-size");
        }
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

    public void PopByPin()
    {
        if (isTriggered) return;
        isTriggered = true;

        float sizeRatio = 1f - ((transform.localScale.x - initialScale.x) / (maxScale.x - initialScale.x));
        int points = Mathf.RoundToInt(basePoints * sizeRatio);

        if (GameManager.Instance != null)
            GameManager.Instance.AddScore(points);

        if (anim != null)
        {
            anim.enabled = true;
            anim.SetTrigger("Pop");
        }

        if (col != null) col.enabled = false;

        if (LevelManager.Instance != null && LevelManager.Instance.bird != null)
            LevelManager.Instance.bird.Celebrate();

        LevelManager.EnsureExists();
        LevelManager.Instance.LoadNextLevelDelayed(0.7f);

        Destroy(gameObject, 0.7f);
    }
}