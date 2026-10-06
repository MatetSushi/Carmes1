using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    void Start()
    {
        Debug.Log("Hola Mundo, mi primer juego en Unity");
    }

    void Update()
    {
        Vector2 input = Vector2.zero;

        if (Keyboard.current.upArrowKey.isPressed || Keyboard.current.wKey.isPressed) input.y = 1;
        if (Keyboard.current.downArrowKey.isPressed || Keyboard.current.sKey.isPressed) input.y = -1;
        if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed) input.x = -1;
        if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed) input.x = 1;

        transform.Translate(new Vector3(input.x, input.y, 0f) * speed * Time.deltaTime);
    }
}