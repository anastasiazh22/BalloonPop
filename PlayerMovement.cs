using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;        
    private Rigidbody2D rb;         
    private SpriteRenderer sr;      
    private Animator anim;          

    [Header("Shooting Settings")]
    public GameObject pinPrefab;     
    public Transform shootPoint;   

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>(); 
    }

    private void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        rb.linearVelocity = new Vector2(moveX * speed, moveY * speed);

        if (moveX > 0)
            sr.flipX = false;
        else if (moveX < 0)
            sr.flipX = true;

        if (Input.GetButtonDown("Fire1"))
        {
            ShootPin();
        }

        Vector3 pos = Camera.main.WorldToViewportPoint(transform.position);
        pos.x = Mathf.Clamp(pos.x, 0.05f, 0.95f);
        pos.y = Mathf.Clamp(pos.y, 0.05f, 0.95f);
        transform.position = Camera.main.ViewportToWorldPoint(pos);
    }

    private void ShootPin()
    {
        if (pinPrefab == null || shootPoint == null)
        {
            Debug.LogWarning("Pin prefab or shoot point not assigned in Inspector!");
            return;
        }

        GameObject newPin = Instantiate(pinPrefab, shootPoint.position, Quaternion.identity);

        PinMovement pinScript = newPin.GetComponent<PinMovement>();
        if (pinScript != null)
        {
            pinScript.movingRight = !sr.flipX; 
        }
    }

    public void Celebrate()
    {
        if (anim != null)
        {
            anim.SetTrigger("Cheer"); 
        }
    }
}