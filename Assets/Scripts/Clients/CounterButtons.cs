using Game.Core;
using UnityEngine;

namespace Game.Clients
{
    /// <summary>
    /// Botones Oiga, Mire y Vea del puesto. "Vea" solo aparece con el cholado listo.
    /// </summary>
    public class CounterButtons
    {
        readonly GameObject _root;
        readonly GameObject _oiga;
        readonly GameObject _vea;

        public CounterButtons(GameObject root, GameObject oiga, GameObject vea)
        {
            _root = root;
            _oiga = oiga;
            _vea = vea;
        }

        public void Show()
        {
            if (_root != null) _root.SetActive(true);
            if (_oiga != null) _oiga.SetActive(true);
            Refresh();
        }

        public void Hide()
        {
            if (_root != null) _root.SetActive(false);
        }

        public void Refresh()
        {
            if (_vea == null || _root == null || !_root.activeSelf) return;

            var state = CholadoGameState.Instance;
            _vea.SetActive(state != null && state.IsCholadoReady());
        }
    }
}
