using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    [SerializeField] private float moveSpeed = 5f;
    
    [Header("Ses Ayarları")]
    [SerializeField] private AudioSource footstepAudio;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Animator animator;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = moveInput * moveSpeed;

        // Yürüme Sesi Kontrolü
        if (moveInput.magnitude > 0) // Eğer bir hareket girdisi varsa (oyuncu tuşa basıyorsa)
        {
            if (!footstepAudio.isPlaying) // Ses zaten çalmıyorsa başlat
            {
                footstepAudio.Play();
            }
        }
        else // Eğer hareket girdisi yoksa (oyuncu duruyorsa)
        {
            footstepAudio.Stop(); // Sesi durdur
        }
    }

    public void Move(InputAction.CallbackContext context)
    {
        animator.SetBool("isWalking", true);

        if (context.canceled)
        {
            animator.SetBool("isWalking", false);
            animator.SetFloat("LastInputX", moveInput.x);
            animator.SetFloat("LastInputY", moveInput.y);
        }

        moveInput = context.ReadValue<Vector2>();
        animator.SetFloat("InputX", moveInput.x);
        animator.SetFloat("InputY", moveInput.y);
    }
}