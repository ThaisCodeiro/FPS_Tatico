using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class JogadorController : MonoBehaviour
{
    public float velocidade = 5f;
    public float velocidadeCorrida = 8f;
    public float forcaPulo = 2f;
    public float sensibilidadeMouse = 0.15f;
    public Transform cameraJogador;

    private CharacterController controlador;
    private float rotacaoVertical;
    private float velocidadeVertical;

    private void Awake()
    {
        controlador = GetComponent<CharacterController>();
    }

    private void Start()
    {
        if (cameraJogador == null && Camera.main != null)
            cameraJogador = Camera.main.transform;

        TravarCursor();
    }

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame &&
            Cursor.lockState != CursorLockMode.Locked)
        {
            TravarCursor();
        }

        Movimentar();
        ControlarCamera();
    }

    private void TravarCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Movimentar()
    {
        if (Keyboard.current == null) return;

        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.aKey.isPressed) horizontal -= 1f;
        if (Keyboard.current.dKey.isPressed) horizontal += 1f;
        if (Keyboard.current.wKey.isPressed) vertical += 1f;
        if (Keyboard.current.sKey.isPressed) vertical -= 1f;

        Vector3 movimento =
            transform.right * horizontal + transform.forward * vertical;
        movimento = Vector3.ClampMagnitude(movimento, 1f);

        bool correndo = Keyboard.current.leftShiftKey.isPressed;
        float velocidadeAtual = correndo ? velocidadeCorrida : velocidade;

        controlador.Move(movimento * velocidadeAtual * Time.deltaTime);

        if (controlador.isGrounded)
        {
            if (velocidadeVertical < 0f) velocidadeVertical = -2f;

            if (Keyboard.current.spaceKey.wasPressedThisFrame)
                velocidadeVertical =
                    Mathf.Sqrt(forcaPulo * -2f * Physics.gravity.y);
        }

        velocidadeVertical += Physics.gravity.y * Time.deltaTime;
        controlador.Move(Vector3.up * velocidadeVertical * Time.deltaTime);
    }

    private void ControlarCamera()
    {
        if (cameraJogador == null || Mouse.current == null ||
            Cursor.lockState != CursorLockMode.Locked)
            return;

        Vector2 mouse = Mouse.current.delta.ReadValue();
        rotacaoVertical -= mouse.y * sensibilidadeMouse;
        rotacaoVertical = Mathf.Clamp(rotacaoVertical, -85f, 85f);

        cameraJogador.localRotation =
            Quaternion.Euler(rotacaoVertical, 0f, 0f);

        transform.Rotate(Vector3.up * mouse.x * sensibilidadeMouse);
    }
}
