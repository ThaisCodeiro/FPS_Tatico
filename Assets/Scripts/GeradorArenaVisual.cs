using UnityEngine;

public class GeradorArenaVisual : MonoBehaviour
{
    [ContextMenu("Adicionar Visual IPSC")]
    public void AdicionarVisualIPSC()
    {
        Transform antigo = transform.Find("Ambientacao_IPSC_Visual");

        if (antigo != null)
            DestroyImmediate(antigo.gameObject);

        GameObject grupo = new GameObject("Ambientacao_IPSC_Visual");
        grupo.transform.SetParent(transform, false);

        Material madeira = CriarMaterial(
            "Madeira",
            new Color(0.38f, 0.25f, 0.14f)
        );

        Material metal = CriarMaterial(
            "Metal",
            new Color(0.15f, 0.17f, 0.19f)
        );

        Material laranja = CriarMaterial(
            "Tambor",
            new Color(0.92f, 0.25f, 0.045f)
        );

        // Painéis laterais decorativos
        CriarBloco(grupo.transform, "Painel Esquerdo",
            new Vector3(-43, 1.6f, 15),
            new Vector3(0.25f, 3.2f, 52), madeira);

        CriarBloco(grupo.transform, "Painel Direito",
            new Vector3(43, 1.6f, 15),
            new Vector3(0.25f, 3.2f, 52), madeira);

        // Postes metálicos
        for (int i = 0; i < 9; i++)
        {
            float z = -8 + i * 6.5f;

            CriarBloco(grupo.transform, "Poste E " + i,
                new Vector3(-47, 2.1f, z),
                new Vector3(0.18f, 4.2f, 0.18f), metal);

            CriarBloco(grupo.transform, "Poste D " + i,
                new Vector3(47, 2.1f, z),
                new Vector3(0.18f, 4.2f, 0.18f), metal);
        }

        // Elementos decorativos
        CriarTambor(grupo.transform, "Tambor 01",
            new Vector3(-34, 0, 2), laranja, metal);

        CriarTambor(grupo.transform, "Tambor 02",
            new Vector3(34, 0, 18), laranja, metal);

        CriarTambor(grupo.transform, "Tambor 03",
            new Vector3(-34, 0, 34), laranja, metal);

        CriarBloco(grupo.transform, "Caixote 01",
            new Vector3(-37, 0.65f, 23),
            new Vector3(2.1f, 1.3f, 1.8f), madeira);

        CriarBloco(grupo.transform, "Caixote 02",
            new Vector3(37, 0.65f, 4),
            new Vector3(2.1f, 1.3f, 1.8f), madeira);

        Debug.Log("Visual IPSC adicionado!");
    }

    private Material CriarMaterial(string nome, Color cor)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");

        if (shader == null)
            shader = Shader.Find("Standard");

        Material material = new Material(shader);
        material.name = nome;
        material.color = cor;

        return material;
    }

    private void CriarBloco(
        Transform pai,
        string nome,
        Vector3 posicao,
        Vector3 escala,
        Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);

        obj.name = nome;
        obj.transform.SetParent(pai, false);
        obj.transform.position = posicao;
        obj.transform.localScale = escala;

        obj.GetComponent<Renderer>().sharedMaterial = material;

        Collider col = obj.GetComponent<Collider>();

        if (col != null)
            DestroyImmediate(col);
    }

    private void CriarTambor(
        Transform pai,
        string nome,
        Vector3 posicao,
        Material corpo,
        Material aro)
    {
        GameObject grupo = new GameObject(nome);

        grupo.transform.SetParent(pai, false);
        grupo.transform.position = posicao;

        GameObject cilindro =
            GameObject.CreatePrimitive(PrimitiveType.Cylinder);

        cilindro.name = "Corpo";
        cilindro.transform.SetParent(grupo.transform, false);
        cilindro.transform.localPosition = new Vector3(0, 0.85f, 0);
        cilindro.transform.localScale = new Vector3(0.82f, 0.85f, 0.82f);
        cilindro.GetComponent<Renderer>().sharedMaterial = corpo;

        DestroyImmediate(cilindro.GetComponent<Collider>());

        for (int i = 0; i < 2; i++)
        {
            GameObject aroObj =
                GameObject.CreatePrimitive(PrimitiveType.Cylinder);

            aroObj.name = "Aro " + i;
            aroObj.transform.SetParent(grupo.transform, false);

            aroObj.transform.localPosition =
                new Vector3(0, i == 0 ? 0.12f : 1.58f, 0);

            aroObj.transform.localScale =
                new Vector3(0.84f, 0.055f, 0.84f);

            aroObj.GetComponent<Renderer>().sharedMaterial = aro;

            DestroyImmediate(aroObj.GetComponent<Collider>());
        }
    }
}