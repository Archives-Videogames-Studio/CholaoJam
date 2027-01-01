using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Game.Cholado;
using Game.Clients;

namespace Game.Core
{
    public class CholadoGameState : MonoBehaviour
    {
        public static CholadoGameState Instance { get; private set; }

        [Header("Cliente actual")]
        public ClientProfile currentClient;
        public int currentClientIndex = -1;

        class Progress
        {
            public int selected = 1;
            public int result = 1;
            public bool done;
        }

        readonly Dictionary<IngredientDefinition, Progress> _progress = new Dictionary<IngredientDefinition, Progress>();

        [Header("Roots visuales principales")]
        public GameObject cristoReyRoot;

        [Header("Visual del cholado")]
        public CholadoVisual choladoVisual;

        /// <summary>Está listo cuando tiene todo lo que pide la receta del cliente.</summary>
        public bool IsCholadoReady()
        {
            return currentClient != null && currentClient.recipe.All(entry => Has(entry.ingredient));
        }

        public int IdealLevel(IngredientDefinition ingredient) =>
            currentClient != null ? currentClient.IdealLevel(ingredient) : 1;

        public bool Has(IngredientDefinition ingredient) => ProgressOf(ingredient).done;
        public int SelectedLevel(IngredientDefinition ingredient) => ProgressOf(ingredient).selected;
        public int ResultLevel(IngredientDefinition ingredient) => ProgressOf(ingredient).result;

        public void SetSelection(IngredientDefinition ingredient, int level) =>
            ProgressOf(ingredient).selected = level;

        /// <summary>Guarda el resultado del minijuego y marca el ingrediente como puesto.</summary>
        public void SetResult(IngredientDefinition ingredient, int level)
        {
            var progress = ProgressOf(ingredient);
            progress.result = level;
            progress.done = true;
        }

        Progress ProgressOf(IngredientDefinition ingredient)
        {
            if (!_progress.TryGetValue(ingredient, out var progress))
                _progress[ingredient] = progress = new Progress();

            return progress;
        }

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        public void SetCurrentClient(ClientProfile profile, int index)
        {
            currentClient = profile;
            currentClientIndex = index;

            _progress.Clear();

            if (choladoVisual != null)
                choladoVisual.ClearAll();

            Debug.Log($"[STATE] Cliente actual: {profile.clientName}");
        }

        public SatisfactionLevel EvaluateCurrentCholado()
        {
            var attempts = currentClient == null
                ? new IngredientAttempt[0]
                : currentClient.recipe.Select(entry => new IngredientAttempt(
                    entry.level,
                    SelectedLevel(entry.ingredient),
                    ResultLevel(entry.ingredient))).ToArray();

            var level = CholadoEvaluator.Evaluate(attempts);

            Debug.Log($"[STATE] Satisfacción={level}");

            return level;
        }

        public string GetReactionLine(out SatisfactionLevel level)
        {
            level = EvaluateCurrentCholado();

            if (currentClient == null)
                return "…";

            string[] pool = null;

            switch (level)
            {
                case SatisfactionLevel.Perfect:
                    pool = currentClient.reactionPerfectLines;
                    break;
                case SatisfactionLevel.Ok:
                    pool = currentClient.reactionOkLines;
                    break;
                case SatisfactionLevel.Bad:
                    pool = currentClient.reactionBadLines;
                    break;
            }

            if (pool == null || pool.Length == 0)
                return "Gracias…";

            int idx = Random.Range(0, pool.Length);
            return pool[idx];
        }
    }
}
