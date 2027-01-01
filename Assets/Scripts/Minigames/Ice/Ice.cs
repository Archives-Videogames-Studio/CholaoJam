using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Minigames
{
    public class Ice : MonoBehaviour
    {
        public ParticlesMaxScriptUpdate ps;

        private bool restando = false;
        private bool suamndo = false;

        public void OnRueda(InputAction.CallbackContext context)
        {
            if (context.performed)
                SetHeld(true);
            else if (context.canceled)
                SetHeld(false);
        }

        public void SetHeld(bool held)
        {
            if (!IceMiniGameController.MachineInputEnabled)
                return;

            suamndo = held;
            restando = !held;
        }

        void Update()
        {
            if (ps == null) return;

            if (restando)
            {
                if (ps.maxParticle > 0)
                {
                    ps.maxParticle -= 1;
                }
                else
                {
                    restando = false;
                }
            }

            if (suamndo)
            {
                if (ps.maxParticle < 100)
                {
                    ps.maxParticle += 1;
                }
                else
                {
                    suamndo = false;
                }
            }
        }
        public void ForceStopEmission()
        {
            suamndo = false;
            restando = false;

            if (ps != null)
                ps.maxParticle = 0;
        }
    }
}
