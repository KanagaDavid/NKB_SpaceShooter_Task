using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 2f;
    public bool isPlayerBullet;
    private float timer;

    void OnEnable()
    {
        timer = 0f;
    }

    void Update()
    {
        if (isPlayerBullet)
            transform.Translate(Vector2.up * speed * Time.deltaTime);
        else
            transform.Translate(Vector2.down * speed * Time.deltaTime);

        timer += Time.deltaTime;

        if (timer >= lifetime)
            gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Asteroid") && isPlayerBullet)
        {
            collision.gameObject.SetActive(false);
            gameObject.SetActive(false);

            GameObject explosion = ObjectPool.Instance.SpawnFromPool("Explosion", transform.position, Quaternion.identity);

            AudioSource explosionAudio = explosion.GetComponent<AudioSource>();
            explosionAudio.Play();

            ParticleSystem ps = explosion.GetComponent<ParticleSystem>();
            ps.Play();

            ObjectPool.Instance.StartCoroutine(DisableAfterSeconds(explosion, ps.main.duration));
        }
        else if (collision.CompareTag("Enemy") && isPlayerBullet)
        {
            collision.gameObject.SetActive(false);
            gameObject.SetActive(false);
        }
        else if(collision.CompareTag("Player"))
        {
            Debug.Log("Hit player");
        }
    }

    private System.Collections.IEnumerator DisableAfterSeconds(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        obj.SetActive(false);
    }
}