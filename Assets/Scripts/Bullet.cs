using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float lifetime = 2f;
    private float timer;

    void OnEnable()
    {
        timer = 0f;
    }

    void Update()
    {
        transform.Translate(Vector2.up * speed * Time.deltaTime);
        timer += Time.deltaTime;

        if (timer >= lifetime)
            gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Asteroid"))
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
    }

    private System.Collections.IEnumerator DisableAfterSeconds(GameObject obj, float delay)
    {
        yield return new WaitForSeconds(delay);
        obj.SetActive(false);
    }
}