using UnityEngine;

public class DetectarZona : MonoBehaviour
{
    public TransicionSalonYTren controlador;
    [Tooltip("Escribe exactamente: Salon  o  Tren")]
    public string tipoZona;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            controlador.ActivarZona(tipoZona, other.gameObject);
        }
    }
}