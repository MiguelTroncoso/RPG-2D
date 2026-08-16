using Lumbre.Game.Domain.Events;
using UnityEngine;

namespace Lumbre.Game.Client.Config
{
    [CreateAssetMenu(menuName = "Lumbre/Enemy Definition", fileName = "Enemy_")]
    public sealed class H11EnemyDefinitionAsset : ScriptableObject
    {
        public string enemyId = "enemy";
        public string displayName = "Enemigo";
        public CombatantKind combatantKind = CombatantKind.Lobo;
        public int maxHealth = 50;
        public int damage = 8;
        public float movementSpeed = 1f;
        public float detectionRange = 4f;
        public float attackRange = 1.1f;
        public float attackCooldown = 1.2f;
        public int experience = 10;
        public H11LootTableAsset lootTable;
    }
}
