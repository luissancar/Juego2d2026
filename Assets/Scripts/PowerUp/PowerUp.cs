using UnityEngine;

public class PowerUp2D : MonoBehaviour
{
    [Header("Efectos")]
    public AudioSource audioSource;   // Asignar o se crea en Start
    public float volumen = 1f;

    [Header("Animación")]
    public float velocidadRotacion = 50f; // para Z en 2D


    private void Start()
    {
        
        // Asegurar AudioSource
        if (audioSource == null) audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        // En 2D normalmente se usa sonido 2D (stereo). Deja 0. Si quieres 3D, súbelo.
        audioSource.spatialBlend = 0f; 

        // Recomendado para PowerUp 2D trigger:
        var rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
           
            rb.gravityScale = 0f;
        }
    }

    private void Update()
    {
        // En 2D rota en Z
        transform.Rotate(0f, 0f, velocidadRotacion * Time.deltaTime, Space.World);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"[PowerUp2D] Trigger con: {other.gameObject.name} | Tag: {other.tag}");

        if (other.CompareTag("Player"))
        {
            

            if (audioSource != null && audioSource.clip != null)
            {
                audioSource.volume = volumen;
                audioSource.Play();
                Destroy(gameObject, audioSource.clip.length);
            }
            else
            {
                Destroy(gameObject);
            }

            // Efecto del powerup aquí si quieres
            // var pc = other.GetComponent<PlayerController2D>();
            // if (pc != null) pc.AumentarVelocidad();
        }
    }
}
