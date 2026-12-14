using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class AutoSkyboxSetup
{
    static AutoSkyboxSetup()
    {
        EditorApplication.delayCall += ApplySkyboxIfNeeded;
    }

    private static void ApplySkyboxIfNeeded()
    {
        bool changed = false;
        string matPath = "Assets/Materials/ParkourSky.mat";
        Material skyMat = AssetDatabase.LoadAssetAtPath<Material>(matPath);

        if (skyMat == null)
        {
            Shader skyShader = Shader.Find("Skybox/6 Sided");
            if (skyShader != null)
            {
                skyMat = new Material(skyShader);
                SetClampAndAssign(skyMat, "_FrontTex", "Assets/Materials/Sky/sky_front.png");
                SetClampAndAssign(skyMat, "_BackTex", "Assets/Materials/Sky/sky_back.png");
                SetClampAndAssign(skyMat, "_LeftTex", "Assets/Materials/Sky/sky_left.png");
                SetClampAndAssign(skyMat, "_RightTex", "Assets/Materials/Sky/sky_right.png");
                SetClampAndAssign(skyMat, "_UpTex", "Assets/Materials/Sky/sky_up.png");
                SetClampAndAssign(skyMat, "_DownTex", "Assets/Materials/Sky/sky_down.png");

                AssetDatabase.CreateAsset(skyMat, matPath);
                AssetDatabase.SaveAssets();
                changed = true;
            }
        }

        if (skyMat != null && RenderSettings.skybox != skyMat)
        {
            RenderSettings.skybox = skyMat;
            DynamicGI.UpdateEnvironment();
            changed = true;
        }

        if (ApplyCustomMeshes())
        {
            changed = true;
        }

        if (changed)
        {
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveOpenScenes();
        }
    }

    private static bool ApplyCustomMeshes()
    {
        Mesh crystalMesh = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Meshes/CrystalPickup.obj");
        Mesh hazardMesh = AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Meshes/HazardBarrier.obj");
        if (crystalMesh == null && hazardMesh == null)
        {
            return false;
        }

        bool changed = false;
        foreach (MeshFilter mf in Object.FindObjectsByType<MeshFilter>(FindObjectsSortMode.None))
        {
            if (crystalMesh != null && mf.gameObject.name.StartsWith("Pickup_") && mf.sharedMesh != crystalMesh)
            {
                mf.sharedMesh = crystalMesh;
                changed = true;
            }
            else if (hazardMesh != null && mf.gameObject.name.StartsWith("Obstacle_") && mf.sharedMesh != hazardMesh)
            {
                mf.sharedMesh = hazardMesh;
                changed = true;
            }
        }
        return changed;
    }

    private static void SetClampAndAssign(Material mat, string prop, string texPath)
    {
        TextureImporter importer = AssetImporter.GetAtPath(texPath) as TextureImporter;
        if (importer != null && importer.wrapMode != TextureWrapMode.Clamp)
        {
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.SaveAndReimport();
        }

        Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
        if (tex != null)
        {
            mat.SetTexture(prop, tex);
        }
    }
}
