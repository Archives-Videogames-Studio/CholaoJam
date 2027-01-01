using System.Collections;
using System.Linq;
using Game.Clients;
using Game.Core;
using Game.Machines;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

/// <summary>
/// Atiende a todos los clientes de CristoRey: pedido, Oiga, Mire, Vea,
/// reacción, salida y salto al mapa.
/// </summary>
public class ClientSequenceTests
{
    [SetUp]
    public void SetUp() => Time.timeScale = 20f;

    [UnityTearDown]
    public IEnumerator TearDown()
    {
        Time.timeScale = 1f;

        SceneManager.SetActiveScene(SceneManager.CreateScene("Empty"));

        for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
        {
            var scene = SceneManager.GetSceneAt(i);
            if (scene.name == "Map" || scene.name == "CristoRey")
                yield return SceneManager.UnloadSceneAsync(scene);
        }

        if (CholadoGameState.Instance != null) Object.Destroy(CholadoGameState.Instance.gameObject);
        if (ScreenCurtain.Instance != null) Object.Destroy(ScreenCurtain.Instance.gameObject);
        yield return null;
    }

    [UnityTest]
    public IEnumerator ServesEveryClient_ThenGoesToTheMap()
    {
        yield return SceneManager.LoadSceneAsync("CristoRey");
        yield return null;

        var sequence = Object.FindObjectsByType<ClientSequenceManager>(FindObjectsInactive.Include)[0];
        var machines = Object.FindObjectsByType<ChangeMachineButton>(FindObjectsInactive.Include)[0];
        var dialogue = sequence.dialogueController;
        var state = CholadoGameState.Instance;

        Assert.That(sequence.buttonsRoot.activeSelf, Is.False);
        sequence.BeginSequence();

        for (int i = 0; i < sequence.clients.Length; i++)
        {
            var profile = sequence.clients[i];
            yield return WaitFor(() => sequence.buttonsRoot.activeSelf, $"pedido de {profile.name}");

            var client = Object.FindObjectsByType<ClientMover>(FindObjectsInactive.Include)
                .Single(c => c.profile == profile);
            var sprite = client.GetComponentInChildren<SpriteRenderer>();
            var animator = client.GetComponent<Animator>();

            Assert.That(state.currentClient, Is.EqualTo(profile));
            Assert.That(sprite.sprite, Is.EqualTo(profile.portrait));
            Assert.That(animator.enabled, Is.False);
            Assert.That(animator.runtimeAnimatorController, Is.EqualTo(profile.animatorOverride));
            Assert.That(sequence.oigaButton.activeSelf, Is.True);
            Assert.That(sequence.veaButton.activeSelf, Is.False);

            // Vea sin el cholado listo no hace nada
            sequence.OnPressVea();
            Assert.That(sequence.buttonsRoot.activeSelf, Is.True);

            sequence.OnPressOiga();
            Assert.That(dialogue.IsRunning, Is.True);
            yield return WaitFor(() => !dialogue.IsRunning, "repetir el pedido");

            sequence.OnPressMire();
            Assert.That(animator.enabled, Is.True);

            // el cliente 0 queda perfecto, el 1 mal y el 2 ok
            foreach (var ingredient in machines.ingredients)
            {
                int ideal = state.IdealLevel(ingredient);
                int other = ideal == 0 ? 1 : ideal - 1; // nivel contiguo
                state.SetSelection(ingredient, i == 1 ? other : ideal);
                state.SetResult(ingredient, i == 0 ? ideal : other);
            }
            yield return null;
            Assert.That(sequence.veaButton.activeSelf, Is.True);

            sequence.OnPressVea();

            var face = i == 0 ? profile.reactionChimba : i == 1 ? profile.reactionPaila : profile.reactionMelo;
            var lines = i == 0 ? profile.reactionPerfectLines : i == 1 ? profile.reactionBadLines : profile.reactionOkLines;
            Assert.That(sprite.sprite, Is.EqualTo(face));
            Assert.That(lines, Does.Contain(dialogue.dialogueText.text));
            Assert.That(animator.enabled, Is.False);
            Assert.That(sequence.buttonsRoot.activeSelf, Is.False);

            yield return WaitFor(() => client == null, $"salida de {profile.name}");
        }

        yield return WaitFor(() => SceneManager.GetActiveScene().name == "Map", "cargar el mapa");
    }

    static IEnumerator WaitFor(System.Func<bool> condition, string what)
    {
        float limit = Time.realtimeSinceStartup + 30f;

        while (!condition())
        {
            Assert.That(Time.realtimeSinceStartup, Is.LessThan(limit), $"Nunca ocurrió: {what}");
            yield return null;
        }
    }
}
