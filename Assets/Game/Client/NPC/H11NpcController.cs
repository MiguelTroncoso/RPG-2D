using System;
using Lumbre.Game.Client.Config;
using Lumbre.Game.Client.World;
using Lumbre.Game.Domain.Events;
using Lumbre.Game.Domain.World;
using UnityEngine;

namespace Lumbre.Game.Client.NPC
{
    public class H11NpcController : MonoBehaviour
    {
        [SerializeField] private H11NpcDefinition definition;
        [System.NonSerialized] private H11WorldRuntime worldRuntime;
        [SerializeField, Min(0.1f)] private float interactionRange = 1.8f;

        public H11NpcDefinition Definition => definition;
        public H11WorldRuntime WorldRuntime => worldRuntime;
        public string NpcId => definition != null ? definition.npcId : gameObject.name;
        public string DisplayName => definition != null ? definition.displayName : gameObject.name;
        public string LastMessage { get; private set; }

        public virtual void Configure(H11NpcDefinition npcDefinition, H11WorldRuntime runtime, float range)
        {
            definition = npcDefinition;
            worldRuntime = runtime;
            interactionRange = Mathf.Max(0.1f, range);
        }

        private void Awake()
        {
            worldRuntime ??= FindFirstObjectByType<H11WorldRuntime>();
        }

        public bool IsInRange(Transform interactor)
        {
            return interactor != null
                && Vector2.Distance(transform.position, interactor.position) <= interactionRange;
        }

        public virtual bool TryInteract(Transform interactor)
        {
            if (worldRuntime == null || !IsInRange(interactor))
            {
                return false;
            }

            worldRuntime.Publish(new NpcInteractionEvent(NpcId, Guid.NewGuid().ToString("N")));
            var hadReadyMission = false;
            var hadActiveMission = false;
            if (definition?.missionIds != null)
            {
                foreach (var missionId in definition.missionIds)
                {
                    if (worldRuntime.MissionLog.TryGet(missionId, out var snapshot)
                        && snapshot.State == MissionLogState.ReadyToTurnIn)
                    {
                        hadReadyMission = true;
                        worldRuntime.TryTurnInMission(missionId);
                    }
                    else if (snapshot != null && snapshot.State == MissionLogState.Active)
                    {
                        hadActiveMission = true;
                    }
                    else if (snapshot == null || snapshot.State == MissionLogState.Available)
                    {
                        if (worldRuntime.TryAcceptMission(missionId))
                        {
                            hadActiveMission = true;
                        }
                    }
                }
            }

            if (definition == null)
            {
                LastMessage = "Saludos, viajero.";
            }
            else if (hadReadyMission)
            {
                LastMessage = string.IsNullOrWhiteSpace(definition.completedMissionDialogue)
                    ? definition.dialogue
                    : definition.completedMissionDialogue;
            }
            else if (hadActiveMission)
            {
                LastMessage = string.IsNullOrWhiteSpace(definition.activeMissionDialogue)
                    ? definition.dialogue
                    : definition.activeMissionDialogue;
            }
            else
            {
                LastMessage = string.IsNullOrWhiteSpace(definition.greetingDialogue)
                    ? definition.dialogue
                    : definition.greetingDialogue;
            }

            return true;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.35f, 0.85f, 1f, 0.65f);
            Gizmos.DrawWireSphere(transform.position, interactionRange);
        }
    }
}
