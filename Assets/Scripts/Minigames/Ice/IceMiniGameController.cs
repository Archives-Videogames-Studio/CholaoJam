using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Minigames
{
    public class IceMiniGameController : IngredientMinigame
    {
        public static bool MachineInputEnabled { get; private set; } = false;

        [Header("Barra de Hielo")]
        public IceFillBar fillBar;

        [Header("Target / Objetivo")]
        public Transform targetMark;
        public Transform targetBottomRef;
        public Transform targetTopRef;

        [Tooltip("Porcentaje ideal para dificultad Baja (0–1).")]
        public float targetLow  = 0.30f;
        [Tooltip("Porcentaje ideal para dificultad Media (0–1).")]
        public float targetMed  = 0.55f;
        [Tooltip("Porcentaje ideal para dificultad Alta (0–1).")]
        public float targetHigh = 0.80f;

        [Header("UI táctil")]
        [Tooltip("Botón táctil de \"Mantener\"; se activa recién al elegir dificultad.")]
        public GameObject holdButton;

        [Header("Velocidad de llenado por dificultad (por segundo)")]
        public float fillPerSecondLow    = 0.18f;
        public float fillPerSecondMedium = 0.25f;
        public float fillPerSecondHigh   = 0.32f;

        [Header("Extra al soltar espacio (progresivo)")]
        [Tooltip("Cantidad adicional de llenado al soltar ESPACIO (0–1).")]
        public float extraFillOnRelease = 0.07f;
        [Tooltip("Duración en segundos del extra progresivo.")]
        public float extraFillDuration = 0.25f;

        [Header("Referencias máquina (rueda + partículas)")]
        public Guiro guiro;
        public Ice ice;

        [Header("Debug")]
        public NivelSeleccion currentLevel;
        public float currentFillPerSecond;
        public bool canPlay;

        bool _hasStarted = false;
        bool _finished   = false;

        bool  _addingExtra      = false;
        float _extraTime        = 0f;
        float _extraStartFill   = 0f;
        float _extraTargetFill  = 0f;

        bool _touchHeld = false;

        protected override GameObject ActionButton => holdButton;

        void Start()
        {
            SetMachineInput(false);

            // if (selectionPanel != null)
            //     selectionPanel.SetActive(true);

            if (fillBar != null)
                fillBar.SetFill(0f);

            HideFeedback();

            canPlay        = false;
            currentLevel   = NivelSeleccion.Medio;
            currentFillPerSecond = 0f;
            _hasStarted    = false;
            _finished      = false;

            UpdateTargetPosition(targetMed);
        }

        void OnDestroy()
        {
            SetMachineInput(false);
        }

        void Update()
        {
            if (!canPlay || fillBar == null)
                return;

            if (_addingExtra)
            {
                _extraTime += Time.deltaTime;
                float t = Mathf.Clamp01(_extraTime / extraFillDuration);
                float newFill = Mathf.Lerp(_extraStartFill, _extraTargetFill, t);
                fillBar.SetFill(newFill);

                if (t >= 1f)
                {
                    _addingExtra = false;
                    _finished    = true;
                    canPlay      = false;

                    Debug.Log($"[HIELO] Minijuego terminado (extra completado). Llenado final = {fillBar.fill:F2}");

                    CompleteRound(currentLevel, MinigameRules.LevelFromValue(fillBar.fill));
                }

                return;
            }

            if (_finished)
                return;

            var kb = Keyboard.current;

            if (!_hasStarted && kb != null && kb.spaceKey.wasPressedThisFrame)
            {
                PressStart();
            }

            if (_hasStarted && !_finished)
            {
                bool held = _touchHeld || (kb != null && kb.spaceKey.isPressed);
                if (held)
                {
                    float delta = currentFillPerSecond * Time.deltaTime;
                    fillBar.AddFill(delta);
                }

                if (kb != null && kb.spaceKey.wasReleasedThisFrame)
                {
                    PressRelease();
                }
            }
        }

        public void PressStart()
        {
            if (_hasStarted) return;

            _hasStarted = true;
            Debug.Log("[HIELO] Minijuego iniciado.");
        }

        public void PressRelease()
        {
            if (!_hasStarted || _finished) return;

            SetMachineInput(false);
            if (guiro != null) guiro.ForceStop();
            if (ice   != null) ice.ForceStopEmission();

            _addingExtra     = true;
            _extraTime       = 0f;
            _extraStartFill  = fillBar.fill;
            _extraTargetFill = Mathf.Clamp01(fillBar.fill + extraFillOnRelease);

            Debug.Log($"[HIELO] Soltado, iniciando extra. De {_extraStartFill:F2} a {_extraTargetFill:F2}");
        }

        public void OnTouchHoldStart()
        {
            _touchHeld = true;
            PressStart();

            if (guiro != null) guiro.SetHeld(true);
            if (ice   != null) ice.SetHeld(true);
        }

        public void OnTouchHoldEnd()
        {
            _touchHeld = false;
            PressRelease();
        }

        protected override void PrepareRound(NivelSeleccion level)
        {
            currentLevel = level;

            switch (level)
            {
                case NivelSeleccion.Bajo:
                    currentFillPerSecond = fillPerSecondLow;
                    UpdateTargetPosition(targetLow);
                    break;
                case NivelSeleccion.Medio:
                    currentFillPerSecond = fillPerSecondMedium;
                    UpdateTargetPosition(targetMed);
                    break;
                case NivelSeleccion.Alto:
                    currentFillPerSecond = fillPerSecondHigh;
                    UpdateTargetPosition(targetHigh);
                    break;
            }

            if (fillBar != null)
                fillBar.SetFill(0f);

            canPlay      = true;
            _hasStarted  = false;
            _finished    = false;
            _addingExtra = false;

            SetMachineInput(true);
        }

        void UpdateTargetPosition(float porcentaje)
        {
            if (targetMark == null || targetBottomRef == null || targetTopRef == null)
                return;

            float t = Mathf.Clamp01(porcentaje);

            Vector3 bottom = targetBottomRef.localPosition;
            Vector3 top    = targetTopRef.localPosition;

            Vector3 newPos = Vector3.Lerp(bottom, top, t);
            newPos.z = targetMark.localPosition.z;

            targetMark.localPosition = newPos;
        }

        void SetMachineInput(bool enabled)
        {
            MachineInputEnabled = enabled;
        }
    }
}
