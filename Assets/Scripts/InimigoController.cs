using UnityEngine;

[RequireComponent(typeof(SistemaVida))]
public class InimigoController : MonoBehaviour
{
    public float velocidade = 2.5f;
    public float distanciaAtaque = 2f;
    public float intervaloAtaque = 1.2f;
    public float danoPorAtaque = 10f;

    private Transform jogador;
    private SistemaVida vidaJogador;
    private float proximoAtaque;

    private void Start()
    {
        GameObject objetoJogador = GameObject.FindGameObjectWithTag("Player");
        if (objetoJogador != null)
        {
            jogador = objetoJogador.transform;
            vidaJogador = objetoJogador.GetComponent<SistemaVida>();
        }
    }

    private void Update()
    {
        if (jogador == null || vidaJogador == null ||
            vidaJogador.destruido)
            return;

        Vector3 direcao = jogador.position - transform.position;
        direcao.y = 0f;

        float distancia = direcao.magnitude;
        if (distancia > distanciaAtaque)
        {
            Vector3 passo = direcao.normalized * velocidade * Time.deltaTime;
            transform.position += passo;
            if (direcao.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.LookRotation(direcao);
        }
        else if (Time.time >= proximoAtaque)
        {
            proximoAtaque = Time.time + intervaloAtaque;
            vidaJogador.ReceberDano(danoPorAtaque);
        }
    }
}
