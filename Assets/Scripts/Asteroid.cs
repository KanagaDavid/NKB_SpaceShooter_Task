using UnityEngine;

public class Asteroid : MonoBehaviour
{
    public float speed = 3f;
    private Vector2 direction;

    public void Initialize(Vector2 moveDir)
    {
        direction = moveDir;
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);

        if (Mathf.Abs(transform.position.x) > 12f || Mathf.Abs(transform.position.y) > 7f)
        {
            gameObject.SetActive(false);
            Debug.Log("Disabled because of outofbound");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            gameObject.SetActive(false);
        }
    }
}