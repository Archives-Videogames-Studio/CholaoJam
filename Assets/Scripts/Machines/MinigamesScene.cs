using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using Game.Core;

namespace Game.Machines
{
    public class MinigamesScene : MonoBehaviour
    {
        [Header("Selección de máquina")]
        public ChangeMachineButton machines;   // MachinesManager con ChangeMachineButton

        [Header("Avisos UI")]
        public GameObject warningPanel;        // Panel (Image) del feedback
        public TextMeshProUGUI warningText;    // Texto dentro del panel
        public float warningDuration = 1.8f;

        Coroutine _warningRoutine;

        void Start()
        {
            // Asegurarte que arranque oculto
            if (warningPanel != null)
                warningPanel.SetActive(false);
            if (warningText != null)
                warningText.gameObject.SetActive(false);
        }

        // Este es el método que llama tu ÚNICO botón de "jugar minijuego"
        public void SceneLoad()
        {
            if (machines == null)
                return;

            var ingredient = machines.CurrentIngredient;
            if (ingredient == null)
                return;

            var state = CholadoGameState.Instance;

            if (state != null)
            {
                var required = ingredient.requires;
                if (required != null && !state.Has(required))
                {
                    ShowWarning($"Primero necesitas echarle {required.displayName} al cholao.");
                    return;
                }

                // No repetir el mismo ingrediente
                if (state.Has(ingredient))
                {
                    ShowWarning($"Ya le echaste {ingredient.displayName} al cholao de este cliente.");
                    return;
                }
            }

            // Si pasa todas las validaciones, SÍ carga el minijuego
            Action midAction = () =>
            {
                SceneManager.LoadScene(ingredient.minigameScene, LoadSceneMode.Additive);

                if (state != null && state.cristoReyRoot != null)
                {
                    state.cristoReyRoot.SetActive(false);
                }
            };

            if (ScreenCurtain.Instance != null)
                ScreenCurtain.Instance.RunTransition(midAction);
            else
                midAction();
        }

        // ======================
        //   AVISOS EN PANTALLA
        // ======================
        void ShowWarning(string msg)
        {
            Debug.Log("[MINIGAME] " + msg);

            if (warningText == null && warningPanel == null)
                return;

            if (_warningRoutine != null)
                StopCoroutine(_warningRoutine);

            _warningRoutine = StartCoroutine(WarningRoutine(msg));
        }

        IEnumerator WarningRoutine(string msg)
        {
            if (warningPanel != null)
                warningPanel.SetActive(true);

            if (warningText != null)
            {
                warningText.text = msg;
                warningText.gameObject.SetActive(true);
            }

            yield return new WaitForSeconds(warningDuration);

            if (warningText != null)
                warningText.gameObject.SetActive(false);
            if (warningPanel != null)
                warningPanel.SetActive(false);
        }
    }
}
