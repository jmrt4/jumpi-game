using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Flag : MonoBehaviour
{
    public TextMeshProUGUI fruitCountText;
    public string nextScene;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            int currentScore = int.TryParse(fruitCountText.text, out int score) ? score : 0;
            int currentMaxScore = PlayerPrefs.GetInt(SceneManager.GetActiveScene().name, 0);

            if (currentMaxScore < currentScore)
            {
                PlayerPrefs.SetInt(SceneManager.GetActiveScene().name, currentScore);
                PlayerPrefs.Save();
            }

            SceneManager.LoadScene(nextScene);
        }
    }
}
