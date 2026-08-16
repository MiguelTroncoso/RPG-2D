using System;
using System.Collections.Generic;
using Lumbre.Game.Domain.Events;
using Lumbre.Game.Domain.Persistence;

namespace Lumbre.Game.Domain.World
{
    public enum MissionObjectiveType
    {
        TalkToNpc = 0,
        DefeatEnemy = 1,
        CollectItem = 2,
        VisitZone = 3,
        EscortNpc = 4,
        DeliverItem = 5,
        DefeatBoss = 6
    }

    public enum MissionLogState
    {
        Available = 0,
        Active = 1,
        ReadyToTurnIn = 2,
        Completed = 3
    }

    public sealed class MissionObjectiveDefinition
    {
        public MissionObjectiveDefinition(MissionObjectiveType type, string targetId, int requiredAmount = 1)
        {
            Type = type;
            TargetId = targetId ?? string.Empty;
            RequiredAmount = Math.Max(1, requiredAmount);
        }

        public MissionObjectiveType Type { get; }
        public string TargetId { get; }
        public int RequiredAmount { get; }
    }

    public sealed class MissionDefinition
    {
        public MissionDefinition(string id, string title, string description,
            IEnumerable<MissionObjectiveDefinition> objectives, int experienceReward,
            int goldReward, string rewardItemId = "", string category = "Side",
            bool repeatable = false, string prerequisiteMissionId = "")
        {
            Id = id ?? string.Empty;
            Title = title ?? string.Empty;
            Description = description ?? string.Empty;
            Objectives = new List<MissionObjectiveDefinition>(objectives ?? Array.Empty<MissionObjectiveDefinition>());
            ExperienceReward = Math.Max(0, experienceReward);
            GoldReward = Math.Max(0, goldReward);
            RewardItemId = rewardItemId ?? string.Empty;
            Category = string.IsNullOrWhiteSpace(category) ? "Side" : category;
            Repeatable = repeatable;
            PrerequisiteMissionId = prerequisiteMissionId ?? string.Empty;
        }

        public string Id { get; }
        public string Title { get; }
        public string Description { get; }
        public IReadOnlyList<MissionObjectiveDefinition> Objectives { get; }
        public int ExperienceReward { get; }
        public int GoldReward { get; }
        public string RewardItemId { get; }
        public string Category { get; }
        public bool Repeatable { get; }
        public string PrerequisiteMissionId { get; }
    }

    public readonly struct MissionObjectiveSnapshot
    {
        public MissionObjectiveSnapshot(MissionObjectiveType type, string targetId, int current, int required)
        {
            Type = type;
            TargetId = targetId ?? string.Empty;
            Current = Math.Max(0, current);
            Required = Math.Max(1, required);
        }

        public MissionObjectiveType Type { get; }
        public string TargetId { get; }
        public int Current { get; }
        public int Required { get; }
        public bool Complete => Current >= Required;
    }

    public sealed class MissionSnapshot
    {
        public MissionSnapshot(string id, string title, string description, MissionLogState state,
            IEnumerable<MissionObjectiveSnapshot> objectives, int experienceReward,
            int goldReward, string rewardItemId, string category = "Side",
            bool repeatable = false, string prerequisiteMissionId = "")
        {
            Id = id ?? string.Empty;
            Title = title ?? string.Empty;
            Description = description ?? string.Empty;
            State = state;
            Objectives = new List<MissionObjectiveSnapshot>(objectives ?? Array.Empty<MissionObjectiveSnapshot>());
            ExperienceReward = experienceReward;
            GoldReward = goldReward;
            RewardItemId = rewardItemId ?? string.Empty;
            Category = string.IsNullOrWhiteSpace(category) ? "Side" : category;
            Repeatable = repeatable;
            PrerequisiteMissionId = prerequisiteMissionId ?? string.Empty;
        }

