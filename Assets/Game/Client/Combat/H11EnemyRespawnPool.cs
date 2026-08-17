using System.Collections.Generic;
using Lumbre.Game.Domain.Constants;
using UnityEngine;

namespace Lumbre.Game.Client.Combat
{
    public sealed class H11EnemyRespawnPool : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] private float respawnSeconds = ProjectConstants.H11EnemyRespawnSeconds;
        [SerializeField, Min(1)] private int maxAlive = 3;
        [System.NonSerialized] private H11EnemyController[] members;

        private readonly Dictionary<H11EnemyController, float> _deadSince =
            new Dictionary<H11EnemyController, float>();

        public float RespawnSeconds => respawnSeconds;
        public int MaxAlive => maxAlive;
        public IReadOnlyList<H11EnemyController> Members
        {
            get
            {
                ResolveMembers();
                return members;
            }
        }

        public void Configure(float delay, int aliveLimit, H11EnemyController[] controllers)
        {
            respawnSeconds = Mathf.Max(0.1f, delay);
            maxAlive = Mathf.Max(1, aliveLimit);
            members = controllers ?? new H11EnemyController[0];
            _deadSince.Clear();
        }

        private void Awake()
        {
            ResolveMembers();
        }

        private void ResolveMembers()
        {
            if (members == null || members.Length == 0)
            {
                members = FindObjectsByType<H11EnemyController>(
                    FindObjectsInactive.Include, FindObjectsSortMode.None);
            }
        }

        private void Update()
        {
            if (members == null)
            {
                return;
            }

            var aliveCount = 0;
            foreach (var member in members)
            {
                if (member != null && member.Health != null && member.Health.IsAlive)
                {
                    aliveCount++;
                }
            }

            foreach (var member in members)
            {
                if (member == null || member.Health == null || member.Health.IsAlive)
                {
                    continue;
                }

                if (!_deadSince.TryGetValue(member, out var deadAt))
                {
                    deadAt = Time.time;
                    _deadSince[member] = deadAt;
                }

                if (aliveCount >= maxAlive || Time.time < deadAt + respawnSeconds)
                {
                    continue;
                }

                member.ResetForRespawn(member.transform.position);
                _deadSince.Remove(member);
                aliveCount++;
            }
        }
    }
}
