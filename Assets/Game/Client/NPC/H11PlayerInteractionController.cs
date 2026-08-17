using Lumbre.Game.Client.Player;
using Lumbre.Game.Domain.Movement;
using UnityEngine;

namespace Lumbre.Game.Client.NPC
{
    public sealed class H11PlayerInteractionController : MonoBehaviour
    {
        [System.NonSerialized] private H3PlayerInputReader inputReader;
        [SerializeField, Min(0.1f)] private float searchRadius = 2.1f;

        public H11NpcController LastNpc { get; private set; }

        private void Awake()
        {
            inputReader ??= GetComponent<H3PlayerInputReader>();
        }

        private void Update()
        {
            if (inputReader == null || Time.timeScale <= 0f || !inputReader.InteractPressedThisFrame)
            {
                return;
            }

            TryInteract();
        }

        public bool TryInteract()
        {
            var npcs = FindObjectsByType<H11NpcController>(FindObjectsSortMode.None);
            H11NpcController nearest = null;
            var nearestDistance = searchRadius;
            foreach (var npc in npcs)
            {
                var distance = Vector2.Distance(transform.position, npc.transform.position);
                if (distance <= nearestDistance && npc.IsInRange(transform))
                {
                    nearest = npc;
                    nearestDistance = distance;
                }
            }

            LastNpc = nearest;
            return nearest != null && nearest.TryInteract(transform);
        }
    }
}
