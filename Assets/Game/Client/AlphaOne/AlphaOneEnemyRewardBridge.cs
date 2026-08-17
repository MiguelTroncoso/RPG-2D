using Lumbre.Game.Client.Combat;
using Lumbre.Game.Client.Config;
using UnityEngine;

namespace Lumbre.Game.Client.AlphaOne
{
    /// <summary>
    /// Adapts the existing domain loot table to the Alpha 1.0 local save. The
    /// enemy definition and loot table are configuration; subscriptions and the
    /// one-shot guard are rebuilt at runtime.
    /// </summary>
    public sealed class AlphaOneEnemyRewardBridge : MonoBehaviour
    {
        [SerializeField] private H11LootTableAsset lootTable;
        [System.NonSerialized] private H11EnemyController enemy;
        [System.NonSerialized] private bool published;

        public void Configure(H11EnemyController controller, H11LootTableAsset loot)
        {
            enemy = controller;
            lootTable = loot;
        }

        private void Start()
        {
            enemy ??= GetComponent<H11EnemyController>();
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
            if (published || enemy == null)
            {
                return;
            }

            published = true;
            var session = AlphaOneSessionRuntime.Ensure();
            if (enemy.Definition != null)
            {
                session.AddExperience(enemy.Definition.experience);
            }

            if (lootTable != null)
            {
                foreach (var reward in lootTable.ToModel().Roll(0.1f))
                {
                    if (reward.ItemId == "gold")
                    {
                        session.AddGold(reward.Quantity);
                    }
                    else
                    {
                        session.TryAddItem(reward.ItemId, reward.Quantity);
                    }
                }
            }

            session.Save();
        }
    }
}