        public string Id { get; }
        public string Title { get; }
        public string Description { get; }
        public MissionLogState State { get; }
        public IReadOnlyList<MissionObjectiveSnapshot> Objectives { get; }
        public int ExperienceReward { get; }
        public int GoldReward { get; }
        public string RewardItemId { get; }
        public string Category { get; }
        public bool Repeatable { get; }
        public string PrerequisiteMissionId { get; }
    }

    public enum MissionLogOperationCode
    {
        Accepted = 0,
        TurnedIn = 1,
        MissingMission = 2,
        InvalidState = 3,
        AlreadyActive = 4,
        CapacityReached = 5
    }

    public readonly struct MissionLogOperationResult
    {
        private MissionLogOperationResult(MissionLogOperationCode code, MissionSnapshot snapshot)
        {
            Code = code;
            Snapshot = snapshot;
        }

        public MissionLogOperationCode Code { get; }
        public MissionSnapshot Snapshot { get; }
        public bool Succeeded => Code == MissionLogOperationCode.Accepted
            || Code == MissionLogOperationCode.TurnedIn;

        public static MissionLogOperationResult Success(MissionLogOperationCode code, MissionSnapshot snapshot)
        {
            return new MissionLogOperationResult(code, snapshot);
        }

        public static MissionLogOperationResult Failure(MissionLogOperationCode code)
        {
            return new MissionLogOperationResult(code, null);
        }
    }

    public readonly struct MissionLogChangedEvent : IDomainEvent
    {
        public MissionLogChangedEvent(MissionSnapshot snapshot)
        {
            Snapshot = snapshot;
        }

        public MissionSnapshot Snapshot { get; }
    }

    public readonly struct MissionRewardGrantedEvent : IDomainEvent
    {
        public MissionRewardGrantedEvent(string missionId, int experience, int gold, string itemId)
        {
            MissionId = missionId ?? string.Empty;
            Experience = Math.Max(0, experience);
            Gold = Math.Max(0, gold);
            ItemId = itemId ?? string.Empty;
        }

        public string MissionId { get; }
        public int Experience { get; }
        public int Gold { get; }
        public string ItemId { get; }
    }

    public sealed class MissionLogModel : IDisposable
    {
        private sealed class Entry
        {
            public MissionDefinition Definition;
            public MissionLogState State;
            public int[] Progress;
        }

        private readonly DomainEventBus _eventBus;
        private readonly Dictionary<string, MissionDefinition> _definitions =
            new Dictionary<string, MissionDefinition>(StringComparer.Ordinal);
        private readonly Dictionary<string, Entry> _entries =
            new Dictionary<string, Entry>(StringComparer.Ordinal);
        private readonly int _maxActiveMissions;

        public MissionLogModel(DomainEventBus eventBus, IEnumerable<MissionDefinition> definitions,
            int maxActiveMissions = 8)
        {
            _eventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
            _maxActiveMissions = Math.Max(1, maxActiveMissions);
            if (definitions != null)
            {
                foreach (var definition in definitions)
                {
                    if (definition?.Id.Length > 0)
                    {
                        _definitions[definition.Id] = definition;
                    }
                }
            }

            _eventBus.Published += OnEvent;
        }

        public IReadOnlyCollection<MissionSnapshot> Snapshots
        {
            get
            {
                var snapshots = new List<MissionSnapshot>();
                foreach (var entry in _entries.Values)
                {
                    snapshots.Add(CreateSnapshot(entry));
                }

                return snapshots;
            }
        }

