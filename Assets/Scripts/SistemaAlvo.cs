using System.Collections;
using UnityEngine;

public class SistemaAlvo : MonoBehaviour
{
    public float resistencia = 100f;
    public float vidaAtual = 100f;
    public float tempoParaReaparecer = 1.5f;

    private Renderer[] renderizadores;
    private Collider[] colisores;
    private bool destruido;

    private void Awake()
    {
        vidaAtual = resistencia;
        renderizadores = GetComponentsInChildren<Renderer>();
        colisores = GetComponentsInChildren<Collider>();
    }

    public void ReceberDano(float dano)
    {
        if (destruido || dano <= 0f) return;

        vidaAtual = Mathf.Max(0f, vidaAtual - dano);
        Debug.Log(name + " recebeu " + dano +
                  " de dano. Vida restante: " + vidaAtual);

        if (vidaAtual <= 0f)
            StartCoroutine(Reaparecer());
    }

    private IEnumerator Reaparecer()
    {
        destruido = true;

        foreach (Renderer item in renderizadores)
            if (item != null) item.enabled = false;

        foreach (Collider item in colisores)
            if (item != null) item.enabled = false;

        yield return new WaitForSeconds(tempoParaReaparecer);

        vidaAtual = resistencia;
        foreach (Renderer item in renderizadores)
            if (item != null) item.enabled = true;

        foreach (Collider item in colisores)
            if (item != null) item.enabled = true;

        destruido = false;
        Debug.Log(name + " voltou ao treinamento.");
    }
}
