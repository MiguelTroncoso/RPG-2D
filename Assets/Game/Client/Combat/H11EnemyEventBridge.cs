using Lumbre.Game.Client.Config;
using Lumbre.Game.Client.World;
using UnityEngine;

namespace Lumbre.Game.Client.Combat
{
    public sealed class H11EnemyEventBridge : MonoBehaviour
    {
        [System.NonSerialized] private H11EnemyController enemy;
        [System.NonSerialized] private H11WorldRuntime worldRuntime;
        [SerializeField] private H11LootTableAsset lootTable;
        private bool _published;

        public void Configure(H11EnemyController controller, H11WorldRuntime runtime,
            H11LootTableAsset loot)
        {
            enemy = controller;
            worldRuntime = runtime;
            lootTable = loot;
        }

        public void ResetForRespawn()
        {
            _published = false;
        }

        private void Start()
        {
            enemy ??= GetComponent<H11EnemyController>();
            worldRuntime ??= FindFirstObjectByType<H11WorldRuntime>();
            if (enemy?.Health != null)
            {
                enemy.Health.Died += HandleDeath;
            }
        }

        private void OnDestroy()
        {
            if (enemy?.Health != null)
            {
                enemy.Health.Died -= HandleDeath;
            }
        }

        private void HandleDeath()
        {
            if (_published || enemy == null || worldRuntime == null)
            {
                return;
            }

            _published = true;
            worldRuntime.Publish(new Lumbre.Game.Domain.Events.CombatantDefeatedEvent(
                enemy.Definition != null ? enemy.Definition.combatantKind : Lumbre.Game.Domain.Events.CombatantKind.Lobo,
                gameObject.name,
                enemy.Definition != null ? enemy.Definition.experience : 0));
            worldRuntime.ApplyLoot(lootTable, "loot:" + gameObject.name, 0.1f);
        }
    }
}