        public MissionLogOperationResult TryAccept(string missionId)
        {
            if (!_definitions.TryGetValue(missionId ?? string.Empty, out var definition))
            {
                return MissionLogOperationResult.Failure(MissionLogOperationCode.MissingMission);
            }

            if (!string.IsNullOrWhiteSpace(definition.PrerequisiteMissionId)
                && (!_entries.TryGetValue(definition.PrerequisiteMissionId, out var prerequisite)
                    || prerequisite.State != MissionLogState.Completed))
            {
                return MissionLogOperationResult.Failure(MissionLogOperationCode.InvalidState);
            }

            if (_entries.TryGetValue(definition.Id, out var existing))
            {
                if (existing.State == MissionLogState.Completed && definition.Repeatable)
                {
                    _entries.Remove(definition.Id);
                }
                else
                {
                    return existing.State == MissionLogState.Completed
                        ? MissionLogOperationResult.Failure(MissionLogOperationCode.InvalidState)
                        : MissionLogOperationResult.Failure(MissionLogOperationCode.AlreadyActive);
                }
            }

            var active = 0;
            foreach (var entry in _entries.Values)
            {
                if (entry.State == MissionLogState.Active || entry.State == MissionLogState.ReadyToTurnIn)
                {
                    active++;
                }
            }

            if (active >= _maxActiveMissions)
            {
                return MissionLogOperationResult.Failure(MissionLogOperationCode.CapacityReached);
            }

            var newEntry = new Entry
            {
                Definition = definition,
                State = MissionLogState.Active,
                Progress = new int[definition.Objectives.Count]
            };
            _entries.Add(definition.Id, newEntry);
            var snapshot = CreateSnapshot(newEntry);
            _eventBus.Publish(new MissionLogChangedEvent(snapshot));
            return MissionLogOperationResult.Success(MissionLogOperationCode.Accepted, snapshot);
        }

        public MissionLogOperationResult TryTurnIn(string missionId)
        {
            if (!_entries.TryGetValue(missionId ?? string.Empty, out var entry))
            {
                return MissionLogOperationResult.Failure(MissionLogOperationCode.MissingMission);
            }

            if (entry.State != MissionLogState.ReadyToTurnIn)
            {
                return MissionLogOperationResult.Failure(MissionLogOperationCode.InvalidState);
            }

            entry.State = MissionLogState.Completed;
            var snapshot = CreateSnapshot(entry);
            _eventBus.Publish(new MissionLogChangedEvent(snapshot));
            _eventBus.Publish(new MissionRewardGrantedEvent(entry.Definition.Id,
                entry.Definition.ExperienceReward, entry.Definition.GoldReward,
                entry.Definition.RewardItemId));
            return MissionLogOperationResult.Success(MissionLogOperationCode.TurnedIn, snapshot);
        }

        public bool TryGet(string missionId, out MissionSnapshot snapshot)
        {
            if (_entries.TryGetValue(missionId ?? string.Empty, out var entry))
            {
                snapshot = CreateSnapshot(entry);
                return true;
            }

            snapshot = null;
            return false;
        }

        public MissionLogState GetState(string missionId)
        {
            return _entries.TryGetValue(missionId ?? string.Empty, out var entry)
                ? entry.State
                : MissionLogState.Available;
        }

        public MissionLogPersistenceData Capture()
        {
            var data = new MissionLogPersistenceData();
            foreach (var entry in _entries.Values)
            {
                var saved = new MissionEntryPersistenceData
                {
                    MissionId = entry.Definition.Id,
                    State = entry.State,
                    Progress = new List<int>(entry.Progress)
                };
                data.Entries.Add(saved);
            }

            return data;
        }

        public void Restore(MissionLogPersistenceData data)
        {
            _entries.Clear();
            if (data?.Entries == null)
            {
                return;
            }

            foreach (var saved in data.Entries)
            {
                if (saved == null || !_definitions.TryGetValue(saved.MissionId ?? string.Empty, out var definition))
                {
                    continue;
                }

                var progress = new int[definition.Objectives.Count];
                if (saved.Progress != null)
                {
                    for (var index = 0; index < progress.Length && index < saved.Progress.Count; index++)
                    {
                        progress[index] = Math.Max(0, saved.Progress[index]);
                    }
                }

                _entries[definition.Id] = new Entry
                {
                    Definition = definition,
                    State = saved.State,
                    Progress = progress
                };
            }
        }

