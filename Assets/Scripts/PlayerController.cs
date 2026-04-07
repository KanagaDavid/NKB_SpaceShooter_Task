using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public Transform firePoint;
    public AudioSource bulletSound;

    private Vector2 screenBounds;
    private bool tripleShotActive = false;
    private float tripleShotDuration = 8f;
    private float tripleShotSpreadAngle = 15f; // angle difference for left & right bullets

    void Start()
    {
        Camera cam = Camera.main;
        Vector3 screenBottomLeft = cam.ScreenToWorldPoint(new Vector3(0, 0, cam.transform.position.z * -1));
        Vector3 screenTopRight = cam.ScreenToWorldPoint(new Vector3(Screen.width, Screen.height, cam.transform.position.z * -1));
        screenBounds = new Vector2(screenTopRight.x, screenTopRight.y);
    }

    void Update()
    {
        RotateTowardsMouse();
        MovePlayer();
        ClampPosition();
        HandleShooting();
    }

    void RotateTowardsMouse()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f;
        Vector3 direction = mousePos - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void MovePlayer()
    {
        float moveVertical = Input.GetAxis("Vertical");
        float moveHorizontal = Input.GetAxis("Horizontal");

        Vector3 moveDir = transform.up * moveVertical + transform.right * moveHorizontal;
        transform.position += moveDir * moveSpeed * Time.deltaTime;
    }

    void ClampPosition()
    {
        Vector3 pos = transform.position;

        pos.x = Mathf.Clamp(pos.x, -screenBounds.x + 0.5f, screenBounds.x - 0.5f);
        pos.y = Mathf.Clamp(pos.y, -screenBounds.y + 0.5f, screenBounds.y - 0.5f);

        transform.position = pos;
    }

    void HandleShooting()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            bulletSound.Play();

            if (tripleShotActive)
            {
                // Center bullet
                GameObject center = ObjectPool.Instance.SpawnFromPool("Bullet", firePoint.position, firePoint.rotation);
                Physics2D.IgnoreCollision(center.GetComponent<Collider2D>(), GetComponent<Collider2D>());

                // Left bullet
                Quaternion leftRot = Quaternion.Euler(0, 0, firePoint.rotation.eulerAngles.z + tripleShotSpreadAngle);
                GameObject left = ObjectPool.Instance.SpawnFromPool("Bullet", firePoint.position, leftRot);
                Physics2D.IgnoreCollision(left.GetComponent<Collider2D>(), GetComponent<Collider2D>());

                // Right bullet
                Quaternion rightRot = Quaternion.Euler(0, 0, firePoint.rotation.eulerAngles.z - tripleShotSpreadAngle);
                GameObject right = ObjectPool.Instance.SpawnFromPool("Bullet", firePoint.position, rightRot);
                Physics2D.IgnoreCollision(right.GetComponent<Collider2D>(), GetComponent<Collider2D>());
            }
            else
            {
                // Normal single bullet
                GameObject bullet = ObjectPool.Instance.SpawnFromPool("Bullet", firePoint.position, firePoint.rotation);
                Physics2D.IgnoreCollision(bullet.GetComponent<Collider2D>(), GetComponent<Collider2D>());
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Asteroid") || collision.CompareTag("Enemy") || collision.CompareTag("EnemyBullet"))
        {
            Destroy(gameObject);
            //SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            GameManager.instance.GameOver();
        }
        else if (collision.CompareTag("PowerUp"))
        {
            collision.gameObject.SetActive(false);
            StartCoroutine(ActivateTripleShot());
        }
    }

    IEnumerator ActivateTripleShot()
    {
        tripleShotActive = true;
        yield return new WaitForSeconds(tripleShotDuration);
        tripleShotActive = false;
    }
}