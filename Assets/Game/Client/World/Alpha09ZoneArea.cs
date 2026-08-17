using UnityEngine;

namespace Lumbre.Game.Client.World
{
    public sealed class Alpha09ZoneArea : MonoBehaviour
    {
        [SerializeField] private string zoneId;
        [SerializeField] private string climate = "Brasa";
        [System.NonSerialized] private Alpha09WorldRuntime runtime;

        public string ZoneId => zoneId;
        public string Climate => climate;

        public void Configure(string id, string zoneClimate, Alpha09WorldRuntime worldRuntime)
        {
            zoneId = id ?? string.Empty;
            climate = string.IsNullOrWhiteSpace(zoneClimate) ? "Brasa" : zoneClimate;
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
                runtime?.EnterZone(zoneId, climate);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.35f, 0.95f, 0.75f, 0.45f);
            var collider = GetComponent<BoxCollider2D>();
            if (collider != null)
            {
                Gizmos.DrawWireCube(transform.position + (Vector3)collider.offset, collider.size);
            }
        }
    }
}
