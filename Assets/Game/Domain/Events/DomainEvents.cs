using System;

namespace Lumbre.Game.Domain.Events
{
    public interface IDomainEvent
    {
    }

    public sealed class DomainEventBus
    {
        public event Action<IDomainEvent> Published;

        public void Publish(IDomainEvent domainEvent)
        {
            if (domainEvent == null)
            {
                throw new ArgumentNullException(nameof(domainEvent));
            }

            Published?.Invoke(domainEvent);
        }
    }

    public enum CombatantKind
    {
        Mordeluz = 0,
        MordeluzResonante = 1,
        Lobo = 2,
        Golem = 3,
        MiniBoss = 4
    }

    public readonly struct CombatantDefeatedEvent : IDomainEvent
    {
        public CombatantDefeatedEvent(CombatantKind kind, string entityId)
        {
            Kind = kind;
            EntityId = entityId ?? string.Empty;
        }

        public CombatantKind Kind { get; }
        public string EntityId { get; }
    }

    public readonly struct NpcInteractionEvent : IDomainEvent
    {
        public NpcInteractionEvent(string npcId, string interactionId)
        {
            NpcId = npcId ?? string.Empty;
            InteractionId = interactionId ?? string.Empty;
        }

        public string NpcId { get; }
        public string InteractionId { get; }
    }

    public readonly struct ItemCollectedEvent : IDomainEvent
    {
        public ItemCollectedEvent(string itemId, int quantity, string collectionId)
        {
            ItemId = itemId ?? string.Empty;
            Quantity = Math.Max(1, quantity);
            CollectionId = collectionId ?? string.Empty;
        }

        public string ItemId { get; }
        public int Quantity { get; }
        public string CollectionId { get; }
    }

    public readonly struct ZoneVisitedEvent : IDomainEvent
    {
        public ZoneVisitedEvent(string zoneId, string visitId)
        {
            ZoneId = zoneId ?? string.Empty;
            VisitId = visitId ?? string.Empty;
        }

        public string ZoneId { get; }
        public string VisitId { get; }
    }
}
