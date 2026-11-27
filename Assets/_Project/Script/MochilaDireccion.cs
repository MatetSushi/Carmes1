using UnityEngine;

public class MochilaDireccion : MonoBehaviour
{
    private SpriteRenderer spriteMochila;
    private SpriteRenderer spriteMiku;
    private Transform transformMiku;
    private Vector3 posicionAnterior;
    private Vector2 posicionBaseActual;
    private float tiempoPaso;

    [Header("1. Sprites por ángulo (desde Assets/_Project/Art)")]
    [Tooltip("Mochila lisa vista por detrás (backpack_0)")]
    public Sprite spriteEspalda;
    [Tooltip("Opcional: solo correas sin fondo oscuro si decides dibujarlas después")]
    public Sprite spriteFrenteCorreas;
    [Tooltip("Perfil mirando a la derecha (backpack_15)")]
    public Sprite spriteDerecha;
    [Tooltip("Perfil mirando a la izquierda (backpack_21)")]
    public Sprite spriteIzquierda;
    [Tooltip("Ángulo 3/4 mirando a la derecha (backpack_32)")]
    public Sprite spriteDiagonalDerecha;
    [Tooltip("Ángulo 3/4 mirando a la izquierda (backpack_37)")]
    public Sprite spriteDiagonalIzquierda;

    [Header("2. Comportamiento de frente")]
    [Tooltip("Oculta la mochila cuando Miku camina hacia abajo para que no tape su uniforme")]
    public bool ocultarDeFrente = true;

    [Header("3. Posiciones cardinales")]
    public Vector2 posEspalda = new Vector2(0f, -0.05f);
    public Vector2 posFrente = new Vector2(0f, -0.09f);
    public Vector2 posDerecha = new Vector2(-0.14f, -0.05f);
    public Vector2 posIzquierda = new Vector2(0.14f, -0.05f);

    [Header("4. Posiciones diagonales")]
    public Vector2 posArribaDerecha = new Vector2(-0.11f, -0.05f);
    public Vector2 posArribaIzquierda = new Vector2(0.11f, -0.05f);
    public Vector2 posAbajoDerecha = new Vector2(-0.12f, -0.04f);
    public Vector2 posAbajoIzquierda = new Vector2(0.12f, -0.04f);

    [Header("5. Escala por vista")]
    public Vector2 escalaNormal = new Vector2(0.65f, 0.65f);
    public Vector2 escalaFrente = new Vector2(0.46f, 0.55f);

    [Header("6. Rebote al caminar (Bobbing)")]
    public float frecuenciaPaso = 14f;
    public float alturaRebote = 0.015f;

    private void OnEnable()
    {
        spriteMochila = GetComponent<SpriteRenderer>();
        transformMiku = transform.parent;

        if (transformMiku != null)
        {
            spriteMiku = transformMiku.GetComponent<SpriteRenderer>();
            posicionAnterior = transformMiku.position;
        }

        posicionBaseActual = posEspalda;
        transform.localScale = new Vector3(escalaNormal.x, escalaNormal.y, 1f);

        if (spriteMochila != null && spriteMiku != null)
        {
            spriteMochila.enabled = true;
            spriteMochila.sortingLayerID = spriteMiku.sortingLayerID;
            spriteMochila.sortingOrder = spriteMiku.sortingOrder + 1;
            if (spriteEspalda != null) spriteMochila.sprite = spriteEspalda;
        }
    }

