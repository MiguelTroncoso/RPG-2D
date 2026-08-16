using Lumbre.Game.Client.World;
using Lumbre.Game.Domain.Events;
using UnityEngine;

namespace Lumbre.Game.Client.World
{
    public sealed class H11ZoneTrigger : MonoBehaviour
    {
        [SerializeField] private string zoneId;
        [SerializeField] private H11WorldRuntime worldRuntime;
        private bool _visited;

        public string ZoneId => zoneId;

        public void Configure(string id, H11WorldRuntime runtime)
        {
            zoneId = id ?? string.Empty;
            worldRuntime = runtime;
        }

        private void Awake()
        {
            worldRuntime ??= FindFirstObjectByType<H11WorldRuntime>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_visited || other == null || !other.CompareTag("Player") || worldRuntime == null)
            {
                return;
            }

            _visited = true;
            worldRuntime.Publish(new ZoneVisitedEvent(zoneId, zoneId + ":" + other.gameObject.GetInstanceID()));
            FindFirstObjectByType<Alpha09WorldRuntime>()?.EnterZone(zoneId);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.25f, 0.85f, 0.95f, 0.25f);
            var collider = GetComponent<BoxCollider2D>();
            if (collider != null)
            {
                Gizmos.DrawCube(transform.position + (Vector3)collider.offset, collider.size);
            }
        }
    }
}
