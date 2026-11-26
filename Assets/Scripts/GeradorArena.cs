
using UnityEngine;

public class GeradorArena : MonoBehaviour
{
    [Header("Dimensões")]
    [SerializeField] private float tamanhoTerreno = 160f;
    [SerializeField] private float tamanhoPiso = 58f;

    [Header("Cores")]
    [SerializeField] private Color corGrama = new Color(0.24f, 0.34f, 0.19f);
    [SerializeField] private Color corConcreto = new Color(0.38f, 0.39f, 0.37f);
    [SerializeField] private Color corTerra = new Color(0.34f, 0.25f, 0.16f);
    [SerializeField] private Color corMetal = new Color(0.20f, 0.23f, 0.24f);
    [SerializeField] private Color corMadeira = new Color(0.38f, 0.27f, 0.16f);

    private Transform terreno;
    private Transform piso;
    private Transform perimetro;
    private Transform vegetacao;
    private Transform estruturas;
    private Transform detalhes;

    [ContextMenu("Gerar Arena Outdoor Definitiva")]
    public void GerarArenaCompleta()
    {
        Remover("Arena_Gerada");

        GameObject arena = new GameObject("Arena_Gerada");

        terreno = CriarGrupo(arena.transform, "01_Terreno");
        piso = CriarGrupo(arena.transform, "02_Piso");
        perimetro = CriarGrupo(arena.transform, "03_Perimetro");
        vegetacao = CriarGrupo(arena.transform, "04_Vegetacao");
        estruturas = CriarGrupo(arena.transform, "05_Estruturas");
        detalhes = CriarGrupo(arena.transform, "06_Detalhes");

        CriarTerreno();
        CriarPiso();
        CriarPerimetro();
        CriarVegetacao();
        CriarEstruturas();
        CriarDetalhes();
        ConfigurarAmbiente();

        Debug.Log("Arena Outdoor gerada. Confira a cena e salve com Ctrl+S.");
    }

    private Transform CriarGrupo(Transform pai, string nome)
    {
        GameObject grupo = new GameObject(nome);
        grupo.transform.SetParent(pai, false);
        return grupo.transform;
    }

    private void CriarTerreno()
    {
        CriarObjeto(
            terreno, "Terreno_Grama",
            PrimitiveType.Plane,
            new Vector3(0f, -0.12f, 0f),
            new Vector3(tamanhoTerreno / 10f, 1f, tamanhoTerreno / 10f),
            corGrama, true
        );

        CriarObjeto(
            terreno, "Area_Terra_Central",
            PrimitiveType.Cube,
            new Vector3(0f, -0.025f, 0f),
            new Vector3(72f, 0.08f, 82f),
            corTerra, false
        );
    }

    private void CriarPiso()
    {
        CriarObjeto(
            piso, "Piso_Centro_Treino",
            PrimitiveType.Cube,
            new Vector3(0f, 0.06f, 8f),
            new Vector3(tamanhoPiso, 0.16f, tamanhoPiso),
            corConcreto, true
        );

        // Juntas visuais do concreto
        for (int x = -24; x <= 24; x += 12)
        {
            CriarObjeto(
                piso, "Junta_Piso_Vertical",
                PrimitiveType.Cube,
                new Vector3(x, 0.145f, 8f),
                new Vector3(0.035f, 0.006f, tamanhoPiso - 1f),
                new Color(0.25f, 0.26f, 0.25f), false
            );
        }

        for (int z = -16; z <= 32; z += 12)
        {
            CriarObjeto(
                piso, "Junta_Piso_Horizontal",
                PrimitiveType.Cube,
                new Vector3(0f, 0.146f, z + 8f),
                new Vector3(tamanhoPiso - 1f, 0.006f, 0.035f),
                new Color(0.25f, 0.26f, 0.25f), false
            );
        }
    }

    private void CriarPerimetro()
    {
        float limite = tamanhoTerreno / 2f - 5f;

        CriarCercaLateral(
            new Vector3(0f, 1.5f, limite),
            new Vector3(tamanhoTerreno - 10f, 3f, 0.12f)
        );

        CriarCercaLateral(
            new Vector3(0f, 1.5f, -limite),
            new Vector3(tamanhoTerreno - 10f, 3f, 0.12f)
        );

        CriarCercaLateral(
            new Vector3(limite, 1.5f, 0f),
            new Vector3(0.12f, 3f, tamanhoTerreno - 10f)
        );

        CriarCercaLateral(
            new Vector3(-limite, 1.5f, 0f),
            new Vector3(0.12f, 3f, tamanhoTerreno - 10f)
        );

        // Postes visuais
        for (float p = -limite; p <= limite; p += 10f)
        {
            CriarObjeto(
                perimetro, "Poste_Perimetro",
                PrimitiveType.Cube,
                new Vector3(p, 1.5f, limite),
                new Vector3(0.16f, 3f, 0.16f),
                corMetal, false
            );

            CriarObjeto(
                perimetro, "Poste_Perimetro",
                PrimitiveType.Cube,
                new Vector3(p, 1.5f, -limite),
                new Vector3(0.16f, 3f, 0.16f),
                corMetal, false
            );

            CriarObjeto(
                perimetro, "Poste_Perimetro",
                PrimitiveType.Cube,
                new Vector3(limite, 1.5f, p),
                new Vector3(0.16f, 3f, 0.16f),
                corMetal, false
            );

            CriarObjeto(
                perimetro, "Poste_Perimetro",
                PrimitiveType.Cube,
                new Vector3(-limite, 1.5f, p),
                new Vector3(0.16f, 3f, 0.16f),
                corMetal, false
            );
        }
    }

