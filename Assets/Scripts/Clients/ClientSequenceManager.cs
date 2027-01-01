using UnityEngine;
using UnityEngine.SceneManagement;
using Game.Cholado;
using Game.Core;
using Game.Dialogue;
using Game.Machines;

namespace Game.Clients
{
    /// <summary>
    /// Dirige la jornada: trae a cada cliente, atiende los botones del puesto
    /// y vuelve al mapa cuando no quedan más.
    /// </summary>
    public class ClientSequenceManager : MonoBehaviour
    {
        [Header("Clientes en orden (MVP)")]
        public ClientProfile[] clients;

        [Header("Prefabs y waypoints")]
        public ClientMover clientPrefab;
        public Transform[] waypoints;

        [Header("Padre para los clientes")]
        public Transform clientParent;

        [Header("UI")]
        public DialogueController dialogueController;
        public GameObject buttonsRoot;
        public GameObject oigaButton;
        public GameObject veaButton;

        [Header("Máquinas (MIRE)")]
        [SerializeField] private ChangeMachineButton machinesManager;

        [Header("Escena a la que volvemos cuando no hay más clientes")]
        public string mapSceneName = "Mapa";

        int _currentIndex = -1;
        ClientMover _currentClient;
        ClientMoodAnimator _currentClientAnimator;
        CounterButtons _buttons;
        bool _waitingReaction = false;
        bool _sequenceStarted = false;

        public ClientMoodAnimator CurrentMoodAnimator => _currentClientAnimator;

        CounterButtons Buttons => _buttons ??= new CounterButtons(buttonsRoot, oigaButton, veaButton);

        // Solo aseguramos la UI; la secuencia arranca con BeginSequence
        void Start() => Buttons.Hide();

        void Update() => Buttons.Refresh();

        /// <summary>
        /// Llamar una sola vez para arrancar la secuencia de clientes.
        /// </summary>
        public void BeginSequence()
        {
            if (_sequenceStarted) return;

            _sequenceStarted = true;
            SpawnNextClient();
        }

        // ---------- Llegada y salida ----------

        void SpawnNextClient()
        {
            _currentIndex++;

            if (_currentIndex >= clients.Length)
            {
                FinishDay();
                return;
            }

            var profile = clients[_currentIndex];

            if (CholadoGameState.Instance != null)
                CholadoGameState.Instance.SetCurrentClient(profile, _currentIndex);

            _currentClient = ClientSpawner.Spawn(clientPrefab, profile, waypoints, clientParent);
            _currentClientAnimator = _currentClient.GetComponent<ClientMoodAnimator>();
            SetMire(false);

            _currentClient.OnClientReachedCounter += HandleClientReachedCounter;
            _currentClient.OnClientFinished += HandleClientFinished;

            Debug.Log($"Spawn cliente: {profile.clientName}");
        }

        void HandleClientReachedCounter(ClientMover mover)
        {
            if (dialogueController == null) return;

            Buttons.Hide();
            dialogueController.OnDialogueFinished += HandleDialogueFinished;
            dialogueController.PlayDialogue(mover.profile);
        }

        void HandleDialogueFinished()
        {
            dialogueController.OnDialogueFinished -= HandleDialogueFinished;

            Buttons.Show();

            if (_currentClientAnimator != null)
                _currentClientAnimator.SetNeutral();
        }

        void HandleClientFinished(ClientMover mover)
        {
            mover.OnClientReachedCounter -= HandleClientReachedCounter;
            mover.OnClientFinished -= HandleClientFinished;

            _currentClient = null;
            _currentClientAnimator = null;

            SpawnNextClient();
        }

        void FinishDay()
        {
            Debug.Log("No hay más clientes en la secuencia (MVP completo).");

            if (dialogueController != null) dialogueController.Hide();
            Buttons.Hide();
            ClearCup();

            if (!string.IsNullOrEmpty(mapSceneName))
                SceneManager.LoadScene(mapSceneName, LoadSceneMode.Single);
            else
                Debug.LogWarning("[ClientSequenceManager] mapSceneName está vacío, no puedo cargar el mapa.");
        }

        // ---------- Botones ----------

        public void OnPressOiga()
        {
            if (dialogueController != null)
                dialogueController.ReplayLast();
        }

        public void OnPressMire()
        {
            if (_currentClient != null)
                SetMire(true);
        }

        public void OnPressVea()
        {
            if (_currentClient == null || dialogueController == null || _waitingReaction)
                return;

            var state = CholadoGameState.Instance;
            if (state == null || !state.IsCholadoReady())
            {
                Debug.Log("[VEA] Todavía no has preparado todo el cholado.");
                return;
            }

            Buttons.Hide();

            string line = state.GetReactionLine(out SatisfactionLevel level);
            Debug.Log($"[VEA] Satisfacción={level}, reacción='{line}'");

            StopMood();
            _currentClient.ShowReaction(level);
            dialogueController.Hide();

            if (string.IsNullOrEmpty(line))
            {
                _currentClient.AllowLeave();
                return;
            }

            _waitingReaction = true;
            dialogueController.OnDialogueFinished += HandleReactionFinished;
            dialogueController.PlayReaction(state.currentClient, line);
        }

        void HandleReactionFinished()
        {
            dialogueController.OnDialogueFinished -= HandleReactionFinished;
            _waitingReaction = false;

            // El cliente se lleva el cholado
            ClearCup();
            _currentClient.AllowLeave();
        }

        // ---------- Utilidades ----------

        void SetMire(bool active)
        {
            if (machinesManager != null)
                machinesManager.SetMireActive(active);
        }

        void StopMood()
        {
            if (machinesManager != null)
                machinesManager.SetMireActive(false);
            else if (_currentClientAnimator != null)
                _currentClientAnimator.DisableAnimation();
        }

        static void ClearCup()
        {
            var state = CholadoGameState.Instance;
            if (state != null && state.choladoVisual != null)
                state.choladoVisual.ClearAll();
        }
    }
}
