using UnityEngine;

public class PowerUp : MonoBehaviour
{
    float speed = 2f;
    private Vector2 direction;
    private float lifetime = 3f; // lifespan in seconds
    private float timer;

    public void Initialize(Vector2 moveDir)
    {
        //direction = moveDir;
    }

    void OnEnable()
    {
        timer = 0f;
    }

    void Update()
    {
        //transform.Translate(direction * speed * Time.deltaTime);

        timer += Time.deltaTime;
        if (timer >= lifetime)
        {
            gameObject.SetActive(false);
            return;
        }

        if (Mathf.Abs(transform.position.x) > 12f || Mathf.Abs(transform.position.y) > 7f)
        {
            gameObject.SetActive(false);
            Debug.Log("Disabled because of outofbound");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            gameObject.SetActive(false);
        }
    }
}
