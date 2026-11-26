
using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ConfigurarQualidadePC : EditorWindow
{
    [MenuItem("FPS Tatico/Configuracao Grafica/Qualidade PC")]
    public static void Abrir()
    {
        GetWindow<ConfigurarQualidadePC>(
            "Qualidade Grafica PC"
        );
    }

    private void OnGUI()
    {
        GUILayout.Space(10);

        EditorGUILayout.LabelField(
            "CONFIGURACAO GRAFICA - PC",
            EditorStyles.boldLabel
        );

        EditorGUILayout.HelpBox(
            "Configuracao automatica do Universal Render Pipeline. " +
            "O script altera somente o PC_RPAsset.",
            MessageType.Info
        );

        GUILayout.Space(10);

        if (GUILayout.Button(
            "APLICAR QUALIDADE ALTA",
            GUILayout.Height(40)))
        {
            AplicarConfiguracao();
        }

        GUILayout.Space(8);

        if (GUILayout.Button(
            "LOCALIZAR PC_RPAsset",
            GUILayout.Height(30)))
        {
            LocalizarAsset();
        }
    }

    private static void AplicarConfiguracao()
    {
        string[] guids = AssetDatabase.FindAssets(
            "PC_RPAsset t:UniversalRenderPipelineAsset"
        );

        if (guids.Length == 0)
        {
            Debug.LogError(
                "PC_RPAsset nao encontrado. Verifique o nome do asset."
            );
            return;
        }

        string caminho = AssetDatabase.GUIDToAssetPath(guids[0]);

        UniversalRenderPipelineAsset asset =
            AssetDatabase.LoadAssetAtPath
            <UniversalRenderPipelineAsset>(caminho);

        if (asset == null)
        {
            Debug.LogError("Nao foi possivel carregar o PC_RPAsset.");
            return;
        }

        Undo.RecordObject(asset, "Configurar qualidade grafica PC");

        SerializedObject dados = new SerializedObject(asset);
        dados.Update();

        bool encontrou = false;

        // HDR
        encontrou |= DefinirBool(
            dados, "m_SupportsHDR", true
        );

        // Anti-aliasing MSAA 4x
        encontrou |= DefinirInt(
            dados, "m_MSAA", 4
        );

        // Escala de renderizacao
        encontrou |= DefinirFloat(
            dados, "m_RenderScale", 1f
        );

        // Sombras da luz principal
        encontrou |= DefinirBool(
            dados, "m_SupportsMainLightShadows", true
        );

        encontrou |= DefinirInt(
            dados, "m_MainLightShadowmapResolution", 2048
        );

        // Sombras de luzes adicionais
        encontrou |= DefinirBool(
            dados, "m_SupportsAdditionalLightShadows", true
        );

        encontrou |= DefinirInt(
            dados, "m_AdditionalLightsShadowmapResolution", 1024
        );

        // Distancia e cascatas das sombras
        encontrou |= DefinirFloat(
            dados, "m_ShadowDistance", 120f
        );

        encontrou |= DefinirInt(
            dados, "m_ShadowCascadeCount", 4
        );

        // Sombras suaves
        encontrou |= DefinirBool(
            dados, "m_SoftShadowsSupported", true
        );

        dados.ApplyModifiedProperties();

        EditorUtility.SetDirty(asset);
        AssetDatabase.SaveAssets();

        Debug.Log(
            "Configuracao grafica aplicada ao PC_RPAsset. " +
            "Confira os campos no Inspector."
        );

        Selection.activeObject = asset;
        EditorGUIUtility.PingObject(asset);

        if (!encontrou)
        {
            Debug.LogWarning(
                "Algumas propriedades nao foram localizadas. " +
                "Confira os campos no Inspector."
            );
        }
    }

    private static bool DefinirBool(
        SerializedObject dados,
        string nome,
        bool valor)
    {
        SerializedProperty propriedade =
            dados.FindProperty(nome);

        if (propriedade == null)
            return false;

        propriedade.boolValue = valor;
        return true;
    }

    private static bool DefinirInt(
        SerializedObject dados,
        string nome,
        int valor)
    {
        SerializedProperty propriedade =
            dados.FindProperty(nome);

        if (propriedade == null)
            return false;

        propriedade.intValue = valor;
        return true;
    }

    private static bool DefinirFloat(
        SerializedObject dados,
        string nome,
        float valor)
    {
        SerializedProperty propriedade =
            dados.FindProperty(nome);

        if (propriedade == null)
            return false;

        propriedade.floatValue = valor;
        return true;
    }

    private static void LocalizarAsset()
    {
        string[] guids = AssetDatabase.FindAssets(
            "PC_RPAsset t:UniversalRenderPipelineAsset"
        );

        if (guids.Length == 0)
        {
            Debug.LogError("PC_RPAsset nao encontrado.");
            return;
        }

        string caminho = AssetDatabase.GUIDToAssetPath(guids[0]);

        Object asset = AssetDatabase.LoadAssetAtPath<Object>(caminho);

        Selection.activeObject = asset;
        EditorGUIUtility.PingObject(asset);
    }
}

