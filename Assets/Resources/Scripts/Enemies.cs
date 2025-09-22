using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum Movement
{
    NONE,
    HORIZONTAL,
    RANDOM,
    FOLLOW
}

public class Enemies : MonoBehaviour
{
    public Movement movementEnemy = Movement.NONE;
    public Transform player;
    public AudioClip deadPlayerSound;
    public AudioClip deadEnemySound;
    public float speedMovement = 1f;
    public float maxLimit = 1f;
    public float minLimit = -1f;

    private AudioSource audioSource;
    private float direction = 1;
    private Vector3 initialPosition;
    private Vector3 endPosition;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            Destroy(collision.gameObject);
            audioSource.PlayOneShot(deadPlayerSound);
            GoogleGamesAchievement.instance.UnlockAchievement("CgkIob-eyvMOEAIQBA");
            resetLevel();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            Destroy(gameObject);
            audioSource.PlayOneShot(deadEnemySound);
            GoogleGamesAchievement.instance.UnlockAchievement("CgkIob-eyvMOEAIQAw");

            GameObject playerBody = GameObject.FindGameObjectWithTag("Player");
            Player playerScript = playerBody.GetComponent<Player>();

            playerScript.buttonJump();
        }
    }

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        initialPosition = transform.position;
        calculatePosition();
    }

    void Update()
    {
        switch (movementEnemy)
        {
            case Movement.HORIZONTAL: horizontalMovement(); break;
            case Movement.RANDOM: randomMovement(); break;
            case Movement.FOLLOW: followMovement(); break;
            case Movement.NONE: break;
        }
    }

    private void horizontalMovement()
    {
        transform.Translate(Vector3.right * speedMovement * direction * Time.deltaTime);

        if (transform.position.x >= initialPosition.x + maxLimit)
        {
            direction = -1;
            transform.localScale = new Vector3(1, 1, 1);
        }
        else if (transform.position.x <= initialPosition.x - minLimit)
        {
            direction = 1;
            transform.localScale = new Vector3(-1, 1, 1);
        }
    }

    private void randomMovement()
    {
        transform.position = Vector3.MoveTowards(transform.position, endPosition, speedMovement * Time.deltaTime);

        if (Vector3.Distance(transform.position, endPosition) < 0.1f)
        {
            calculatePosition();
        }
    }

    private void calculatePosition()
    {
        float x = Random.Range(-maxLimit, maxLimit);
        float y = Random.Range(-maxLimit, maxLimit);
        endPosition = initialPosition + new Vector3(x, y, transform.position.z);
    }

    private void followMovement()
    {
        Vector3 direction = (player.position - transform.position).normalized;
        transform.position += direction * speedMovement * Time.deltaTime;

        if (player.position.x > transform.position.x)
        {
            transform.localScale = new Vector3(-1, 1, 1);
        }
        else
        {
            transform.localScale = new Vector3(1, 1, 1);
        }
    }

    private void resetLevel()
    {
        StartCoroutine(ResetAfterSound());
    }

    private IEnumerator ResetAfterSound()
    {
        yield return new WaitForSeconds(deadPlayerSound.length * 2);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
