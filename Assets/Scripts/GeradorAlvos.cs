
using UnityEngine;

public class GeradorAlvos : MonoBehaviour
{
    [Header("Posições dos alvos")]
    public Vector3 posicaoEsquerda = new Vector3(-12f, 0f, 30f);
    public Vector3 posicaoCentral = new Vector3(0f, 0f, 35f);
    public Vector3 posicaoDireita = new Vector3(12f, 0f, 30f);

    [Header("Aparência")]
    public float alturaAlvo = 2.2f;
    public float larguraAlvo = 0.85f;

    [ContextMenu("Gerar Alvos Visuais Melhorados")]
    public void CriarAlvos()
    {
        GameObject antigo = GameObject.Find("Alvos_Treinamento");

        if (antigo != null)
            DestroyImmediate(antigo);

        GameObject grupo = new GameObject("Alvos_Treinamento");

        CriarPainel(grupo.transform, "Alvo_Esquerdo", posicaoEsquerda);
        CriarPainel(grupo.transform, "Alvo_Central", posicaoCentral);
        CriarPainel(grupo.transform, "Alvo_Direito", posicaoDireita);

        Debug.Log("Alvos visuais melhorados criados!");
    }

    private void CriarPainel(
        Transform pai,
        string nome,
        Vector3 posicao)
    {
        GameObject raiz = new GameObject(nome);

        raiz.transform.SetParent(pai, false);
        raiz.transform.position = posicao;

        // Materiais
        Material papel = CriarMaterial(
            "Papelão kraft",
            new Color(0.68f, 0.51f, 0.34f),
            0f,
            0.2f
        );

        Material tintaEscura = CriarMaterial(
            "Impressão escura",
            new Color(0.13f, 0.15f, 0.16f),
            0f,
            0.25f
        );

        Material tintaClara = CriarMaterial(
            "Impressão clara",
            new Color(0.92f, 0.87f, 0.75f),
            0f,
            0.25f
        );

        Material metal = CriarMaterial(
            "Metal do suporte",
            new Color(0.18f, 0.20f, 0.22f),
            0.65f,
            0.55f
        );

        // Suporte vertical
        CriarParte(
            raiz.transform,
            "Haste",
            new Vector3(0f, 0.85f, 0.10f),
            new Vector3(0.07f, 1.7f, 0.07f),
            metal
        );

        // Base
        CriarParte(
            raiz.transform,
            "Base",
            new Vector3(0f, 0.08f, 0.10f),
            new Vector3(0.65f, 0.12f, 0.35f),
            metal
        );

        // Painel principal
        CriarParte(
            raiz.transform,
            "Painel_Papelao",
            new Vector3(0f, 1.55f, 0f),
            new Vector3(larguraAlvo, alturaAlvo * 0.48f, 0.055f),
            papel
        );

        // Bordas impressas
        CriarParte(
            raiz.transform,
            "Moldura_Superior",
            new Vector3(0f, 2.08f, -0.032f),
            new Vector3(larguraAlvo, 0.035f, 0.012f),
            tintaEscura
        );

        CriarParte(
            raiz.transform,
            "Moldura_Inferior",
            new Vector3(0f, 1.02f, -0.032f),
            new Vector3(larguraAlvo, 0.035f, 0.012f),
            tintaEscura
        );

        // Marcações gráficas decorativas
        CriarParte(
            raiz.transform,
            "Marca_Externa",
            new Vector3(0f, 1.55f, -0.034f),
            new Vector3(0.60f, 0.78f, 0.012f),
            tintaEscura
        );

        CriarParte(
            raiz.transform,
            "Marca_Intermediaria",
            new Vector3(0f, 1.55f, -0.043f),
            new Vector3(0.43f, 0.61f, 0.012f),
            tintaClara
        );

        CriarParte(
            raiz.transform,
            "Marca_Central",
            new Vector3(0f, 1.55f, -0.052f),
            new Vector3(0.25f, 0.40f, 0.012f),
            tintaEscura
        );

        // Collider único na raiz para integração com o sistema atual.
        BoxCollider col = raiz.AddComponent<BoxCollider>();

        col.center = new Vector3(0f, 1.55f, 0f);
        col.size = new Vector3(
            larguraAlvo + 0.1f,
            alturaAlvo,
            0.12f
        );

        // IMPORTANTE:
        // O SistemaAlvo é adicionado depois das partes visuais.
        // Assim, seu Awake() pode encontrar os Renderers dos filhos.
        raiz.AddComponent<SistemaAlvo>();
    }

    private void CriarParte(
        Transform pai,
        string nome,
        Vector3 posicaoLocal,
        Vector3 escala,
        Material material)
    {
        GameObject parte = GameObject.CreatePrimitive(
            PrimitiveType.Cube
        );

        parte.name = nome;

        parte.transform.SetParent(pai, false);
        parte.transform.localPosition = posicaoLocal;
        parte.transform.localScale = escala;

        Renderer renderer = parte.GetComponent<Renderer>();
        renderer.sharedMaterial = material;

        // O alvo usa somente o collider da raiz.
        Collider col = parte.GetComponent<Collider>();

        if (col != null)
            DestroyImmediate(col);
    }

    private Material CriarMaterial(
        string nome,
        Color cor,
        float metalness,
        float smoothness)
    {
        Shader shader = Shader.Find(
            "Universal Render Pipeline/Lit"
        );

        if (shader == null)
            shader = Shader.Find("Standard");

        if (shader == null)
        {
            Debug.LogError("Não foi encontrado um Shader compatível.");
            return null;
        }

        Material material = new Material(shader);

        material.name = nome;
        material.color = cor;

        if (material.HasProperty("_Metallic"))
            material.SetFloat("_Metallic", metalness);

        if (material.HasProperty("_Smoothness"))
            material.SetFloat("_Smoothness", smoothness);

        return material;
    }
}
