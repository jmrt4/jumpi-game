using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class Level : MonoBehaviour
{
    public TextMeshProUGUI fruitCountText;
    public TextMeshProUGUI chronometerText;
    public float timeRemaining = 5f;
    public AudioClip failLevelSound;
    public AudioClip endLevelSound;

    private int fruitCollected = 0;
    private AudioSource audioSource;
    private bool flagReloadLevel = false;

    void Start()
    {
        GameObject gameObject = new GameObject("levelSoundSource");
        audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            chronometerText.text = Mathf.FloorToInt(timeRemaining).ToString();
        } else
        {
            chronometerText.text = "0";
            if (!flagReloadLevel)
            {
                resetLevel();
            }
        }
    }

    private void resetLevel()
    {
        flagReloadLevel = true;
        StartCoroutine(ResetAfterSound());
    }

    private IEnumerator ResetAfterSound()
    {
        Time.timeScale = 0f;
        audioSource.PlayOneShot(failLevelSound);
        yield return new WaitForSecondsRealtime(failLevelSound.length);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void addFruit()
    {
        fruitCollected++;
        fruitCountText.text = fruitCollected.ToString(); 
    }
}
