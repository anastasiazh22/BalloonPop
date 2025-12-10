using UnityEngine;

public class BeeMovement : MonoBehaviour
{
    public float speed = 2f;                
    private Vector2 direction;              
    private SpriteRenderer sr;
    private float changeDirectionTime = 2f; 
    private float timer = 0f;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        PickRandomDirection();
    }

    void Update()
    {
        float difficultyMultiplier = 1f;
        if (DifficultySettings.difficulty == 0) difficultyMultiplier = 0.75f; 
        if (DifficultySettings.difficulty == 1) difficultyMultiplier = 1f;    
        if (DifficultySettings.difficulty == 2) difficultyMultiplier = 1.5f;  

        transform.Translate(direction * speed * difficultyMultiplier * Time.deltaTime);

        timer += Time.deltaTime;
        if (timer >= changeDirectionTime)
        {
            PickRandomDirection();
            timer = 0f;
        }

        if (direction.x > 0 && !sr.flipX)
            sr.flipX = true;
        else if (direction.x < 0 && sr.flipX)
            sr.flipX = false;

        Vector2 pos = Camera.main.WorldToViewportPoint(transform.position);
        if (pos.x > 1 || pos.x < 0) direction.x *= -1;
        if (pos.y > 1 || pos.y < 0) direction.y *= -1;
    }

    void PickRandomDirection()
    {
        float dirX = Random.Range(-1f, 1f);
        float dirY = Random.Range(-0.5f, 0.5f);
        direction = new Vector2(dirX, dirY).normalized;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Pin"))
        {
            Destroy(other.gameObject);             
            Destroy(gameObject);                   
            GameManager.Instance.AddScore(-5);     
        }
    }
}