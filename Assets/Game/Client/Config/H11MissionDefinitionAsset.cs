using System.Collections.Generic;
using Lumbre.Game.Domain.World;
using UnityEngine;

namespace Lumbre.Game.Client.Config
{
    [System.Serializable]
    public sealed class H11MissionObjectiveAsset
    {
        public MissionObjectiveType type;
        public string targetId;
        public int requiredAmount = 1;
    }

    [CreateAssetMenu(menuName = "Lumbre/Mission Definition", fileName = "Mission_")]
    public sealed class H11MissionDefinitionAsset : ScriptableObject
    {
        public string missionId = "mission";
        public string title = "Nueva misión";
        [TextArea] public string description = "Explora el mundo.";
        public H11MissionObjectiveAsset[] objectives;
        public int experienceReward = 20;
        public int goldReward = 10;
        public string rewardItemId;
        public string category = "Side";
        public bool repeatable;
        public string prerequisiteMissionId;

        public MissionDefinition ToModel()
        {
            var models = new List<MissionObjectiveDefinition>();
            if (objectives != null)
            {
                foreach (var objective in objectives)
                {
                    if (objective != null)
                    {
                        models.Add(new MissionObjectiveDefinition(objective.type, objective.targetId,
                            objective.requiredAmount));
                    }
                }
            }

            return new MissionDefinition(missionId, title, description, models,
                experienceReward, goldReward, rewardItemId, category, repeatable,
                prerequisiteMissionId);
        }
    }
}
