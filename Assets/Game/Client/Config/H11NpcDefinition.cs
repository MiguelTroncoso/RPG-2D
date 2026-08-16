using UnityEngine;

namespace Lumbre.Game.Client.Config
{
    public enum H11NpcRole
    {
        QuestGiver = 0,
        Blacksmith = 1,
        Merchant = 2,
        Healer = 3,
        Guard = 4,
        Explorer = 5,
        Innkeeper = 6,
        Alchemist = 7,
        Captain = 8,
        Elder = 9,
        Farmer = 10,
        Miner = 11,
        Fisher = 12,
        Trainer = 13,
        Priest = 14
    }

    [CreateAssetMenu(menuName = "Lumbre/NPC Definition", fileName = "NPC_")]
    public sealed class H11NpcDefinition : ScriptableObject
    {
        public string npcId = "npc";
        public string displayName = "NPC";
        public H11NpcRole role;
        [TextArea] public string dialogue = "Saludos, viajero.";
        [TextArea] public string greetingDialogue = "Saludos, viajero.";
        [TextArea] public string activeMissionDialogue = "Sigue con tu encargo; el camino aún no termina.";
        [TextArea] public string completedMissionDialogue = "Has cumplido. La frontera recuerda tu ayuda.";
        public Sprite icon;
        public string iconGlyph = "•";
        public string[] missionIds;
    }
}