    private void LateUpdate()
    {
        if (spriteMiku == null || transformMiku == null) return;

        Vector3 desplazamiento = transformMiku.position - posicionAnterior;
        posicionAnterior = transformMiku.position;

        Vector2 direccion = new Vector2(desplazamiento.x, desplazamiento.y);
        if (direccion.sqrMagnitude < 0.00001f)
        {
            direccion = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        }

        if (direccion.sqrMagnitude < 0.01f)
        {
            tiempoPaso = 0f;
            transform.localPosition = posicionBaseActual;
            return;
        }

        spriteMochila.flipX = false;
        int capaEncima = spriteMiku.sortingOrder + 1;
        int capaDetras = spriteMiku.sortingOrder - 1;

        float angulo = Mathf.Atan2(direccion.y, direccion.x) * Mathf.Rad2Deg;

        if (angulo >= 67.5f && angulo < 112.5f)
        {
            // ARRIBA (De espaldas)
            spriteMochila.enabled = true;
            if (spriteEspalda != null) spriteMochila.sprite = spriteEspalda;
            posicionBaseActual = posEspalda;
            transform.localScale = new Vector3(escalaNormal.x, escalaNormal.y, 1f);
            spriteMochila.sortingOrder = capaEncima;
        }
        else if (angulo >= 22.5f && angulo < 67.5f)
        {
            // DIAGONAL ARRIBA-DERECHA
            spriteMochila.enabled = true;
            Sprite s = spriteDiagonalDerecha != null ? spriteDiagonalDerecha : spriteDerecha;
            if (s != null) spriteMochila.sprite = s;
            posicionBaseActual = posArribaDerecha;
            transform.localScale = new Vector3(escalaNormal.x, escalaNormal.y, 1f);
            spriteMochila.sortingOrder = capaEncima;
        }
        else if (angulo >= -22.5f && angulo < 22.5f)
        {
            // DERECHA
            spriteMochila.enabled = true;
            if (spriteDerecha != null) spriteMochila.sprite = spriteDerecha;
            posicionBaseActual = posDerecha;
            transform.localScale = new Vector3(escalaNormal.x, escalaNormal.y, 1f);
            spriteMochila.sortingOrder = capaDetras;
        }
        else if (angulo >= -67.5f && angulo < -22.5f)
        {
            // DIAGONAL ABAJO-DERECHA
            spriteMochila.enabled = true;
            Sprite s = spriteDiagonalDerecha != null ? spriteDiagonalDerecha : spriteDerecha;
            if (s != null) spriteMochila.sprite = s;
            posicionBaseActual = posAbajoDerecha;
            transform.localScale = new Vector3(escalaNormal.x, escalaNormal.y, 1f);
            spriteMochila.sortingOrder = capaDetras;
        }
        else if (angulo >= -112.5f && angulo < -67.5f)
        {
            // ABAJO (De frente)
            if (ocultarDeFrente)
            {
                spriteMochila.enabled = false;
                return;
            }

            spriteMochila.enabled = true;
            if (spriteFrenteCorreas != null) spriteMochila.sprite = spriteFrenteCorreas;
            posicionBaseActual = posFrente;
            transform.localScale = new Vector3(escalaFrente.x, escalaFrente.y, 1f);
            spriteMochila.sortingOrder = capaEncima;
        }
        else if (angulo >= -157.5f && angulo < -112.5f)
        {
            // DIAGONAL ABAJO-IZQUIERDA
            spriteMochila.enabled = true;
            Sprite s = spriteDiagonalIzquierda != null ? spriteDiagonalIzquierda : spriteIzquierda;
            if (s != null) spriteMochila.sprite = s;
            posicionBaseActual = posAbajoIzquierda;
            transform.localScale = new Vector3(escalaNormal.x, escalaNormal.y, 1f);
            spriteMochila.sortingOrder = capaDetras;
        }
        else if (angulo >= 112.5f && angulo < 157.5f)
        {
            // DIAGONAL ARRIBA-IZQUIERDA
            spriteMochila.enabled = true;
            Sprite s = spriteDiagonalIzquierda != null ? spriteDiagonalIzquierda : spriteIzquierda;
            if (s != null) spriteMochila.sprite = s;
            posicionBaseActual = posArribaIzquierda;
            transform.localScale = new Vector3(escalaNormal.x, escalaNormal.y, 1f);
            spriteMochila.sortingOrder = capaEncima;
        }
        else
        {
            // IZQUIERDA
            spriteMochila.enabled = true;
            if (spriteIzquierda != null) spriteMochila.sprite = spriteIzquierda;
            posicionBaseActual = posIzquierda;
            transform.localScale = new Vector3(escalaNormal.x, escalaNormal.y, 1f);
            spriteMochila.sortingOrder = capaDetras;
        }

        tiempoPaso += Time.deltaTime * frecuenciaPaso;
        float offsetY = Mathf.Abs(Mathf.Sin(tiempoPaso)) * alturaRebote;
        transform.localPosition = new Vector3(posicionBaseActual.x, posicionBaseActual.y + offsetY, 0f);
    }
}