        public void Dispose()
        {
            _eventBus.Published -= OnEvent;
        }

        private void OnEvent(IDomainEvent domainEvent)
        {
            if (domainEvent is CombatantDefeatedEvent defeated)
            {
                Advance(MissionObjectiveType.DefeatEnemy, defeated.Kind.ToString(), defeated.EntityId);
                if (defeated.Kind == CombatantKind.MiniBoss
                    || defeated.Kind == CombatantKind.Boss
                    || defeated.Kind == CombatantKind.DarkKnight
                    || defeated.Kind == CombatantKind.DarkMage)
                {
                    Advance(MissionObjectiveType.DefeatBoss, defeated.Kind.ToString(), defeated.EntityId);
                }
            }
            else if (domainEvent is NpcInteractionEvent interaction)
            {
                Advance(MissionObjectiveType.TalkToNpc, interaction.NpcId, interaction.InteractionId);
            }
            else if (domainEvent is ItemCollectedEvent collected)
            {
                Advance(MissionObjectiveType.CollectItem, collected.ItemId, collected.CollectionId,
                    collected.Quantity);
            }
            else if (domainEvent is ZoneVisitedEvent visited)
            {
                Advance(MissionObjectiveType.VisitZone, visited.ZoneId, visited.VisitId);
            }
            else if (domainEvent is EscortCompletedEvent escorted)
            {
                Advance(MissionObjectiveType.EscortNpc, escorted.NpcId, escorted.EventId);
            }
            else if (domainEvent is ItemDeliveredEvent delivered)
            {
                Advance(MissionObjectiveType.DeliverItem, delivered.ItemId, delivered.DeliveryId,
                    delivered.Quantity);
            }
        }

        private void Advance(MissionObjectiveType type, string targetId, string eventId, int amount = 1)
        {
            foreach (var entry in _entries.Values)
            {
                if (entry.State != MissionLogState.Active)
                {
                    continue;
                }

                var changed = false;
                for (var index = 0; index < entry.Definition.Objectives.Count; index++)
                {
                    var objective = entry.Definition.Objectives[index];
                    if (objective.Type != type || !string.Equals(objective.TargetId, targetId, StringComparison.Ordinal))
                    {
                        continue;
                    }

                    var next = Math.Min(objective.RequiredAmount, entry.Progress[index] + Math.Max(1, amount));
                    if (next != entry.Progress[index])
                    {
                        entry.Progress[index] = next;
                        changed = true;
                    }
                }

                if (!changed)
                {
                    continue;
                }

                var complete = true;
                for (var index = 0; index < entry.Definition.Objectives.Count; index++)
                {
                    if (entry.Progress[index] < entry.Definition.Objectives[index].RequiredAmount)
                    {
                        complete = false;
                        break;
                    }
                }

                if (complete)
                {
                    entry.State = MissionLogState.ReadyToTurnIn;
                }

                _eventBus.Publish(new MissionLogChangedEvent(CreateSnapshot(entry)));
            }
        }

        private static MissionSnapshot CreateSnapshot(Entry entry)
        {
            var objectives = new List<MissionObjectiveSnapshot>();
            for (var index = 0; index < entry.Definition.Objectives.Count; index++)
            {
                var objective = entry.Definition.Objectives[index];
                objectives.Add(new MissionObjectiveSnapshot(objective.Type, objective.TargetId,
                    entry.Progress[index], objective.RequiredAmount));
            }

            return new MissionSnapshot(entry.Definition.Id, entry.Definition.Title,
                entry.Definition.Description, entry.State, objectives,
                entry.Definition.ExperienceReward, entry.Definition.GoldReward,
                entry.Definition.RewardItemId, entry.Definition.Category,
                entry.Definition.Repeatable, entry.Definition.PrerequisiteMissionId);
        }
    }
}
