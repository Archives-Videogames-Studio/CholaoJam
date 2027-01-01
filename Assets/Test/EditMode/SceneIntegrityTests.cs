using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Abre cada escena y prefab del juego y comprueba que no haya scripts perdidos
/// ni eventos (botones, triggers) que apunten a un objeto o método inexistente.
/// Sirve de red de seguridad al mover o renombrar código.
/// </summary>
public class SceneIntegrityTests
{
    static IEnumerable<string> ScenePaths() =>
        AssetDatabase.FindAssets("t:Scene", new[] { "Assets/Scenes" }).Select(AssetDatabase.GUIDToAssetPath);

    [TestCaseSource(nameof(ScenePaths))]
    public void Scene_HasNoBrokenReferences(string path)
    {
        var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        var problems = new List<string>();

        foreach (var root in scene.GetRootGameObjects())
            Inspect(root, problems);

        Assert.That(problems, Is.Empty, string.Join("\n", problems));
    }

    [Test]
    public void Prefabs_HaveNoBrokenReferences()
    {
        var problems = new List<string>();

        foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets/Prefabs" }))
            Inspect(AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid)), problems);

        Assert.That(problems, Is.Empty, string.Join("\n", problems));
    }

    static void Inspect(GameObject root, List<string> problems)
    {
        foreach (var transform in root.GetComponentsInChildren<Transform>(true))
        {
            var go = transform.gameObject;
            if (GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(go) > 0)
                problems.Add($"Script perdido en '{go.name}'");

            foreach (var component in go.GetComponents<MonoBehaviour>())
                if (component != null)
                    InspectEvents(component, problems);
        }
    }

    static void InspectEvents(MonoBehaviour component, List<string> problems)
    {
        var property = new SerializedObject(component).GetIterator();

        while (property.Next(true))
        {
            if (property.name != "m_Calls" || !property.isArray) continue;

            for (int i = 0; i < property.arraySize; i++)
            {
                var call = property.GetArrayElementAtIndex(i);
                var target = call.FindPropertyRelative("m_Target")?.objectReferenceValue;
                var method = call.FindPropertyRelative("m_MethodName")?.stringValue;
                var where = $"'{component.name}' ({component.GetType().Name}) -> {method}";

                if (target == null)
                    problems.Add($"Evento sin objetivo en {where}");
                else if (!target.GetType()
                             .GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                             .Any(m => m.Name == method))
                    problems.Add($"Método inexistente en {where}");
            }
        }
    }
}
