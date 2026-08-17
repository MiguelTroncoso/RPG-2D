using System;
using Lumbre.Game.Client.Config;
using Lumbre.Game.Client.NPC;
using Lumbre.Game.Client.World;
using UnityEngine;

namespace Lumbre.Game.Client.AlphaOne
{
    public sealed class AlphaOneNpcActor : MonoBehaviour
    {
        [SerializeField] private H11NpcDefinition definition;
        [SerializeField] private string roleLabel = "Habitante";
        [SerializeField] private bool opensShop;
        [System.NonSerialized] private H11NpcController legacyController;
        [System.NonSerialized] private H11WorldRuntime worldRuntime;

        public H11NpcDefinition Definition => definition;
        public string NpcId => definition == null ? gameObject.name : definition.npcId;
        public string DisplayName => definition == null ? gameObject.name : definition.displayName;
        public string RoleLabel => roleLabel;
        public bool OpensShop => opensShop;
        public string Dialogue => definition == null ? "La frontera aún tiene historias por contar." : definition.dialogue;

        public void Configure(H11NpcDefinition npcDefinition, string role, bool shop)
        {
            definition = npcDefinition;
            roleLabel = string.IsNullOrWhiteSpace(role) ? "Habitante" : role;
            opensShop = shop;
        }

        private void Awake()
        {
            worldRuntime = FindFirstObjectByType<H11WorldRuntime>();
            legacyController = GetComponent<H11NpcController>();
            if (legacyController != null && definition != null)
            {
                legacyController.Configure(definition, worldRuntime, 2.25f);
            }
        }

        public bool IsInRange(Transform interactor)
        {
            return interactor != null && Vector2.Distance(transform.position, interactor.position) <= 2.25f;
        }

        public string Interact(Transform interactor)
        {
            if (!IsInRange(interactor))
            {
                return string.Empty;
            }

            var message = Dialogue;
            if (legacyController != null && worldRuntime != null && legacyController.TryInteract(interactor))
            {
                message = string.IsNullOrWhiteSpace(legacyController.LastMessage)
                    ? message
                    : legacyController.LastMessage;
            }

            worldRuntime?.Publish(new Lumbre.Game.Domain.Events.NpcInteractionEvent(
                NpcId, Guid.NewGuid().ToString("N")));
            return message;
        }
    }
}
