using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
     [Header("Posiciones")]
       [SerializeField] private Transform puntoA;
       [SerializeField] private Transform puntoB;

       [Header("Velocidad")]
       [SerializeField] private float velocidad = 2f;

       private bool yendoHaciaB = true;

       void Update()
       {
           // t oscila entre 0 y 1 repetidamente
        //   float t = Mathf.PingPong(Time.time * velocidad, 1f);
         //  transform.position = Vector2.Lerp(puntoA.position, puntoB.position, t);

         // Posición actual del objeto
         Vector2 actual = transform.position;

         // Destino según la dirección
         Vector2 destino = yendoHaciaB ? (Vector2)puntoB.position : (Vector2)puntoA.position;

         // Mover un poco hacia el destino
         transform.position = Vector2.MoveTowards(actual, destino, velocidad * Time.deltaTime);

         // ¿Ya llegamos al destino?
         if ((Vector2)transform.position == destino)
         {
             // Cambiamos la dirección
             yendoHaciaB = !yendoHaciaB;
         }
       }
}
