using System.Linq;
using Game.Cholado;
using Game.Clients;
using NUnit.Framework;
using UnityEditor;

/// <summary>Comprueba que los datos de ingredientes y clientes estén completos.</summary>
public class IngredientDataTests
{
    static T[] Assets<T>() where T : UnityEngine.Object =>
        AssetDatabase.FindAssets($"t:{typeof(T).Name}")
            .Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)))
            .ToArray();

    [Test]
    public void Ingredients_HaveNameAndSceneInBuild()
    {
        var scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => System.IO.Path.GetFileNameWithoutExtension(s.path))
            .ToArray();

        Assert.That(Assets<IngredientDefinition>(), Is.Not.Empty);

        foreach (var ingredient in Assets<IngredientDefinition>())
        {
            Assert.That(ingredient.displayName, Is.Not.Empty, ingredient.name);
            Assert.That(scenes, Does.Contain(ingredient.minigameScene), ingredient.name);
        }
    }

    [Test]
    public void Clients_HaveRecipeWithoutGapsOrDuplicates()
    {
        foreach (var client in Assets<ClientProfile>())
        {
            var ingredients = client.recipe.Select(entry => entry.ingredient).ToArray();

            Assert.That(ingredients, Is.Not.Empty, client.name);
            Assert.That(ingredients, Has.None.Null, client.name);
            Assert.That(ingredients, Is.Unique, client.name);
        }
    }
}
