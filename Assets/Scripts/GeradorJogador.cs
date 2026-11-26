using UnityEngine;

public class GeradorJogador : MonoBehaviour
{
    [ContextMenu("Criar Jogador FPS")]
    public void CriarJogador()
    {
        GameObject antigo = GameObject.Find("Jogador");
        if (antigo != null) DestroyImmediate(antigo);

        Camera[] cameras = FindObjectsOfType<Camera>();
        foreach (Camera cameraExistente in cameras)
        {
            if (cameraExistente.CompareTag("MainCamera"))
                DestroyImmediate(cameraExistente.gameObject);
        }

        GameObject jogador = new GameObject("Jogador");
        jogador.tag = "Player";
        jogador.transform.position = new Vector3(0f, 0f, -35f);

        CharacterController controle =
            jogador.AddComponent<CharacterController>();
        controle.height = 2f;
        controle.radius = 0.4f;
        controle.center = new Vector3(0f, 1f, 0f);

        jogador.AddComponent<SistemaVida>();

        JogadorController movimento =
            jogador.AddComponent<JogadorController>();

        GameObject cameraObjeto = new GameObject("Camera FPS");
        cameraObjeto.tag = "MainCamera";
        cameraObjeto.transform.SetParent(jogador.transform);
        cameraObjeto.transform.localPosition = new Vector3(0f, 1.6f, 0f);
        cameraObjeto.transform.localRotation = Quaternion.identity;

        Camera camera = cameraObjeto.AddComponent<Camera>();
        camera.fieldOfView = 90f;
        cameraObjeto.AddComponent<AudioListener>();

        movimento.cameraJogador = cameraObjeto.transform;

        ArmaController arma = jogador.AddComponent<ArmaController>();
        arma.cameraArma = camera;

        jogador.AddComponent<HUDController>();

        Debug.Log("Jogador FPS criado com sucesso!");
    }
}
