using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fruits : MonoBehaviour
{
    private Animator animator;
    private AudioSource audioSource;
    private Level levelScript;

    void Start()
    {
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        levelScript = Camera.main.GetComponent<Level>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            animator.SetBool("collected", true);
            audioSource.volume = PlayerPrefs.GetFloat("SoundVolume", 1f);
            audioSource.Play();

            GoogleGamesAchievement.instance.UnlockAchievement("CgkIob-eyvMOEAIQAA");
            levelScript.addFruit();
        }
    }

    public void DestroyFruits()
    {
        Destroy(gameObject);
    }
}
