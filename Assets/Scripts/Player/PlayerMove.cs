using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.U2D;

public class PlayerMove : MonoBehaviour
{
    [Header("Movimiento")] [SerializeField]
    private float velocidadMovimiento = 6f;
    private Vector2 entradaMovimiento;
    
    private Rigidbody2D rb;

    private bool mirandoDerecha = true;

    [Header("Salto")] [SerializeField] private float fuerzaSalto = 7f;

    [SerializeField] private bool enSuelo = true;


    [Header("Refs")]
    [SerializeField] private SpriteRenderer sprite; // Asigna el SpriteRenderer del hijo "Visual"
    
    
    [HeaderAttribute("Sonidos")] [SerializeField] private AudioSource sonidoSalto;
    [SerializeField] private AudioSource sonidoAndar;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (!sprite) sprite = GetComponentInChildren<SpriteRenderer>();
    }


    private void Update()
    {
        // Cambiar orientaci�n
        if (entradaMovimiento.x > 0 && !mirandoDerecha)
            Girar(false);
        else if (entradaMovimiento.x < 0 && mirandoDerecha)
            Girar(true);
        
        // 🔊 Controlar el sonido de andar
        bool estaAndando = Mathf.Abs(entradaMovimiento.x) > 0.1f && enSuelo;

        if (estaAndando)
        {
            if (!sonidoAndar.isPlaying)
                sonidoAndar.Play();
        }
        else
        {
            if (sonidoAndar.isPlaying)
                sonidoAndar.Stop();
        }
        
        
    }
    

    public void OnMove(InputValue valor) // Input System (Send Messages)
    {
        entradaMovimiento = valor.Get<Vector2>();
    }


    public bool EnSuelo()
    {
        return enSuelo;
    }

    void FixedUpdate()
    {
        // Solo controlamos X; respetamos la Y (gravedad/salto)
        var v = rb.linearVelocity;
        v.x = entradaMovimiento.x * velocidadMovimiento;
        rb.linearVelocity = v;
    }

    public void OnJump(InputValue valor) // Input System (Send Messages)
    {
        if (!valor.isPressed)
            return; // solo al presionar
        if (!enSuelo)
            return;

        sonidoSalto.Play();
        Debug.Log("Salto");
        // Salto consistente: poner Y a 0 antes del impulso
        var v = rb.linearVelocity;
        v.y = 0f;
        rb.linearVelocity = v;

        rb.AddForce(Vector2.up * fuerzaSalto, ForceMode2D.Impulse);
    }


    private void OnCollisionEnter2D(Collision2D other)
    {

        if (other.gameObject.CompareTag("suelo"))
            enSuelo = true;
    }


    private void OnCollisionExit2D(Collision2D other)
    {
        
        if (other.gameObject.CompareTag("suelo"))
            enSuelo = false;
    }


    private void Girar(bool aIzquierda)
    {
        mirandoDerecha = !mirandoDerecha;
        if (sprite) sprite.flipX = aIzquierda; // solo voltea el gráfico
    }

    public bool MirandoDerecha()
    {
        return mirandoDerecha;
    }
}