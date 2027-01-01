using Game.Cholado;
using UnityEngine;
using Game.Clients;
using Game.Core;

namespace Game.Machines
{
    public class ChangeMachineButton : MonoBehaviour
    {
        [Header("Máquinas en orden")]
        public GameObject[] machines;   // 0 = Hielo, 1 = Sirope, 2 = Fruta

        [Tooltip("Ingrediente de cada máquina, en el mismo orden.")]
        public IngredientDefinition[] ingredients;

        [Header("Índice actual")]
        public int index = 0;

        [Header("Refs")]
        [SerializeField] private ClientSequenceManager clientSequence;

        bool _mireActive = false;

        void Start()
        {
            UpdateActiveMachine();
        }

        // ---------- BOTÓN ARRIBA ----------
        public void UpMachine()
        {
            if (machines == null || machines.Length == 0) return;

            index++;
            if (index >= machines.Length)
                index = 0;

            UpdateActiveMachine();
            RefreshMoodIfNeeded();
        }

        // ---------- BOTÓN ABAJO ----------
        public void DownMachine()
        {
            if (machines == null || machines.Length == 0) return;

            index--;
            if (index < 0)
                index = machines.Length - 1;

            UpdateActiveMachine();
            RefreshMoodIfNeeded();
        }

        void UpdateActiveMachine()
        {
            if (machines == null) return;

            for (int i = 0; i < machines.Length; i++)
            {
                if (machines[i] != null)
                    machines[i].SetActive(i == index);
            }
        }

        // ======= MIRE! =======
        public void SetMireActive(bool active)
        {
            _mireActive = active;

            var mood = GetCurrentMoodAnimator();
            if (mood == null) return;

            if (active)
            {
                mood.EnableAnimation();
                RefreshMoodIfNeeded();
            }
            else
            {
                mood.SetNeutral();
                mood.DisableAnimation();
            }
        }

        void RefreshMoodIfNeeded()
        {
            if (!_mireActive) return;

            var mood  = GetCurrentMoodAnimator();
            var state = CholadoGameState.Instance;

            if (mood == null || state == null) return;

            var ingredient = CurrentIngredient;
            if (ingredient == null) return;

            int ideal = state.IdealLevel(ingredient);
            bool stars = (ideal == 2);

            Debug.Log($"[MIRE] idx={index}, ideal={ideal}, stars={stars}");

            if (stars) mood.SetStars();
            else       mood.SetNeutral();
        }

        ClientMoodAnimator GetCurrentMoodAnimator()
        {
            if (clientSequence == null)
            {
    #if UNITY_2023_1_OR_NEWER
                clientSequence = Object.FindFirstObjectByType<ClientSequenceManager>();
    #else
                clientSequence = FindObjectOfType<ClientSequenceManager>();
    #endif
            }

            return clientSequence != null ? clientSequence.CurrentMoodAnimator : null;
        }

        public int GetCurrentIndex() => index;

        public IngredientDefinition CurrentIngredient =>
            ingredients != null && index >= 0 && index < ingredients.Length ? ingredients[index] : null;
    }
}
