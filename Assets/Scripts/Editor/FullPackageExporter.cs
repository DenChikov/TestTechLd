using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class FullPackageExporter
{
    // Dependency tracking follows asset references, not C# types: base classes, interfaces,
    // editor tools, DOTween dlls and Resources-loaded assets would be missed without these.
    private static readonly string[] ExtraFolders =
    {
        "Assets/Plugins",
        "Assets/Resources",
        "Assets/Settings",
        "Assets/UI Toolkit",
    };

    [MenuItem("Tools/Export Scene Package")]
    private static void Export()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        string scenePath = EditorSceneManager.GetActiveScene().path;
        if (string.IsNullOrEmpty(scenePath))
        {
            EditorUtility.DisplayDialog("Export", "Save the scene first.", "OK");
            return;
        }

        string path = EditorUtility.SaveFilePanel("Export scene package", "", "TechLD_Scene", "unitypackage");
        if (string.IsNullOrEmpty(path)) return;

        var paths = new HashSet<string>();

        // scene + everything it references; Packages/ content can't go into a .unitypackage
        foreach (string dep in AssetDatabase.GetDependencies(scenePath, true))
            if (dep.StartsWith("Assets/")) paths.Add(dep);

        foreach (string guid in AssetDatabase.FindAssets("t:Script", new[] { "Assets" }))
            paths.Add(AssetDatabase.GUIDToAssetPath(guid));

        foreach (string guid in AssetDatabase.FindAssets("t:AssemblyDefinitionAsset", new[] { "Assets" }))
            paths.Add(AssetDatabase.GUIDToAssetPath(guid));

        foreach (string folder in ExtraFolders)
            if (AssetDatabase.IsValidFolder(folder)) paths.Add(folder);

        // layers, tags, collision matrix, input handling, quality, URP pipeline reference
        paths.Add("ProjectSettings");

        AssetDatabase.ExportPackage(
            new List<string>(paths).ToArray(),
            path,
            ExportPackageOptions.Recurse | ExportPackageOptions.IncludeLibraryAssets);

        EditorUtility.RevealInFinder(path);
    }
}
