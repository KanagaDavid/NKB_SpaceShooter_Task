using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed = 2f;
    public Transform firePoint;
    public AudioSource enemySound;

    float fireRate = 1f; // time between shots
    private float fireTimer;
    private Vector2 direction;

    public void Initialize(Vector2 moveDir)
    {
        direction = moveDir;
    }

    void OnEnable()
    {
        fireTimer = fireRate; // reset when enabled
        enemySound.Play();
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);

        if (Mathf.Abs(transform.position.x) > 12f || Mathf.Abs(transform.position.y) > 7f)
        {
            gameObject.SetActive(false);
            Debug.Log("Disabled because of outofbound");
            return;
        }

        fireTimer -= Time.deltaTime;
        if (fireTimer <= 0f)
        {
            Fire();
            fireTimer = fireRate;
        }
    }

    void Fire()
    {
        GameObject bullet = ObjectPool.Instance.SpawnFromPool("EnemyBullet", transform.position, Quaternion.Euler(0, 0, 180f));
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bullet"))
        {
            gameObject.SetActive(false);
        }
    }
}
