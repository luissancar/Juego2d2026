using UnityEngine;

// Este script debe colocarse en la PLATAFORMA MÓVIL.
// Su función es hacer que el jugador (Player) se mueva junto con la plataforma
// cuando está encima, pero sin pegarse si solo la toca desde un lado.

public class PlatafromaMovil : MonoBehaviour
{
    // Velocidad vertical máxima que se permite al jugador para acoplarse.
    // Si el jugador se mueve hacia arriba (saltando, por ejemplo) más rápido que este valor,
    // no se acoplará a la plataforma (evita que se "pegue" al saltar).
    [SerializeField] float maxAttachUpwardSpeed = 0.05f;

    // Guardamos una referencia al jugador que está actualmente acoplado a la plataforma.
    Transform currentPassenger;

    // Este método se ejecuta automáticamente cuando otro Collider2D
    // entra en contacto físico con el Collider2D de esta plataforma.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Solo actuamos si el objeto que colisiona tiene la etiqueta "Player".
        if (!collision.gameObject.CompareTag("Player")) return;

        // Obtenemos el componente Rigidbody2D del objeto que colisiona (el jugador).
        var rb = collision.rigidbody;
        if (rb == null) return; // Si no tiene Rigidbody2D, salimos.

        // Si el jugador todavía se mueve hacia arriba (por ejemplo, saltando),
        // no lo acoplamos a la plataforma.
        // ⚠️ OJO: debe usarse rb.velocity.y (no linearVelocity).
        if (rb.linearVelocity.y > maxAttachUpwardSpeed) return;

        // Comprobamos si el jugador está realmente sobre la plataforma,
        // usando las normales del contacto (dirección del impacto).
        if (!LandedOnTop_FromPlatform(collision)) return;

        // Si todo es correcto, hacemos que el jugador sea hijo de la plataforma.
        // Así, se moverá con ella automáticamente.
        collision.transform.SetParent(transform);

        // Guardamos una referencia al jugador actual.
        currentPassenger = collision.transform;
    }

    // Este método se ejecuta mientras el jugador sigue colisionando con la plataforma.
    private void OnCollisionStay2D(Collision2D collision)
    {
        // Si no hay jugador acoplado, salimos.
        if (currentPassenger == null) return;

        // Si el objeto no es el jugador, salimos.
        if (!collision.gameObject.CompareTag("Player")) return;

        // Si el contacto ya no es "desde arriba" (por ejemplo, el jugador
        // se desliza por el borde o toca de lado), lo soltamos.
        if (!LandedOnTop_FromPlatform(collision))
            Detach();
    }

    // Este método se ejecuta cuando el jugador deja de colisionar con la plataforma.
    private void OnCollisionExit2D(Collision2D collision)
    {
        // Si el jugador que sale es el que estaba acoplado, lo soltamos.
        if (currentPassenger != null && collision.transform == currentPassenger)
            Detach();
    }

    // Método auxiliar para "soltar" al jugador (quitarle el padre).
    void Detach()
    {
        if (currentPassenger != null)
        {
            // Solo quitamos el parent si todavía somos su padre (seguridad extra).
            if (currentPassenger.parent == transform)
                currentPassenger.SetParent(null);

            // Limpiamos la referencia.
            currentPassenger = null;
        }
    }

    // Comprueba si el contacto viene "desde arriba del jugador".
    // IMPORTANTE: este script está en la PLATAFORMA, no en el PLAYER.
    // En los callbacks de la plataforma, las normales apuntan HACIA EL JUGADOR.
    // Por tanto, un contacto desde arriba del jugador tendrá una normal con y < -0.5.
    bool LandedOnTop_FromPlatform(Collision2D col)
    {
        // Recorremos todos los puntos de contacto de la colisión.
        for (int i = 0; i < col.contactCount; i++)
        {
            var n = col.GetContact(i).normal;

            // Si la normal apunta claramente hacia abajo,
            // significa que el jugador está SOBRE la plataforma.
            if (n.y < -0.5f) return true;
        }

        // Si no encontramos ninguna normal hacia abajo, no está encima.
        return false;
    }
}
