using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class EnemyCollision : MonoBehaviour
{
    [SerializeField] private string tagEnemigo = "Enemy";
    [SerializeField] private float tiempoEspera = 2f;



    private PlayerMove playerMove;   // referencia al script de movimiento


    public Animator animator;

    void Start()
    {
        playerMove = GetComponent<PlayerMove>();
        animator = GetComponent<Animator>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag(tagEnemigo))
        {
            // Parar el enemigo al colisionar
            EnemyMovement enemyMove = collision.collider.GetComponent<EnemyMovement>();
            if (enemyMove != null)
            {
                enemyMove.enabled = false;
            }
            StartCoroutine(PararYReiniciar());
        }
    }

    private IEnumerator PararYReiniciar()
    {
        // Pausar el juego
      //  Time.timeScale = 0f;
        animator.SetTrigger("Hurt");
        // Desactivar movimiento del player
        if (playerMove != null)
            playerMove.enabled = false;
        // Esperar "tiempoEspera" segundos en tiempo real (ignora timeScale)
        yield return new WaitForSecondsRealtime(tiempoEspera);

        // Restaurar el tiempo
        Time.timeScale = 1f;

        // Reiniciar la escena actual
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
