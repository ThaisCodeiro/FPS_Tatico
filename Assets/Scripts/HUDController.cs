using UnityEngine;

public class HUDController : MonoBehaviour
{
    public SistemaVida vida;
    public ArmaController arma;

    private GUIStyle texto;
    private GUIStyle mira;
    private Texture2D branco;

    private void Awake()
    {
        vida = GetComponent<SistemaVida>();
        arma = GetComponent<ArmaController>();
        branco = new Texture2D(1, 1);
        branco.SetPixel(0, 0, Color.white);
        branco.Apply();
    }

    private void OnGUI()
    {
        if (texto == null)
        {
            texto = new GUIStyle(GUI.skin.label);
            texto.fontSize = 19;
            texto.fontStyle = FontStyle.Bold;
            texto.normal.textColor = Color.white;

            mira = new GUIStyle(texto);
            mira.fontSize = 27;
            mira.alignment = TextAnchor.MiddleCenter;
        }

        float vidaAtual = vida != null ? vida.vidaAtual : 0f;
        float vidaMaxima = vida != null ? vida.vidaMaxima : 100f;
        int municao = arma != null ? arma.municaoAtual : 0;
        int reserva = arma != null ? arma.municaoReserva : 0;

        // Painel inferior esquerdo
        GUI.color = new Color(0.02f, 0.04f, 0.05f, 0.82f);
        GUI.Box(new Rect(18, Screen.height - 92, 270, 72), GUIContent.none);

        GUI.color = Color.white;
        GUI.Label(new Rect(30, Screen.height - 84, 220, 25),
            "VIDA  " + Mathf.CeilToInt(vidaAtual) + " / " +
            Mathf.CeilToInt(vidaMaxima), texto);

        // Barra de vida
        float largura = 235f;
        GUI.color = new Color(0.18f, 0.18f, 0.18f, 1f);
        GUI.DrawTexture(new Rect(30, Screen.height - 52, largura, 15), branco);

        float proporcao = vidaMaxima > 0 ? Mathf.Clamp01(vidaAtual / vidaMaxima) : 0;
        GUI.color = proporcao > 0.3f ? new Color(0.15f, 0.8f, 0.32f) :
            new Color(0.9f, 0.15f, 0.12f);
        GUI.DrawTexture(new Rect(30, Screen.height - 52, largura * proporcao, 15), branco);

        // Munição no canto inferior direito
        GUI.color = new Color(0.02f, 0.04f, 0.05f, 0.82f);
        GUI.Box(new Rect(Screen.width - 220, Screen.height - 82, 200, 62), GUIContent.none);
        GUI.color = Color.white;
        GUI.Label(new Rect(Screen.width - 205, Screen.height - 72, 180, 40),
            "MUNIÇÃO  " + municao + " / " + reserva, texto);

        // Mira central
        GUI.color = Color.white;
        GUI.Label(new Rect(Screen.width / 2f - 20, Screen.height / 2f - 24,
            40, 48), "+", mira);

        GUI.color = Color.white;
    }
}
