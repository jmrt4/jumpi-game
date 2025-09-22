using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum Orientation
{
    NONE,
    HORIZONTAL,
    VERTICAL
}

public class Traps : MonoBehaviour
{
    public Orientation orientationTrap = Orientation.NONE;
    public AudioClip deadSound;
    public float speedMovement = 1f;
    public float maxLimit = 1f;
    public float minLimit = -1f;

    private AudioSource audioSource;
    private float direction = 1;
    private Vector3 initPosition;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.CompareTag("Player"))
        {
            Destroy(collision.gameObject);
            audioSource.PlayOneShot(deadSound);
            resetLevel();
        }
    }

    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        initPosition = transform.position;
    }

    void Update()
    {
        if (orientationTrap == Orientation.HORIZONTAL)
        {
            transform.Translate(Vector3.right * speedMovement * direction * Time.deltaTime);

            if (transform.position.x >= initPosition.x + maxLimit)
            {
                direction = -1;
            }
            else if (transform.position.x <= initPosition.x - minLimit)
            {
                direction = 1;
            }
        } else if(orientationTrap == Orientation.VERTICAL)
        {
            transform.Translate(Vector3.up * speedMovement * direction * Time.deltaTime);

            if (transform.position.y >= initPosition.y + maxLimit)
            {
                direction = -1;
            } else if (transform.position.y <= initPosition.y - minLimit)
            {
                direction = 1;
            }
        }
    }

    private void resetLevel()
    {
        StartCoroutine(ResetAfterSound());
    }

    private IEnumerator ResetAfterSound()
    {
        yield return new WaitForSeconds(deadSound.length * 2);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
