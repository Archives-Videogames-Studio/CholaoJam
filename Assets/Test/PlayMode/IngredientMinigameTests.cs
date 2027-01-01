using System.Collections;
using Game.Core;
using Game.Minigames;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

/// <summary>
/// Juega una ronda de cada minijuego de ingrediente en su escena real.
/// </summary>
public class IngredientMinigameTests
{
    CholadoGameState state;

    [SetUp]
    public void SetUp()
    {
        state = new GameObject("State").AddComponent<CholadoGameState>();
    }

    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(state.gameObject);
    }

    [UnityTest]
    public IEnumerator Ice_SavesSelectionAndResult_ThenCloses()
    {
        yield return Open("Hielo");
        var game = Object.FindAnyObjectByType<IceMiniGameController>();
        game.feedbackDuration = 0.1f;

        game.OnSelectHigh();
        Assert.That(game.holdButton.activeSelf, Is.True);
        Assert.That(IceMiniGameController.MachineInputEnabled, Is.True);

        game.OnTouchHoldStart();
        yield return new WaitForSeconds(0.2f);
        game.OnTouchHoldEnd();
        yield return new WaitUntil(() => state.Has(game.ingredient));

        Assert.That(state.SelectedLevel(game.ingredient), Is.EqualTo(2));
        Assert.That(state.ResultLevel(game.ingredient), Is.EqualTo(0));
        Assert.That(game.feedbackSprite.sprite, Is.EqualTo(game.pailaSprite));
        yield return AssertClosed("Hielo");
    }

    [UnityTest]
    public IEnumerator Syrup_SavesSelectionAndResult_ThenCloses()
    {
        yield return Open("Sirope");
        var game = Object.FindAnyObjectByType<SiropeMiniGameController>();
        game.feedbackDuration = 0.1f;

        game.OnSelectLow();
        game.OnTouchHoldStart();
        game.OnTouchHoldEnd();

        Assert.That(state.Has(game.ingredient), Is.True);
        Assert.That(state.SelectedLevel(game.ingredient), Is.EqualTo(0));
        Assert.That(state.ResultLevel(game.ingredient), Is.EqualTo(0));
        Assert.That(game.feedbackSprite.sprite, Is.EqualTo(game.chimbaSprite));
        yield return AssertClosed("Sirope");
    }

    [UnityTest]
    public IEnumerator Fruit_SavesSelectionAndResult_ThenCloses()
    {
        yield return Open("Fruta");
        var game = Object.FindAnyObjectByType<FruitMiniGameController>();
        game.feedbackDuration = 0.1f;

        game.OnSelectMedium();
        Assert.That(game.cutButton.activeSelf, Is.True);
        game.barraCorte.position = game.rightLimit.position;
        game.TriggerCut();

        Assert.That(state.Has(game.ingredient), Is.True);
        Assert.That(state.SelectedLevel(game.ingredient), Is.EqualTo(1));
        Assert.That(state.ResultLevel(game.ingredient), Is.EqualTo(2));
        Assert.That(game.feedbackSprite.sprite, Is.EqualTo(game.meloSprite));
        yield return AssertClosed("Fruta");
    }

    static IEnumerator Open(string scene)
    {
        yield return SceneManager.LoadSceneAsync(scene, LoadSceneMode.Additive);
        yield return null;
    }

    static IEnumerator AssertClosed(string scene)
    {
        yield return new WaitForSeconds(1f);
        Assert.That(SceneManager.GetSceneByName(scene).isLoaded, Is.False);
    }
}
