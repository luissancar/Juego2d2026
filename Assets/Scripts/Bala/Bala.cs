using UnityEngine;

public class Bala : MonoBehaviour
{
    [Header("Ajustes de movimiento")]
    [SerializeField] private float velocidad = 10f;

    [Header("Ajustes de vida")]
    [SerializeField] private float tiempoVida = 3f;

    [Header("Efectos visuales")]
    [SerializeField] private GameObject efectoImpacto; // Prefab de explosión o chispa

    [Header("Sonidos")]
    [SerializeField] private AudioSource sonidoDisparo;   // sonido al salir
    [SerializeField] private AudioSource sonidoExplosion; // sonido al impactar

    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = transform.right * velocidad;

        // 🔫 Reproducir el sonido de disparo
        if (sonidoDisparo != null)
            sonidoDisparo.Play();

        // 🕒 Destruir la bala si no impacta
        Destroy(gameObject, tiempoVida);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            // 💥 Instanciar el efecto visual de impacto
            if (efectoImpacto != null)
                Instantiate(efectoImpacto, transform.position, Quaternion.identity);

            // 💣 Reproducir el sonido de explosión
            if (sonidoExplosion != null)
                AudioSource.PlayClipAtPoint(sonidoExplosion.clip, transform.position);

            // 🧨 Destruir al enemigo y la bala
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}
