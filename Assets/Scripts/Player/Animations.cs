using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Animations : MonoBehaviour
{
   
    [Header("Componentes")]
    [SerializeField] private Animator animator; 
    [SerializeField] private Rigidbody2D rb; // si usas 2D
    // [SerializeField] private CharacterController controller; // si usas 3D

    private Vector2 moveInput;
    private PlayerMove playerMove;


    private void Awake()
    {
        playerMove = GetComponent<PlayerMove>();
    }

    // Input horizontal
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();

        // Parámetro "x" para correr izquierda/derecha
        animator.SetFloat("x", moveInput.x);

        
    }


    public void OnJump(InputValue value)
    {
        if (!value.isPressed)
            return; // solo al presionar
        if (!playerMove.EnSuelo())
            return;   
        animator.ResetTrigger("jump"); // por si acaso
        animator.SetTrigger("jump");
        
       
    }
    
    
    
    public void AnimacionDisparo()
    {
        
        animator.ResetTrigger("Disparo"); // por si acaso
        animator.SetTrigger("Disparo");
        
       
    }

    private void Update()
    {
        // Actualizar "y" con la velocidad vertical del rigidbody
        if (rb != null)
            animator.SetFloat("y", rb.linearVelocity.y);
        animator.SetBool("enSuelo", playerMove.EnSuelo());

        // Si usas CharacterController en 3D sería:
        // animator.SetFloat("y", controller.velocity.y);
    }
}
