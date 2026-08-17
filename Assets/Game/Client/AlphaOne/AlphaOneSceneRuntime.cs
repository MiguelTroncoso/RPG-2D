using System;
using UnityEngine;

namespace Lumbre.Game.Client.AlphaOne
{
    [Serializable]
    public sealed class AlphaOneScenePortalDefinition
    {
        public string portalId;
        public string destinationScene;
        public string destinationSpawnId;
        public string label;
    }

    [DefaultExecutionOrder(-120)]
    public sealed class AlphaOneSceneRuntime : MonoBehaviour
    {
        public static AlphaOneSceneRuntime Active { get; private set; }
        public static string PendingSpawnId { get; set; }

        [SerializeField] private string sceneId = "World_Bastion";
        [SerializeField] private string displayName = "Bastión de Brasa";
        [SerializeField] private string climate = "Brasa";
        [SerializeField] private Vector2 worldSize = new Vector2(64f, 64f);
        [SerializeField] private Vector2 defaultSpawn = new Vector2(0f, 0f);
        [SerializeField] private AlphaOneScenePortalDefinition[] portals;

        public string SceneId => sceneId;
        public string DisplayName => displayName;
        public string Climate => climate;
        public Vector2 WorldSize => worldSize;
        public Vector2 DefaultSpawn => defaultSpawn;
        public AlphaOneScenePortalDefinition[] Portals => portals;

        public void Configure(string id, string label, string sceneClimate, Vector2 size,
            Vector2 spawn, AlphaOneScenePortalDefinition[] scenePortals)
        {
            sceneId = id ?? string.Empty;
            displayName = string.IsNullOrWhiteSpace(label) ? sceneId : label;
            climate = string.IsNullOrWhiteSpace(sceneClimate) ? "Neutral" : sceneClimate;
            worldSize = new Vector2(Mathf.Max(16f, size.x), Mathf.Max(16f, size.y));
            defaultSpawn = spawn;
            portals = scenePortals ?? Array.Empty<AlphaOneScenePortalDefinition>();
        }

        private void Awake()
        {
            Active = this;
            var session = AlphaOneSessionRuntime.Ensure();
            session.SetScene(sceneId, PendingSpawnId);
            PendingSpawnId = null;
        }

        private void OnDestroy()
        {
            if (Active == this)
            {
                Active = null;
            }
        }

        public bool TryGetPortal(string portalId, out AlphaOneScenePortalDefinition definition)
        {
            if (portals != null)
            {
                foreach (var portal in portals)
                {
                    if (portal != null && string.Equals(portal.portalId, portalId,
                            StringComparison.Ordinal))
                    {
                        definition = portal;
                        return true;
                    }
                }
            }

            definition = null;
            return false;
        }
    }
}
