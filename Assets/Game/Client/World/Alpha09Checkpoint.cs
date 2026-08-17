using UnityEngine;

namespace Lumbre.Game.Client.World
{
    public sealed class Alpha09Checkpoint : MonoBehaviour
    {
        [SerializeField] private string checkpointId;
        [System.NonSerialized] private Alpha09WorldRuntime runtime;

        public string CheckpointId => checkpointId;

        public void Configure(string id, Alpha09WorldRuntime worldRuntime)
        {
            checkpointId = id ?? string.Empty;
            runtime = worldRuntime;
        }

        private void Awake()
        {
            runtime ??= FindFirstObjectByType<Alpha09WorldRuntime>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other != null && other.CompareTag("Player"))
            {
                runtime?.RegisterCheckpoint(checkpointId);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.75f, 0.2f, 0.8f);
            Gizmos.DrawWireSphere(transform.position, 0.45f);
        }
    }
}
