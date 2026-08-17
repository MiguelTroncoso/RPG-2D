using UnityEngine;

namespace Lumbre.Game.Client.AlphaOne
{
    public sealed class AlphaOneCheckpointActor : MonoBehaviour
    {
        [SerializeField] private string checkpointId = "Bastion:checkpoint";
        [System.NonSerialized] private bool activated;

        public void Configure(string id)
        {
            checkpointId = id ?? string.Empty;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (activated || other == null || !other.CompareTag("Player"))
            {
                return;
            }

            activated = true;
            var player = other.GetComponentInParent<AlphaOnePlayerController>();
            if (player != null)
            {
                player.RespawnPoint = transform;
            }

            var session = AlphaOneSessionRuntime.Ensure();
            session.SetScene(AlphaOneSceneRuntime.Active?.SceneId, checkpointId);
            session.Save();
        }
    }
}
