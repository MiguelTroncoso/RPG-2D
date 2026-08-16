using Lumbre.Game.Client.Config;
using Lumbre.Game.Client.World;
using Lumbre.Game.Domain.Constants;
using UnityEngine;

namespace Lumbre.Game.Client.Combat
{
    public enum H11EnemyAiState
    {
        Idle = 0,
        Detect = 1,
        Follow = 2,
        Attack = 3,
        Return = 4,
        Dead = 5
    }

    public sealed class H11EnemyController : MonoBehaviour
    {
        [SerializeField] private H11EnemyDefinitionAsset definition;
        [SerializeField] private Transform target;
        [SerializeField] private H4CombatHealth health;
        [SerializeField] private H4BasicAttacker attacker;
        [SerializeField, Min(0.1f)] private float leashRange = 7f;

        private Rigidbody2D _body;
        private Vector2 _spawnPosition;
        private float _lastAttackTime = float.NegativeInfinity;

        public H11EnemyAiState State { get; private set; } = H11EnemyAiState.Idle;
        public H11EnemyDefinitionAsset Definition => definition;
        public H4CombatHealth Health => health;

        public void ResetForRespawn(Vector2 position)
        {
            transform.position = position;
            _spawnPosition = position;
            _lastAttackTime = float.NegativeInfinity;
            health?.RestoreToFull();
            GetComponent<H4CombatFeedback>()?.ResetForRespawn();
            GetComponent<H11EnemyEventBridge>()?.ResetForRespawn();
            State = H11EnemyAiState.Idle;
        }

        public void Configure(H11EnemyDefinitionAsset enemyDefinition, Transform player,
            H4CombatHealth combatHealth, H4BasicAttacker basicAttacker)
        {
            definition = enemyDefinition;
            target = player;
            health = combatHealth;
            attacker = basicAttacker;
        }

        private void Awake()
        {
            _body = GetComponent<Rigidbody2D>();
            health ??= GetComponent<H4CombatHealth>();
            attacker ??= GetComponent<H4BasicAttacker>();
            target ??= GameObject.FindWithTag("Player")?.transform;
            _spawnPosition = transform.position;
            State = H11EnemyAiState.Idle;
            if (health != null)
            {
                health.Died += HandleDeath;
            }
        }

        private void OnDestroy()
        {
            if (health != null)
            {
                health.Died -= HandleDeath;
            }
        }

        private void Update()
        {
            if (definition == null || health == null || !health.IsAlive)
            {
                State = H11EnemyAiState.Dead;
                return;
            }

            target ??= GameObject.FindWithTag("Player")?.transform;
            var distance = target == null
                ? float.PositiveInfinity
                : Vector2.Distance(transform.position, target.position);
            var fromSpawn = Vector2.Distance(transform.position, _spawnPosition);
            if (fromSpawn > leashRange)
            {
                State = H11EnemyAiState.Return;
            }
            else if (distance <= definition.attackRange)
            {
                State = H11EnemyAiState.Attack;
                TryAttack();
            }
            else if (distance <= definition.detectionRange)
            {
                State = H11EnemyAiState.Follow;
            }
            else
            {
                State = H11EnemyAiState.Idle;
            }
        }

        private void FixedUpdate()
        {
            if (_body == null || definition == null || State == H11EnemyAiState.Dead)
            {
                return;
            }

            Vector2 destination;
            if (State == H11EnemyAiState.Follow && target != null)
            {
                destination = target.position;
            }
            else if (State == H11EnemyAiState.Return)
            {
                destination = _spawnPosition;
            }
            else
            {
                return;
            }

            var direction = destination - _body.position;
            if (direction.sqrMagnitude > 0.01f)
            {
                _body.MovePosition(_body.position + direction.normalized
                    * definition.movementSpeed * Time.fixedDeltaTime);
            }
        }

        private void TryAttack()
        {
            if (target == null || attacker == null || Time.time < _lastAttackTime + definition.attackCooldown)
            {
                return;
            }

            var targetHealth = target.GetComponentInParent<H4CombatHealth>();
            if (targetHealth != null && targetHealth.IsTargetable)
            {
                var result = attacker.TryAttack(targetHealth, Time.time);
                if (result.Succeeded)
                {
                    _lastAttackTime = Time.time;
                    GetComponent<H4CombatFeedback>()?.PlayAttack();
                }
            }
        }

        private void HandleDeath()
        {
            State = H11EnemyAiState.Dead;
            if (_body != null)
            {
                _body.linearVelocity = Vector2.zero;
            }
        }

        private void OnDrawGizmosSelected()
        {
            var detection = definition != null ? definition.detectionRange : 4f;
            Gizmos.color = new Color(0.9f, 0.8f, 0.15f, 0.35f);
            Gizmos.DrawWireSphere(transform.position, detection);
        }
    }

}
