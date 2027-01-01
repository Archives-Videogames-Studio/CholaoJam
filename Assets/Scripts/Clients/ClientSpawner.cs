using UnityEngine;

namespace Game.Clients
{
    /// <summary>
    /// Crea un cliente y lo deja listo para caminar al puesto.
    /// </summary>
    public static class ClientSpawner
    {
        public static ClientMover Spawn(ClientMover prefab, ClientProfile profile, Transform[] waypoints, Transform parent)
        {
            Vector3 position = waypoints != null && waypoints.Length > 0 ? waypoints[0].position : Vector3.zero;

            var client = Object.Instantiate(prefab, position, Quaternion.identity, parent);
            client.waypoints = waypoints;
            client.profile = profile;

            var sprite = client.GetComponentInChildren<SpriteRenderer>();
            if (sprite != null && profile.portrait != null)
                sprite.sprite = profile.portrait;

            var animator = client.GetComponent<Animator>();
            if (animator != null && profile.animatorOverride != null)
                animator.runtimeAnimatorController = profile.animatorOverride;

            // La animación queda apagada hasta que el jugador usa "Mire"
            var mood = client.GetComponent<ClientMoodAnimator>();
            if (mood != null)
            {
                mood.SetNeutral();
                mood.DisableAnimation();
            }
            else
            {
                Debug.LogWarning("[ClientSpawner] Cliente sin ClientMoodAnimator.");
            }

            return client;
        }
    }
}
