using System.Linq;
using UnityEditor;
using UnityEditor.Overlays;
using UnityEngine;
using UnityEngine.UIElements;


[Overlay(typeof(SceneView), "Заменить на префаб")]
public class ComponentsSpawner : Overlay
{
    private PopupField<GameObject> popup;

    public override VisualElement CreatePanelContent()
    {
        var root = new VisualElement { style = { minWidth = 220 } };

        var prefabs = LoadPrefabs();
        if (prefabs.Count == 0)
        {
            root.Add(new Label("InteractItemData / префабы не найдены"));
            return root;
        }

        popup = new PopupField<GameObject>(
            "Префаб",
            prefabs,
            0,
            p => p ? p.name : "-",
            p => p ? p.name : "-");
        root.Add(popup);

        var button = new Button(ReplaceSelection) { text = "Заспавнить и заменить" };
        button.style.marginTop = 4;
        root.Add(button);

        return root;
    }

    private static System.Collections.Generic.List<GameObject> LoadPrefabs()
    {
        string guid = AssetDatabase.FindAssets($"t:{nameof(InteractItemData)}").FirstOrDefault();
        if (string.IsNullOrEmpty(guid)) return new();
        var data = AssetDatabase.LoadAssetAtPath<InteractItemData>(AssetDatabase.GUIDToAssetPath(guid));
        return data == null
            ? new()
            : data.EditorRootPrefabs().Where(p => p != null).ToList();
    }

    private void ReplaceSelection()
    {
        GameObject prefab = popup.value;
        if (prefab == null) return;

        Undo.SetCurrentGroupName("Replace with prefab");
        int group = Undo.GetCurrentGroup();

        foreach (GameObject go in Selection.gameObjects.ToArray())
            ReplaceOne(go, prefab);

        Undo.CollapseUndoOperations(group);
    }

    private static void ReplaceOne(GameObject old, GameObject prefab)
    {
        if (old == null || prefab == null) return;
        if (PrefabUtility.IsPartOfPrefabInstance(old) && !PrefabUtility.IsAnyPrefabInstanceRoot(old))
        {
            Debug.LogError("Нельзя заменить вложенный объект префаб-инстанса.", old);
            return;
        }

        Transform t = old.transform;

        GameObject instance = t.parent != null
            ? (GameObject)PrefabUtility.InstantiatePrefab(prefab, t.parent)
            : (GameObject)PrefabUtility.InstantiatePrefab(prefab, old.scene);
        Undo.RegisterCreatedObjectUndo(instance, "Spawn prefab");

        instance.transform.SetPositionAndRotation(t.position, t.rotation);
        instance.transform.localScale = t.localScale;
        instance.transform.SetSiblingIndex(t.GetSiblingIndex());

        Undo.DestroyObjectImmediate(old);
        Selection.activeGameObject = instance;
    }
}
