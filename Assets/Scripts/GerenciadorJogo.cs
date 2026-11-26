using UnityEngine;

public class GerenciadorJogo : MonoBehaviour
{
    public float duracaoPartida = 300f;
    public float tempoRestante;
    public bool partidaEmAndamento;

    private void Start()
    {
        tempoRestante = duracaoPartida;
        partidaEmAndamento = true;
    }

    private void Update()
    {
        if (!partidaEmAndamento) return;

        tempoRestante -= Time.deltaTime;
        if (tempoRestante <= 0f)
        {
            tempoRestante = 0f;
            partidaEmAndamento = false;
            Debug.Log("Tempo de partida encerrado.");
        }
    }

    public void IniciarPartida()
    {
        tempoRestante = duracaoPartida;
        partidaEmAndamento = true;
    }

    public void EncerrarPartida()
    {
        partidaEmAndamento = false;
    }
}
