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
        MiniBoss = 4,
        Spider = 5,
        Bat = 6,
        Spirit = 7,
        Skeleton = 8,
        Zombie = 9,
        Demon = 10,
        DarkKnight = 11,
        DarkMage = 12,
        Boss = 13
    }

    public readonly struct CombatantDefeatedEvent : IDomainEvent
    {
        public CombatantDefeatedEvent(CombatantKind kind, string entityId)
            : this(kind, entityId, 0)
        {
        }

        public CombatantDefeatedEvent(CombatantKind kind, string entityId, int experience)
        {
            Kind = kind;
            EntityId = entityId ?? string.Empty;
            Experience = Math.Max(0, experience);
        }

        public CombatantKind Kind { get; }
        public string EntityId { get; }
        public int Experience { get; }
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

    public readonly struct EscortCompletedEvent : IDomainEvent
    {
        public EscortCompletedEvent(string npcId, string eventId)
        {
            NpcId = npcId ?? string.Empty;
            EventId = eventId ?? string.Empty;
        }

        public string NpcId { get; }
        public string EventId { get; }
    }

    public readonly struct ItemDeliveredEvent : IDomainEvent
    {
        public ItemDeliveredEvent(string itemId, int quantity, string deliveryId)
        {
            ItemId = itemId ?? string.Empty;
            Quantity = Math.Max(1, quantity);
            DeliveryId = deliveryId ?? string.Empty;
        }

        public string ItemId { get; }
        public int Quantity { get; }
        public string DeliveryId { get; }
    }

    public readonly struct ItemConsumedEvent : IDomainEvent
    {
        public ItemConsumedEvent(string itemId, int quantity)
        {
            ItemId = itemId ?? string.Empty;
            Quantity = Math.Max(1, quantity);
        }

        public string ItemId { get; }
        public int Quantity { get; }
    }

    public readonly struct CraftCompletedEvent : IDomainEvent
    {
        public CraftCompletedEvent(string recipeId, string itemId, int quantity)
        {
            RecipeId = recipeId ?? string.Empty;
            ItemId = itemId ?? string.Empty;
            Quantity = Math.Max(1, quantity);
        }

        public string RecipeId { get; }
        public string ItemId { get; }
        public int Quantity { get; }
    }
}
