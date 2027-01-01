using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Minigames
{
    public class SiropeMiniGameController : IngredientMinigame
    {
        [Header("Aguja / Medidor")]
        public Transform needle;
        public Transform meterBottomRef;
        public Transform meterTopRef;

        [Header("Zona verde (Target)")]
        public Transform zoneGreen;
        public Transform zoneBottomRef;
        public Transform zoneTopRef;

        [Header("UI táctil")]
        [Tooltip("Botón táctil de \"Mantener\"; se activa recién al elegir dificultad.")]
        public GameObject holdButton;

        [Header("Rangos de zona (0–1)")]
        public Vector2 lowRange  = new Vector2(0.15f, 0.35f);
        public Vector2 medRange  = new Vector2(0.40f, 0.60f);
        public Vector2 highRange = new Vector2(0.65f, 0.85f);

        [Header("Movimiento de la aguja")]
        [Tooltip("Velocidad de oscilación de la aguja mientras se mantiene ESPACIO.")]
        public float oscSpeed = 4f;

        [Header("Partículas de sirope (decoración)")]
        public ParticleSystem syrupParticles;

        [Header("Resultado")]
        [Range(0f, 1f)] public float valorAccion;
        [Tooltip("Nivel de dulzor calculado (0=Bajo,1=Medio,2=Alto).")]
        public int DULZOR = 1;

        [Header("Debug")]
        public NivelSeleccion currentLevel = NivelSeleccion.Medio;
        public bool canPlay;
        public bool hasStarted;
        public bool finished;

        float _phase = 0f;
        float _lastValue = 0f;
        Vector3 _zoneOriginalScale;

        protected override GameObject ActionButton => holdButton;

        void Awake()
        {
            if (zoneGreen != null)
                _zoneOriginalScale = zoneGreen.localScale;
        }

        void Start()
        {
            // 🔹 YA NO tocamos el selectionPanel aquí.
            //     Lo controla MinigameInstructionsController
            //     (lo deja oculto hasta que cierras el portapapeles).
            canPlay    = false;
            hasStarted = false;
            finished   = false;

            MoveNeedleTo(0f);
            UpdateZoneVisual(medRange);

            if (syrupParticles != null)
            {
                syrupParticles.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            }

            HideFeedback();
        }

        bool _touchHeld = false;

        void Update()
        {
            if (!canPlay || finished)
                return;

            var kb = Keyboard.current;

            if (!hasStarted)
            {
                if (kb != null && kb.spaceKey.wasPressedThisFrame)
                {
                    PressStart();
                }
                return;
            }

            bool held = _touchHeld || (kb != null && kb.spaceKey.isPressed);
            if (held)
            {
                _phase += oscSpeed * Time.deltaTime;
                float t = Mathf.Sin(_phase) * 0.5f + 0.5f;
                _lastValue = t;
                MoveNeedleTo(t);
            }

            if (kb != null && kb.spaceKey.wasReleasedThisFrame)
            {
                PressRelease();
            }
        }

        public void PressStart()
        {
            if (hasStarted) return;

            hasStarted = true;
            _phase = -Mathf.PI * 0.5f;
            MoveNeedleTo(0f);
            Debug.Log("[SIROPE] Minijuego iniciado.");
        }

        public void PressRelease()
        {
            if (!hasStarted || finished) return;

            finished    = true;
            canPlay     = false;
            valorAccion = _lastValue;
            DULZOR      = MinigameRules.LevelFromValue(valorAccion);

            Debug.Log($"[SIROPE] Fin → valor={valorAccion:F2}, DULZOR={DULZOR}");

            if (syrupParticles != null)
                syrupParticles.Play();

            CompleteRound(currentLevel, DULZOR);
        }

        public void OnTouchHoldStart()
        {
            _touchHeld = true;
            PressStart();
        }

        public void OnTouchHoldEnd()
        {
            _touchHeld = false;
            PressRelease();
        }

        protected override void PrepareRound(NivelSeleccion nivel)
        {
            Vector2 range = nivel == NivelSeleccion.Bajo  ? lowRange :
                            nivel == NivelSeleccion.Medio ? medRange : highRange;

            currentLevel = nivel;

            UpdateZoneVisual(range);

            canPlay    = true;
            hasStarted = false;
            finished   = false;
            _phase     = -Mathf.PI * 0.5f;
            _lastValue = 0f;

            MoveNeedleTo(0f);
        }

        void MoveNeedleTo(float t)
        {
            if (needle == null || meterBottomRef == null || meterTopRef == null)
                return;

            t = Mathf.Clamp01(t);

            Vector3 bottom = meterBottomRef.localPosition;
            Vector3 top    = meterTopRef.localPosition;

            Vector3 newLocal = Vector3.Lerp(bottom, top, t);
            newLocal.z = needle.localPosition.z;

            needle.localPosition = newLocal;
        }

        void UpdateZoneVisual(Vector2 range)
        {
            if (zoneGreen == null || zoneBottomRef == null || zoneTopRef == null)
                return;

            float min = Mathf.Clamp01(range.x);
            float max = Mathf.Clamp01(range.y);

            Vector3 bottom = zoneBottomRef.localPosition;
            Vector3 top    = zoneTopRef.localPosition;

            float centerT   = (min + max) * 0.5f;
            Vector3 center  = Vector3.Lerp(bottom, top, centerT);
            center.z        = zoneGreen.localPosition.z;

            zoneGreen.localPosition = center;
            zoneGreen.localScale    = _zoneOriginalScale;
        }
    }
}
