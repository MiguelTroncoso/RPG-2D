using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lumbre.Game.Client.AlphaOne
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class AlphaOnePortal : MonoBehaviour
    {
        [SerializeField] private string portalId = "exit";
        [SerializeField] private string destinationScene = "World_Forest";
        [SerializeField] private string destinationSpawnId = "PlayerSpawn_FromPrevious";
        [SerializeField] private string destinationLabel = "Bosque Inicial";
        [System.NonSerialized] private bool travelStarted;

        public string DestinationScene => destinationScene;
        public string DestinationLabel => destinationLabel;

        public void Configure(string id, string sceneName, string spawnId, string label)
        {
            portalId = id ?? string.Empty;
            destinationScene = sceneName ?? string.Empty;
            destinationSpawnId = spawnId ?? string.Empty;
            destinationLabel = string.IsNullOrWhiteSpace(label) ? sceneName : label;
        }

        private void Awake()
        {
            var collider = GetComponent<Collider2D>();
            collider.isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other != null && other.CompareTag("Player"))
            {
                TryTravel();
            }
        }

        public void TryTravel()
        {
            if (travelStarted || string.IsNullOrWhiteSpace(destinationScene))
            {
                return;
            }

            travelStarted = true;
            AlphaOneSceneRuntime.PendingSpawnId = destinationSpawnId;
            AlphaOneSessionRuntime.Ensure().SetScene(destinationScene, destinationSpawnId);
            AlphaOneSessionRuntime.Ensure().Save();
            SceneManager.LoadSceneAsync(destinationScene, LoadSceneMode.Single);
        }
    }
}
