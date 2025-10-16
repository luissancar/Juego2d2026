using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Disparo : MonoBehaviour
{
    [Header("Disparo")]
    [SerializeField] private GameObject prefabBala;
    [SerializeField] private Transform puntoDisparoDerecha; // desde dónde sale la bala
    [SerializeField] private Transform puntoDisparoIzquierda; // desde dónde sale la bala
    private Animations animations;
    private PlayerMove playerMove;

    private void Start()
    {
        animations= GetComponent<Animations>();
        playerMove = GetComponent<PlayerMove>();
    }

    public void OnAttack(InputValue valor) // Método llamado por Input System (Send Messages)
    {
        if (!valor.isPressed)
            return; // solo al presionar la tecla, no al soltar

        if (prefabBala == null || puntoDisparoDerecha == null || puntoDisparoIzquierda == null)
        {
            Debug.LogWarning("⚠️ No se ha asignado el prefab de bala o el punto de disparo.");
            return;
        }

     //   Exit Time:
       // Si “Has Exit Time” está activado, puedes ajustar en qué punto del clip actual debe saltar (por ejemplo, 0.9 = 90% del final).
        
        
        // Crear la bala en el punto de disparo
        animations.AnimacionDisparo();
        StartCoroutine("Disparar");
    }

    private IEnumerator Disparar()
    {
        
        yield return new WaitForSecondsRealtime(0.2f);
        if (playerMove.MirandoDerecha())
            Instantiate(prefabBala, puntoDisparoDerecha.position, puntoDisparoDerecha.rotation);
        else
        
            Instantiate(prefabBala, puntoDisparoIzquierda.position, puntoDisparoIzquierda.rotation);
    }
}
