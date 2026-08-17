using Lumbre.Game.Client.World;
using UnityEngine;

namespace Lumbre.Game.Client.AlphaOne
{
    [DefaultExecutionOrder(-110)]
    public sealed class AlphaOneWorldCompositionRoot : MonoBehaviour
    {
        public static AlphaOneWorldCompositionRoot Active { get; private set; }

        [SerializeField] private AlphaOneContentCatalog catalog;
        [System.NonSerialized] private H11WorldRuntime worldRuntime;
        [System.NonSerialized] private AlphaOneSceneRuntime sceneRuntime;

        public AlphaOneContentCatalog Catalog => catalog;
        public H11WorldRuntime WorldRuntime => worldRuntime;
        public AlphaOneSceneRuntime SceneRuntime => sceneRuntime;

        public void Configure(AlphaOneContentCatalog contentCatalog)
        {
            catalog = contentCatalog;
        }

        private void Awake()
        {
            Active = this;
            sceneRuntime = FindFirstObjectByType<AlphaOneSceneRuntime>();
            worldRuntime = FindFirstObjectByType<H11WorldRuntime>();
            AlphaOneSessionRuntime.Ensure();

            if (worldRuntime != null && catalog != null)
            {
                worldRuntime.Configure(null, CombineMissions(), catalog.items);
                worldRuntime.ConfigureInventory(24, 25);
                worldRuntime.ConfigureStartingItems("weapon_ember_sword");
            }
        }

        private Lumbre.Game.Client.Config.H11MissionDefinitionAsset[] CombineMissions()
        {
            if (catalog == null)
            {
                return null;
            }

            var main = catalog.mainMissions ?? System.Array.Empty<Lumbre.Game.Client.Config.H11MissionDefinitionAsset>();
            var side = catalog.sideMissions ?? System.Array.Empty<Lumbre.Game.Client.Config.H11MissionDefinitionAsset>();
            var repeatable = catalog.repeatableMissions ?? System.Array.Empty<Lumbre.Game.Client.Config.H11MissionDefinitionAsset>();
            var all = new Lumbre.Game.Client.Config.H11MissionDefinitionAsset[main.Length + side.Length + repeatable.Length];
            main.CopyTo(all, 0);
            side.CopyTo(all, main.Length);
            repeatable.CopyTo(all, main.Length + side.Length);
            return all;
        }

        private void OnDestroy()
        {
            if (Active == this)
            {
                Active = null;
            }
        }
    }
}
