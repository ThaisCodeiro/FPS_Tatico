using System;
using UnityEngine;

public class SistemaVida : MonoBehaviour
{
    public float vidaMaxima = 100f;
    public float vidaAtual = 100f;
    public bool destruido;

    public Action AoMorrer;

    private void Awake()
    {
        vidaAtual = vidaMaxima;
        destruido = false;
    }

    public void ReceberDano(float dano)
    {
        if (destruido || dano <= 0f) return;

        vidaAtual = Mathf.Clamp(vidaAtual - dano, 0f, vidaMaxima);
        if (vidaAtual <= 0f) Morrer();
    }

    public void RestaurarVida(float quantidade)
    {
        if (destruido || quantidade <= 0f) return;
        vidaAtual = Mathf.Clamp(vidaAtual + quantidade, 0f, vidaMaxima);
    }

    private void Morrer()
    {
        if (destruido) return;

        destruido = true;
        AoMorrer?.Invoke();
        Debug.Log(gameObject.name + " foi eliminado.");
        Destroy(gameObject);
    }
}
