using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Minigames
{
    public class FruitMiniGameController : IngredientMinigame
    {
        [Header("Referencias de juego")]
        public Transform barraCorte;
        public Transform leftLimit;
        public Transform rightLimit;
        public FruitCutBarMover barMover;

        [Header("UI táctil")]
        [Tooltip("Botón táctil de \"Cortar\"; se activa recién al elegir dificultad.")]
        public GameObject cutButton;

        [Header("Línea ideal de corte")]
        public Transform idealLine;

        [Header("Resultado (debug)")]
        [Range(0f, 1f)] public float valorAccion;
        public int nivelFinal;
        public int FRUTA;
        public NivelSeleccion seleccionInicial;

        bool _hasCut = false;
        bool _canCut = false;
        bool _finished = false;

        float _idealBaseY;
        float _idealBaseZ;

        protected override GameObject ActionButton => cutButton;

        void Start()
        {
            // if (selectionPanel != null)
            //     selectionPanel.SetActive(true);

            if (barMover != null)
                barMover.enabled = false;

            if (idealLine != null)
            {
                _idealBaseY = idealLine.position.y;
                _idealBaseZ = idealLine.position.z;
                idealLine.gameObject.SetActive(false);
            }

            HideFeedback();

            _hasCut   = false;
            _canCut   = false;
            _finished = false;
        }

        void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.spaceKey.wasPressedThisFrame)
            {
                TriggerCut();
            }
        }

        public void TriggerCut()
        {
            if (_finished || !_canCut || _hasCut)
                return;

            _hasCut = true;
            ProcesarCorte();
        }

        protected override void PrepareRound(NivelSeleccion nivel)
        {
            seleccionInicial = nivel;

            if (idealLine != null && leftLimit != null && rightLimit != null)
            {
                float t;
                switch (nivel)
                {
                    case NivelSeleccion.Bajo:  t = 0.25f; break;
                    case NivelSeleccion.Medio: t = 0.50f; break;
                    case NivelSeleccion.Alto:  t = 0.75f; break;
                    default:                   t = 0.50f; break;
                }

                Vector3 pos = Vector3.Lerp(leftLimit.position, rightLimit.position, t);
                pos.y = _idealBaseY;
                pos.z = _idealBaseZ;
                idealLine.position = pos;
                idealLine.gameObject.SetActive(true);
            }

            if (barMover != null)
                barMover.enabled = true;

            _canCut   = true;
            _hasCut   = false;
            _finished = false;
        }

        void ProcesarCorte()
        {
            if (!barraCorte || !leftLimit || !rightLimit)
            {
                Debug.LogWarning("[FRUTA] Faltan referencias en FruitMiniGameController.");
                return;
            }

            if (barMover != null)
                barMover.enabled = false;

            float minX = leftLimit.position.x;
            float maxX = rightLimit.position.x;
            float cutX = Mathf.Clamp(barraCorte.position.x, minX, maxX);

            valorAccion = Mathf.InverseLerp(minX, maxX, cutX);

            nivelFinal = MinigameRules.LevelFromValue(valorAccion);
            FRUTA      = nivelFinal;

            _finished = true;
            CompleteRound(seleccionInicial, nivelFinal);
        }
    }
}
