using System.Collections;
using Game.Cholado;
using Game.Core;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Game.Minigames
{
    /// <summary>
    /// Flujo común de un minijuego de ingrediente: elegir nivel, jugar,
    /// guardar el resultado, mostrar el feedback y volver al puesto.
    /// Cada minijuego solo define su mecánica y qué ingrediente guarda.
    /// </summary>
    public abstract class IngredientMinigame : MonoBehaviour
    {
        [Header("Ingrediente")]
        public IngredientDefinition ingredient;

        [Header("UI Selección")]
        public GameObject selectionPanel;

        [Header("Feedback (texto opcional)")]
        [Tooltip("Texto que muestra 'Chimba! / Melo! / Paila!' (puede dejarse vacío si solo usas sprites).")]
        public TextMeshProUGUI feedbackText;
        [Tooltip("Tiempo que se muestra el feedback antes de volver a CristoRey.")]
        public float feedbackDuration = 1.5f;

        [Header("Feedback visual (sprites)")]
        [Tooltip("SpriteRenderer donde se pintará CHIMBA / MELO / PAILA.")]
        public SpriteRenderer feedbackSprite;
        public Sprite chimbaSprite;
        public Sprite meloSprite;
        public Sprite pailaSprite;

        /// <summary>Botón táctil que se activa al elegir dificultad.</summary>
        protected abstract GameObject ActionButton { get; }

        /// <summary>Prepara la mecánica para el nivel elegido.</summary>
        protected abstract void PrepareRound(NivelSeleccion level);

        public void OnSelectLow()    => SelectLevel(NivelSeleccion.Bajo);
        public void OnSelectMedium() => SelectLevel(NivelSeleccion.Medio);
        public void OnSelectHigh()   => SelectLevel(NivelSeleccion.Alto);

        protected void HideFeedback()
        {
            if (feedbackText != null)
                feedbackText.gameObject.SetActive(false);

            if (feedbackSprite != null)
                feedbackSprite.gameObject.SetActive(false);
        }

        void SelectLevel(NivelSeleccion level)
        {
            if (selectionPanel != null)
                selectionPanel.SetActive(false);

            if (ActionButton != null)
                ActionButton.SetActive(true);

            PrepareRound(level);

            var state = CholadoGameState.Instance;
            if (state != null)
                state.SetSelection(ingredient, (int)level);

            Debug.Log($"[{name}] Dificultad {level}");
        }

        /// <param name="chosenLevel">Nivel elegido, por si no hay estado global.</param>
        protected void CompleteRound(NivelSeleccion chosenLevel, int result)
        {
            var state = CholadoGameState.Instance;
            int selected = (int)chosenLevel;

            if (state != null)
            {
                selected = state.SelectedLevel(ingredient);
                state.SetResult(ingredient, result);

                if (state.choladoVisual != null)
                    state.choladoVisual.RefreshFromState();
            }

            Debug.Log($"[{name}] Elegido={selected}, resultado={result}");

            ShowFeedback(MinigameRules.Feedback(selected, result));
            StartCoroutine(FinishAfterDelay());
        }

        void ShowFeedback(FeedbackType type)
        {
            if (feedbackText != null)
            {
                feedbackText.text = MinigameRules.FeedbackText(type);
                feedbackText.gameObject.SetActive(true);
            }

            if (feedbackSprite != null)
            {
                feedbackSprite.sprite =
                    type == FeedbackType.Chimba ? chimbaSprite :
                    type == FeedbackType.Melo   ? meloSprite : pailaSprite;

                feedbackSprite.gameObject.SetActive(true);
            }
        }

        IEnumerator FinishAfterDelay()
        {
            yield return new WaitForSeconds(feedbackDuration);

            var state = CholadoGameState.Instance;

            System.Action midAction = () =>
            {
                if (state != null && state.cristoReyRoot != null)
                    state.cristoReyRoot.SetActive(true);

                SceneManager.UnloadSceneAsync(gameObject.scene);
            };

            if (ScreenCurtain.Instance != null)
                ScreenCurtain.Instance.RunTransition(midAction);
            else
                midAction();
        }
    }
}
