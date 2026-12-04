using UnityEngine;
using UnityEngine.UI;

public class MikuHealthUI : MonoBehaviour
{
    [Header("Corazones de Miku")]
    [SerializeField] private Image[] corazones;

    [Header("Sprites")]
    [SerializeField] private Sprite corazonLleno;
    [SerializeField] private Sprite corazonVacio;

    public void ActualizarCorazones(
        float vidaActual, float vidaMaxima)
    {
        if (corazones == null ||
            corazones.Length == 0 ||
            vidaMaxima <= 0)
        {
            return;
        }

        float porcentajeVida = Mathf.Clamp01(
            vidaActual / vidaMaxima
        );

        int corazonesActivos = Mathf.CeilToInt(
            porcentajeVida * corazones.Length
        );

        for (int i = 0; i < corazones.Length; i++)
        {
            if (corazones[i] != null)
            {
                corazones[i].sprite =
                    i < corazonesActivos
                    ? corazonLleno
                    : corazonVacio;
            }
        }
    }
}