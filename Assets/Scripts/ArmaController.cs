
using UnityEngine;
using UnityEngine.InputSystem;

public class ArmaController : MonoBehaviour
{
    public Camera cameraArma;
    public float dano = 25f;
    public float alcance = 100f;
    public float intervaloDisparo = 0.2f;

    public int capacidadeMunicao = 30;
    public int municaoAtual = 30;
    public int municaoReserva = 90;

    private float proximoDisparo;

    private void Start()
    {
        municaoAtual = capacidadeMunicao;

        if (cameraArma == null)
            cameraArma = Camera.main;

        Debug.Log(cameraArma != null
            ? "Câmera da arma conectada."
            : "ERRO: câmera da arma não encontrada!");
    }

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.rKey.wasPressedThisFrame)
        {
            Recarregar();
        }

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            Debug.Log("Clique detectado!");

            if (Cursor.lockState == CursorLockMode.Locked)
                Atirar();
            else
                Debug.Log("Cursor não está travado.");
        }
    }

    private void Atirar()
    {
        if (municaoAtual <= 0)
        {
            Debug.Log("Sem munição!");
            return;
        }

        if (Time.time < proximoDisparo)
            return;

        if (cameraArma == null)
        {
            Debug.LogError("Câmera da arma está vazia!");
            return;
        }

        proximoDisparo = Time.time + intervaloDisparo;
        municaoAtual--;

        Debug.Log("DISPARO! Munição: " + municaoAtual);

        Ray raio = cameraArma.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(raio, out RaycastHit impacto, alcance))
        {
            Debug.Log("Acertou: " + impacto.collider.name);

            SistemaAlvo alvo =
                impacto.collider.GetComponentInParent<SistemaAlvo>();

            if (alvo != null)
            {
                alvo.ReceberDano(dano);
                return;
            }

            SistemaVida vida =
                impacto.collider.GetComponentInParent<SistemaVida>();

            if (vida != null)
                vida.ReceberDano(dano);
        }
        else
        {
            Debug.Log("Disparo não atingiu nenhum objeto.");
        }
    }

    public void Recarregar()
    {
        if (municaoAtual >= capacidadeMunicao ||
            municaoReserva <= 0)
            return;

        int necessario = capacidadeMunicao - municaoAtual;
        int quantidade = Mathf.Min(necessario, municaoReserva);

        municaoAtual += quantidade;
        municaoReserva -= quantidade;

        Debug.Log("Recarga concluída: " + municaoAtual +
                  " | Reserva: " + municaoReserva);
    }
}