    private void CriarCercaLateral(Vector3 posicao, Vector3 escala)
    {
        CriarObjeto(
            perimetro, "Tela_Perimetro",
            PrimitiveType.Cube,
            posicao,
            escala,
            new Color(0.22f, 0.25f, 0.24f),
            false
        );
    }

    private void CriarVegetacao()
    {
        Vector3[] posicoes =
        {
            new Vector3(-65f, 0f, -55f),
            new Vector3(-55f, 0f, 55f),
            new Vector3(60f, 0f, -45f),
            new Vector3(65f, 0f, 55f),
            new Vector3(-70f, 0f, 5f),
            new Vector3(70f, 0f, 10f),
            new Vector3(-48f, 0f, -65f),
            new Vector3(45f, 0f, 65f)
        };

        foreach (Vector3 pos in posicoes)
            CriarArvore(vegetacao, pos);
    }

    private void CriarArvore(Transform pai, Vector3 posicao)
    {
        CriarObjeto(
            pai, "Tronco",
            PrimitiveType.Cylinder,
            posicao + new Vector3(0f, 1.5f, 0f),
            new Vector3(0.35f, 1.5f, 0.35f),
            new Color(0.30f, 0.20f, 0.12f), false
        );

        CriarObjeto(
            pai, "Copa",
            PrimitiveType.Sphere,
            posicao + new Vector3(0f, 4f, 0f),
            new Vector3(3.5f, 3.8f, 3.5f),
            new Color(0.18f, 0.32f, 0.15f), false
        );
    }

    private void CriarEstruturas()
    {
        CriarObjeto(
            estruturas, "Estrutura_Madeira_01",
            PrimitiveType.Cube,
            new Vector3(-27f, 1.2f, 20f),
            new Vector3(0.18f, 2.4f, 7f),
            corMadeira, true
        );

        CriarObjeto(
            estruturas, "Estrutura_Madeira_02",
            PrimitiveType.Cube,
            new Vector3(27f, 1.2f, 35f),
            new Vector3(0.18f, 2.4f, 7f),
            corMadeira, true
        );

        CriarObjeto(
            estruturas, "Caixa_Cenica_01",
            PrimitiveType.Cube,
            new Vector3(-35f, 0.6f, 5f),
            new Vector3(2.5f, 1.2f, 2.5f),
            corMadeira, false
        );

        CriarObjeto(
            estruturas, "Caixa_Cenica_02",
            PrimitiveType.Cube,
            new Vector3(35f, 0.6f, -10f),
            new Vector3(2.5f, 1.2f, 2.5f),
            corMadeira, false
        );
    }

    private void CriarDetalhes()
    {
        CriarObjeto(
            detalhes, "Tambor_Laranja",
            PrimitiveType.Cylinder,
            new Vector3(-34f, 0.9f, 30f),
            new Vector3(0.8f, 0.9f, 0.8f),
            new Color(0.85f, 0.29f, 0.08f), false
        );

        CriarObjeto(
            detalhes, "Tambor_Azul",
            PrimitiveType.Cylinder,
            new Vector3(34f, 0.9f, 25f),
            new Vector3(0.8f, 0.9f, 0.8f),
            new Color(0.08f, 0.28f, 0.58f), false
        );
    }

    private void ConfigurarAmbiente()
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.62f, 0.66f, 0.72f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.67f, 0.73f, 0.78f);
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.0025f;

        Light sol = FindObjectOfType<Light>();

        if (sol != null && sol.type == LightType.Directional)
        {
            sol.intensity = 1.15f;
            sol.color = new Color(1f, 0.94f, 0.82f);
            sol.shadows = LightShadows.Soft;
            sol.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        }
    }

    private void CriarObjeto(
        Transform pai,
        string nome,
        PrimitiveType tipo,
        Vector3 posicao,
        Vector3 escala,
        Color cor,
        bool manterCollider)
    {
        GameObject objeto = GameObject.CreatePrimitive(tipo);

        objeto.name = nome;
        objeto.transform.SetParent(pai, false);
        objeto.transform.position = posicao;
        objeto.transform.localScale = escala;

        Renderer renderer = objeto.GetComponent<Renderer>();

        if (renderer != null)
        {
            Material material = CriarMaterial(nome + "_Material", cor);

            if (material != null)
                renderer.sharedMaterial = material;
        }

        if (!manterCollider)
        {
            Collider col = objeto.GetComponent<Collider>();

            if (col != null)
                DestroyImmediate(col);
        }
    }

    private Material CriarMaterial(string nome, Color cor)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");

        if (shader == null)
            shader = Shader.Find("Standard");

        if (shader == null)
        {
            Debug.LogError("Nenhum Shader compatível foi encontrado.");
            return null;
        }

        Material material = new Material(shader);
        material.name = nome;
        material.color = cor;

        if (material.HasProperty("_Smoothness"))
            material.SetFloat("_Smoothness", 0.18f);

        return material;
    }

    private void Remover(string nome)
    {
        GameObject antigo = GameObject.Find(nome);

        if (antigo != null)
            DestroyImmediate(antigo);
    }
}
