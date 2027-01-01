using UnityEngine;
using UnityEngine.InputSystem;

namespace Game.Minigames
{
    public class Guiro : MonoBehaviour
    {
        public GameObject rueda;
        public bool girar = false;

        void Update()
        {
            if (girar && rueda != null)
            {
                rueda.transform.Rotate(0, 0, 1);
            }
        }

        public void OnGiro(InputAction.CallbackContext context)
        {
            SetHeld(context.action.IsPressed());
        }

        public void SetHeld(bool held)
        {
            if (!IceMiniGameController.MachineInputEnabled)
            {
                girar = false;
                return;
            }

            girar = held;
        }

        public void ForceStop()
        {
            girar = false;
        }
    }
}
