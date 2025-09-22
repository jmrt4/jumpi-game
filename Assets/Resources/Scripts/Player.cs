using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public float movementSpeed = 1.5f;
    public float jumpSpeed = 3f;
    public Joystick joystick;
    public AudioClip jumpSound;
    public AudioClip deadSound;

    private Rigidbody2D rigidbody2D;
    private Animator animator;
    private float movementInput;
    private bool grounded;
    private float raycastBody = 0.2f;
    private bool flagDoubleJump = false;
    private AudioSource audioSource;
    private const float ENDLEVEL = -1.5f;
    private bool flagDead = false;

    void Start()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        joystick = FindObjectOfType<Joystick>();

        loadAnimationController();

        GameObject gameObject = new GameObject("playerSoundSource");
        audioSource = gameObject.AddComponent<AudioSource>();
    }

    void Update()
    {
        if (isMobile())
        {
            movementInput = joystick.Horizontal;
            
        } else
        {
            movementInput = Input.GetAxis("Horizontal");
        }
       
        changeDirection();
        animator.SetBool("running", movementInput != 0.0f);
        grounded = isGrounded();

        if (transform.position.y < ENDLEVEL && !flagDead)
        {
            flagDead = true;
            resetLevel();
        }

        if (!isMobile())
        {
            if (Input.GetKeyDown(KeyCode.Space) && grounded)
            {
                jump();
            } else if (Input.GetKeyDown(KeyCode.Space) && !grounded && !flagDoubleJump)
            {
                doubleJump();
            }
        }
    }

    private void FixedUpdate()
    {
        rigidbody2D.velocity = new Vector2(movementInput * movementSpeed, rigidbody2D.velocity.y);
    }

    private bool isFalling()
    {
        return rigidbody2D.velocity.y < 0;
    }

    private bool isJumping()
    {
        return rigidbody2D.velocity.y > 0;
    }

    private bool isGrounded()
    {
        if (Physics2D.Raycast(transform.position, Vector3.down, raycastBody))
        {
            animator.SetBool("jumping", false);
            animator.SetBool("falling", false);
            animator.SetBool("doubleJump", false);
            flagDoubleJump = false;
            return true;
        }

        if (isJumping())
        {
            animator.SetBool("jumping", true);
            animator.SetBool("falling", false);
        }
        else if (isFalling())
        {
            animator.SetBool("falling", true);
            animator.SetBool("jumping", false);
        }

        return false;
    }

    private void jump()
    {
        //rigidbody2D.AddForce(Vector2.up * jumpSpeed, ForceMode2D.Impulse);
        rigidbody2D.velocity = new Vector2(rigidbody2D.velocity.x, jumpSpeed);
        GoogleGamesAchievement.instance.UnlockAchievement("CgkIob-eyvMOEAIQAg");
    }

    private void doubleJump()
    {
        jump();
        flagDoubleJump = true;
        animator.SetBool("doubleJump", true);
    }

    public void endDoubleJump()
    {
        animator.SetBool("doubleJump", false);
    }

    private void changeDirection()
    {
        if (movementInput < 0.0f) transform.localScale = new Vector3(-1.0f, 1.0f, 1.0f);
        else if (movementInput > 0.0f) transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);
    }

    public void buttonJump()
    {
        if (grounded)
        {
            jump();
            audioSource.volume = PlayerPrefs.GetFloat("SoundVolume", 1f);
            audioSource.PlayOneShot(jumpSound);
        }
        else if (!grounded && !flagDoubleJump)
        {
            doubleJump();
            audioSource.volume = PlayerPrefs.GetFloat("SoundVolume", 1f);
            audioSource.PlayOneShot(jumpSound);
        }
    }

    private void resetLevel()
    {
        StartCoroutine(ResetAfterSound());
    }

    private IEnumerator ResetAfterSound()
    {
        audioSource.PlayOneShot(deadSound);
        yield return new WaitForSeconds(deadSound.length);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void loadAnimationController()
    {
        string controllerName = PlayerPrefs.GetString("PlayerSkin", "VirtualGuy_0");
        RuntimeAnimatorController controller = Resources.Load<RuntimeAnimatorController>("Animations/Player/" + controllerName);

        if (controller != null)
        {
            animator.runtimeAnimatorController = controller;
        }
    }

    private bool isMobile()
    {
        return Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer;
    }
}
