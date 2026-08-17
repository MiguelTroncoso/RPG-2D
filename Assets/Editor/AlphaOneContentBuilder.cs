using System;
using System.Collections.Generic;
using Lumbre.Game.Client.AlphaOne;
using Lumbre.Game.Client.Config;
using Lumbre.Game.Domain.Events;
using Lumbre.Game.Domain.Inventory;
using Lumbre.Game.Domain.World;
using UnityEditor;
using UnityEngine;

namespace Lumbre.Game.Editor
{
    internal static class AlphaOneContentBuilder
    {
        private const string Root = "Assets/Game/Config/AlphaOne";
        private const string Items = Root + "/Items";
        private const string Missions = Root + "/Missions";
        private const string Npcs = Root + "/NPCs";
        private const string Enemies = Root + "/Enemies";
        private const string Loot = Root + "/Loot";
        private const string Recipes = Root + "/Recipes";
        private const string CatalogPath = Root + "/AlphaOneContentCatalog.asset";

        private static readonly string[] WeaponNames =
        {
            "Espada de Brasa", "Filo del Bastión", "Mandoble del Alba", "Cuchilla del Camino",
            "Sable del Puerto", "Hacha de Leña", "Hacha de Basalto", "Martillo de Forja",
            "Martillo del Minero", "Daga Velaquieta", "Daga de Niebla", "Arco de Sauce",
            "Arco de Vela", "Arco de Cristal", "Bastón de Ceniza", "Bastón de Nácar",
            "Bastón de Raíces", "Espada de Guardia", "Espada de Ceniza", "Hacha del Pantano",
            "Martillo Resonante", "Daga Umbría", "Arco de la Matriarca", "Bastón del Corazón",
            "Hoja del Cementerio", "Lanza del Puerto", "Filo de Fortaleza", "Hacha del Titán",
            "Bastón del Soberano", "Espada Aurora"
        };

        private static readonly string[] EquipmentNames =
        {
            "Capucha de Brasa", "Yelmo del Bastión", "Corona de Nácar", "Casco del Minero",
            "Máscara de Niebla", "Pechera de Guardia", "Armadura de Raíces", "Coraza de Cristal",
            "Cota del Puerto", "Túnica del Arcanista", "Guantes de Forja", "Guantes de Explorador",
            "Manoplas de Basalto", "Brazales Umbríos", "Botas del Sendero", "Botas de Ceniza",
            "Grebas del Guardián", "Botas de Cristal", "Pantalones de Guardia", "Pantalones de Cuero",
            "Escudo de Madera", "Escudo de Cobre", "Escudo de Nácar", "Amuleto de Lumbre",
            "Amuleto de Vela", "Anillo de Brasa", "Anillo de Raíz", "Reliquia del Bastión",
            "Reliquia Resonante", "Medallón del Soberano"
        };

        private static readonly string[] ConsumableNames =
        {
            "Poción menor", "Poción de combate", "Poción de brasa", "Poción de concentración",
            "Antídoto de pantano", "Tónico de velocidad", "Elixir de vigor", "Frasco de claridad",
            "Vendaje limpio", "Bomba de humo", "Galleta de viajero", "Caldo de raíces",
            "Pan de bastión", "Carne de lobo", "Pescado salado", "Fruta de cristal",
            "Sopa de minero", "Té de niebla", "Ración de expedición", "Brebaje del alquimista"
        };

        private static readonly string[] MaterialNames =
        {
            "Madera de sauce", "Madera de ceniza", "Madera de puerto", "Piedra tallada",
            "Piedra de basalto", "Fragmento de cobre", "Lingote de cobre", "Lingote de brasa",
            "Cristal azul", "Cristal verde", "Cristal rojo", "Esquirla de nácar",
            "Raíz profunda", "Hoja de pantano", "Hierba luminosa", "Hongo de mina",
            "Polvo de hueso", "Tela de guardia", "Cuero de lobo", "Colmillo negro",
            "Seda ardiente", "Veneno de avispa", "Caparazón de escarabajo", "Ala de murciélago",
            "Ojo de espíritu", "Fragmento de gólem", "Corazón marchito", "Piedra resonante",
            "Polvo de cripta", "Pluma de explorador", "Escama de sanguijuela", "Barro de vela",
            "Sal de puerto", "Cuerda de caravana", "Carbón de forja", "Aceite de lámpara",
            "Esencia de brasa", "Esencia de bosque", "Esencia de sombra", "Esencia de nácar"
        };

        private static readonly string[] QuestItemNames =
        {
            "Carta de Sira", "Llave del almacén", "Mapa de las raíces", "Medallón del guardia",
            "Fragmento del portal", "Diario del minero", "Sello de la cripta", "Campana del puerto",
            "Brújula de Vela", "Lágrima del Soberano"
        };

        private static readonly string[] SpecialItemNames =
        {
            "Capa del Bastión", "Linterna de frontera", "Brújula de nácar", "Máscara del Resonante",
            "Llave de la Profundidad", "Cristal de memoria", "Emblema de la Fortaleza", "Cáliz de la Cripta",
            "Pluma del Corazón", "Núcleo del Titán", "Corona de los Muertos", "Sello de Ceniza",
            "Orbe de la Matriarca", "Reliquia de la Ahogada", "Piedra del Guardián", "Mapa estelar",
            "Campana de raíces", "Fragmento de amanecer", "Núcleo del Templo", "Lumbre de Nácar"
        };

        private static readonly string[] MainMissionNames =
        {
            "La llama que no duerme", "El encargo de Nara", "Huellas junto al portón", "Voces bajo los árboles",
            "La senda de los colmillos", "El claro de las ruinas", "Una señal en la niebla", "El mapa de Sira",
            "La deuda del cazador", "Raíces que recuerdan", "Sombras en el bosque profundo", "La guardia de las minas",
            "Carbón para la forja", "El silencio de los mineros", "El cristal que respira", "La puerta resonante",
            "Ecos de la profundidad", "El guardián de la cámara", "La corona perdida", "Un camino entre tumbas",
            "La voz del cementerio", "El cazador de la cripta", "Cuando los muertos hablan", "La caravana rota",
            "El camino de la ceniza", "La fortaleza sin estandarte", "El capitán de la puerta", "El rey de ceniza",
            "La llave del templo", "El soberano de nácar"
        };

        private static readonly string[] SideMissionNames =
        {
            "Madera para Bruno", "Las cuentas de Lía", "Una cura para Iria", "El turno de Tarek",
            "Cartas de Sira", "El pan de la posada", "La cerca del huerto", "Luz para el sendero",
            "El collar de una madre", "Rastros junto al río", "El nido de la avispa", "Pieles para el curtidor",
            "El campamento abandonado", "Cristales para el alquimista", "El puente de los viajeros", "El barril perdido",
            "Hierbas de luna", "Un mensaje en la mina", "La carretilla atascada", "El eco de los murciélagos",
            "El farol del cementerio", "Una tumba sin nombre", "La pesca de la mañana", "Mercancía en el muelle",
            "La campana oxidada", "El mapa del explorador", "Una deuda de honor", "El amuleto extraviado",
            "La receta de la abuela", "La guardia nocturna", "La sombra del callejón", "Un favor al sacerdote",
            "La cosecha de raíces", "La canción del puerto", "El taller de los aprendices", "Una ruta segura",
            "El cristal quebrado", "El cuaderno del maestro", "La última antorcha", "Las huellas en el barro"
        };

        private static readonly string[] RepeatableMissionNames =
        {
            "Patrulla del Bastión", "Suministros del bosque", "Caza en la frontera", "Minería responsable",
            "Recolección de hierbas", "Pesca al amanecer", "Limpieza del pantano", "Vigilia del cementerio",
            "Escolta de caravana", "Entrega del puerto", "Materiales para la forja", "Poción para el camino",
            "Comida para la guardia", "Cristales para el estudio", "Ronda de las minas", "Señales de la noche",
            "Rescate entre ruinas", "Rumores de la fortaleza", "Ofrenda al templo", "Caza del día"
        };

        private static readonly string[] NpcNames =
        {
            "Nara Velaquieta", "Bruno Martillorojo", "Lía Monedaclara", "Iria Manocálida",
            "Tarek del Bastión", "Sira Cartalumbre", "Oren Guardacobre", "Mara de la Posada",
            "Vico el Alquimista", "Elian Raízverde", "Cora del Mercado", "Bastián Farolero",
            "Nilo el Carpintero", "Vera Piesligeros", "Rugo Minaprofunda", "Noa del Muelle",
            "Alda la Cocinera", "Yago Cartógrafo", "Mila la Sacerdotisa", "Darel Aprendiz",
            "Ivo el Pescador", "Rina la Granjera", "Tomas el Maestro", "Ema la Sanadora",
            "Hugo Capitán", "Lara la Exploradora", "Neri el Cocinero", "Salo el Herrero",
            "Pía la Posadera", "Galo del Templo"
        };

        private static readonly H11NpcRole[] NpcRoles =
        {
            H11NpcRole.QuestGiver, H11NpcRole.Blacksmith, H11NpcRole.Merchant, H11NpcRole.Healer,
            H11NpcRole.Guard, H11NpcRole.Explorer, H11NpcRole.Guard, H11NpcRole.Innkeeper,
            H11NpcRole.Alchemist, H11NpcRole.Farmer, H11NpcRole.Merchant, H11NpcRole.Guard,
            H11NpcRole.Blacksmith, H11NpcRole.Explorer, H11NpcRole.Miner, H11NpcRole.Fisher,
            H11NpcRole.Innkeeper, H11NpcRole.Explorer, H11NpcRole.Priest, H11NpcRole.Trainer,
            H11NpcRole.Fisher, H11NpcRole.Farmer, H11NpcRole.Trainer, H11NpcRole.Healer,
            H11NpcRole.Captain, H11NpcRole.Explorer, H11NpcRole.Innkeeper, H11NpcRole.Blacksmith,
            H11NpcRole.Innkeeper, H11NpcRole.Priest
        };

        private static readonly string[] EnemyNames =
        {
            "Lobo Gris", "Araña de Brasa", "Mordeluz Joven", "Avispa de Nácar", "Jabalí del Sendero",
            "Mordeluz", "Lobo Umbrío", "Espíritu Verde", "Araña Mayor", "Trepador de Nácar",
            "Sanguijuela", "Espíritu de Niebla", "Croador Venenoso", "Cadáver del Pantano", "Araña Húmeda",
            "Gólem de Piedra", "Murciélago", "Minero Corrupto", "Escarabajo de Cristal", "Espíritu de Brasa",
            "Murciélago Resonante", "Espectro", "Cristal Viviente", "Demonio Menor", "Caballero Umbrío"
        };

        private static readonly string[] BossNames =
        {
            "Matriarca de Seda", "El Corazón Marchito", "Guardiana del Pantano", "Titán de Cristal",
            "El Resonante", "Reina de los Muertos", "Rey de la Fortaleza", "Soberano de Nácar"
        };

        public static AlphaOneContentCatalog Build()
        {
            EnsureFolders();
            var itemAssets = BuildItems();
            var lootAssets = BuildLoot(itemAssets);
            var enemies = BuildEnemies(lootAssets);
            var main = BuildMissions(MainMissionNames, "Main", false, 80);
            var side = BuildMissions(SideMissionNames, "Side", false, 35);
            var repeatable = BuildMissions(RepeatableMissionNames, "Repeatable", true, 25);
            var npcs = BuildNpcs();
            var recipes = BuildRecipes(itemAssets);
            var catalog = GetOrCreate<AlphaOneContentCatalog>(CatalogPath);
            catalog.items = itemAssets.ToArray();
            catalog.mainMissions = main.ToArray();
            catalog.sideMissions = side.ToArray();
            catalog.repeatableMissions = repeatable.ToArray();
            catalog.npcs = npcs.ToArray();
            catalog.enemies = enemies.ToArray();
            catalog.lootTables = lootAssets.ToArray();
            catalog.recipes = recipes.ToArray();
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            return catalog;
        }

        private static List<H11ItemDefinitionAsset> BuildItems()
        {
            var result = new List<H11ItemDefinitionAsset>(150);
            for (var index = 0; index < WeaponNames.Length; index++)
            {
                var item = GetOrCreate<H11ItemDefinitionAsset>(Items + "/weapon-" + (index + 1).ToString("00") + ".asset");
                ConfigureItem(item, "weapon_" + Slug(WeaponNames[index]), WeaponNames[index],
                    ItemCategory.Weapon, RarityFor(index), EquipmentSlot.Weapon, 24 + index * 4, 12 + index * 2,
                    "Arma de la frontera, equilibrada para una expedición real.");
                result.Add(item);
            }

            for (var index = 0; index < EquipmentNames.Length; index++)
            {
                var item = GetOrCreate<H11ItemDefinitionAsset>(Items + "/equipment-" + (index + 1).ToString("00") + ".asset");
                var slot = index < 5 ? EquipmentSlot.Helmet : index < 10 ? EquipmentSlot.Armor
                    : index < 15 ? EquipmentSlot.Gloves : index < 20 ? EquipmentSlot.Boots
                    : index < 23 ? EquipmentSlot.Shield : index < 25 ? EquipmentSlot.Amulet
                    : index < 28 ? EquipmentSlot.Ring : EquipmentSlot.Relic;
                ConfigureItem(item, "equipment_" + Slug(EquipmentNames[index]), EquipmentNames[index],
                    index >= 23 ? ItemCategory.Misc : ItemCategory.Armor, RarityFor(index + 1), slot,
                    30 + index * 5, 15 + index * 2, "Equipo que cambia la silueta y la resistencia del aventurero.");
                result.Add(item);
            }

            AddSimpleItems(result, ConsumableNames, "consumable", ItemCategory.Consumable, 10, 5);
            AddSimpleItems(result, MaterialNames, "material", ItemCategory.Material, 4, 2, 20);
            AddSimpleItems(result, QuestItemNames, "quest", ItemCategory.Misc, 0, 0);
            AddSimpleItems(result, SpecialItemNames, "special", ItemCategory.Misc, 60, 30);
            return result;
        }

        private static void AddSimpleItems(List<H11ItemDefinitionAsset> result, string[] names, string prefix,
            ItemCategory category, int buyPrice, int sellPrice, int maxStack = 10)
        {
            for (var index = 0; index < names.Length; index++)
            {
                var item = GetOrCreate<H11ItemDefinitionAsset>(Items + "/" + prefix + "-" + (index + 1).ToString("00") + ".asset");
                ConfigureItem(item, prefix + "_" + Slug(names[index]), names[index], category,
                    RarityFor(index + 2), EquipmentSlot.Helmet, buyPrice + index * 2, sellPrice + index,
                    "Recurso con un uso claro dentro de la vida de Lumbre de Nácar.", maxStack);
                result.Add(item);
            }
        }

        private static void ConfigureItem(H11ItemDefinitionAsset item, string id, string name,
            ItemCategory category, ItemRarity rarity, EquipmentSlot slot, int buy, int sell,
            string description, int maxStack = 1)
        {
            item.itemId = id;
            item.displayName = name;
            item.category = category;
            item.rarity = rarity;
            item.maxStack = Mathf.Max(1, maxStack);
            item.equipmentSlot = category == ItemCategory.Weapon || category == ItemCategory.Armor
                || name.Contains("Reliquia") || name.Contains("Amuleto") || name.Contains("Anillo")
                ? (int)slot
                : -1;
            item.buyPrice = Mathf.Max(0, buy);
            item.sellPrice = Mathf.Max(0, sell);
            item.description = description;
            EditorUtility.SetDirty(item);
        }

        private static List<H11LootTableAsset> BuildLoot(List<H11ItemDefinitionAsset> items)
        {
            var result = new List<H11LootTableAsset>();
            for (var index = 0; index < EnemyNames.Length + BossNames.Length; index++)
            {
                var table = GetOrCreate<H11LootTableAsset>(Loot + "/loot-" + (index + 1).ToString("00") + ".asset");
                var item = items[(index * 7 + 3) % items.Count];
                table.entries = new[]
                {
                    new H11LootEntryAsset { itemId = "gold", quantity = 8 + index * 3, probability = 1f },
                    new H11LootEntryAsset { itemId = item.itemId, quantity = 1, probability = index >= EnemyNames.Length ? 0.9f : 0.35f }
                };
                EditorUtility.SetDirty(table);
                result.Add(table);
            }

            return result;
        }

        private static List<H11EnemyDefinitionAsset> BuildEnemies(List<H11LootTableAsset> loot)
        {
            var result = new List<H11EnemyDefinitionAsset>();
            for (var index = 0; index < EnemyNames.Length; index++)
            {
                var enemy = GetOrCreate<H11EnemyDefinitionAsset>(Enemies + "/enemy-" + (index + 1).ToString("00") + ".asset");
                enemy.enemyId = "enemy_" + Slug(EnemyNames[index]);
                enemy.displayName = EnemyNames[index];
                enemy.combatantKind = KindFor(index);
                enemy.maxHealth = 45 + index * 9;
                enemy.damage = 7 + index * 2;
                enemy.movementSpeed = 0.75f + (index % 5) * 0.2f;
                enemy.detectionRange = 4.5f + (index % 4) * 0.6f;
                enemy.attackRange = index % 3 == 0 ? 1.1f : 1.6f;
                enemy.attackCooldown = 0.9f + (index % 4) * 0.25f;
                enemy.experience = 12 + index * 4;
                enemy.patrolRadius = 2f + index % 4;
                enemy.patrolInterval = 1.8f + index % 3;
                enemy.behaviorProfile = new[] { "MeleeChase", "Ranged", "Caster", "Charger", "Tank", "Swarm", "Ambush", "Patrol", "Sentinel" }[index % 9];
                enemy.abilityName = index % 3 == 0 ? "Embate" : index % 3 == 1 ? "Mordida" : "Pulso elemental";
                enemy.zoneId = ZoneForEnemy(index);
                enemy.defense = Mathf.Min(0.65f, 0.04f + index * 0.015f);
                enemy.isBoss = false;
                enemy.lootTable = loot[index];
                EditorUtility.SetDirty(enemy);
                result.Add(enemy);
            }

            for (var index = 0; index < BossNames.Length; index++)
            {
                var boss = GetOrCreate<H11EnemyDefinitionAsset>(Enemies + "/boss-" + (index + 1).ToString("00") + ".asset");
                boss.enemyId = "boss_" + Slug(BossNames[index]);
                boss.displayName = BossNames[index];
                boss.combatantKind = CombatantKind.Boss;
                boss.maxHealth = 550 + index * 130;
                boss.damage = 28 + index * 7;
                boss.movementSpeed = 0.55f + index * 0.04f;
                boss.detectionRange = 8f;
                boss.attackRange = 2.2f;
                boss.attackCooldown = 1.4f;
                boss.experience = 300 + index * 80;
                boss.patrolRadius = 1f;
                boss.patrolInterval = 4f;
                boss.behaviorProfile = "BossTelegraphPhase";
                boss.abilityName = index % 2 == 0 ? "Golpe de área telegrafiado" : "Onda de resonancia";
                boss.zoneId = ZoneForBoss(index);
                boss.defense = 0.25f + index * 0.02f;
                boss.isBoss = true;
                boss.lootTable = loot[EnemyNames.Length + index];
                EditorUtility.SetDirty(boss);
                result.Add(boss);
            }

            return result;
        }

        private static List<H11MissionDefinitionAsset> BuildMissions(string[] names, string category,
            bool repeatable, int rewardBase)
        {
            var result = new List<H11MissionDefinitionAsset>();
            for (var index = 0; index < names.Length; index++)
            {
                var prefix = category == "Main" ? "main" : category == "Side" ? "side" : "repeat";
                var mission = GetOrCreate<H11MissionDefinitionAsset>(Missions + "/" + prefix + "-" + (index + 1).ToString("00") + ".asset");
                mission.missionId = prefix + "_" + (index + 1).ToString("00");
                mission.title = names[index];
                mission.description = MissionDescription(names[index], category);
                mission.objectives = new[]
                {
                    new H11MissionObjectiveAsset
                    {
                        type = index % 4 == 0 ? MissionObjectiveType.TalkToNpc
                            : index % 4 == 1 ? MissionObjectiveType.VisitZone
                            : index % 4 == 2 ? MissionObjectiveType.DefeatEnemy
                            : MissionObjectiveType.CollectItem,
                        targetId = index % 4 == 0 ? "npc_nara_velaquieta"
                            : index % 4 == 1 ? SceneForMission(index)
                            : index % 4 == 2 ? "enemy_lobo_gris"
                            : "material_madera_de_sauce",
                        requiredAmount = index % 4 == 2 ? 3 : 1
                    }
                };
                mission.experienceReward = rewardBase + index * 5;
                mission.goldReward = 12 + index * 3;
                mission.rewardItemId = index % 5 == 0 ? "special_reliquia_del_bastion" : "consumable_pocion_menor";
                mission.category = category;
                mission.repeatable = repeatable;
                mission.prerequisiteMissionId = category == "Main" && index > 0 ? "main_" + index.ToString("00") : string.Empty;
                EditorUtility.SetDirty(mission);
                result.Add(mission);
            }

            return result;
        }

        private static List<H11NpcDefinition> BuildNpcs()
        {
            var result = new List<H11NpcDefinition>();
            for (var index = 0; index < NpcNames.Length; index++)
            {
                var npc = GetOrCreate<H11NpcDefinition>(Npcs + "/npc-" + (index + 1).ToString("00") + ".asset");
                npc.npcId = "npc_" + Slug(NpcNames[index]);
                npc.displayName = NpcNames[index];
                npc.role = NpcRoles[index];
                npc.iconGlyph = index % 3 == 0 ? "✦" : index % 3 == 1 ? "◆" : "✚";
                npc.dialogue = DialogueFor(NpcNames[index], NpcRoles[index]);
                npc.greetingDialogue = npc.dialogue;
                npc.activeMissionDialogue = "El encargo sigue abierto. La frontera necesita pasos firmes.";
                npc.completedMissionDialogue = "Tu ayuda cambia este lugar. Recibe lo que ganaste.";
                npc.missionIds = new[] { "main_" + (index % MainMissionNames.Length + 1).ToString("00") };
                EditorUtility.SetDirty(npc);
                result.Add(npc);
            }

            return result;
        }

        private static List<Alpha09CraftingRecipeAsset> BuildRecipes(List<H11ItemDefinitionAsset> items)
        {
            var result = new List<Alpha09CraftingRecipeAsset>();
            for (var index = 0; index < 30; index++)
            {
                var recipe = GetOrCreate<Alpha09CraftingRecipeAsset>(Recipes + "/recipe-" + (index + 1).ToString("00") + ".asset");
                recipe.recipeId = "recipe_" + (index + 1).ToString("00");
                recipe.displayName = new[] { "Forjar", "Destilar", "Cocinar" }[index % 3] + " " + items[(index * 5) % items.Count].displayName;
                recipe.outputItemId = items[index % 30].itemId;
                recipe.outputQuantity = 1;
                recipe.ingredients = new[]
                {
                    new Alpha09CraftingIngredientAsset { itemId = items[80 + (index * 2) % 40].itemId, quantity = 2 },
                    new Alpha09CraftingIngredientAsset { itemId = items[80 + (index * 2 + 1) % 40].itemId, quantity = 1 }
                };
                EditorUtility.SetDirty(recipe);
                result.Add(recipe);
            }

            return result;
        }

        private static T GetOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null)
            {
                return asset;
            }

            EnsureFolders(path.Substring(0, path.LastIndexOf('/')));
            asset = ScriptableObject.CreateInstance<T>();
            asset.name = path.Substring(path.LastIndexOf('/') + 1).Replace(".asset", string.Empty);
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        private static ItemRarity RarityFor(int index)
        {
            return (ItemRarity)(index % 5);
        }

        private static CombatantKind KindFor(int index)
        {
            if (index == 0 || index == 5 || index == 6) return CombatantKind.Lobo;
            if (index == 1 || index == 3 || index == 8 || index == 14) return CombatantKind.Spider;
            if (index == 2) return CombatantKind.Mordeluz;
            if (index == 11 || index == 22) return CombatantKind.Spirit;
            if (index == 15 || index == 17) return CombatantKind.Golem;
            if (index == 16 || index == 20) return CombatantKind.Bat;
            if (index == 21) return CombatantKind.MordeluzResonante;
            if (index == 24) return CombatantKind.DarkKnight;
            return index % 2 == 0 ? CombatantKind.Demon : CombatantKind.Zombie;
        }

        private static string ZoneForEnemy(int index)
        {
            if (index < 5) return "World_Forest";
            if (index < 10) return "World_DeepForest";
            if (index < 15) return "World_Swamp";
            if (index < 20) return "World_Mines";
            if (index < 24) return "World_Caves";
            return "World_Fortress";
        }

        private static string ZoneForBoss(int index)
        {
            return new[] { "World_Forest", "World_DeepForest", "World_Swamp", "World_Mines",
                "Dungeon_ResonantDepths", "Dungeon_ForgottenCrypt", "World_Fortress", "Dungeon_NacreTemple" }[index];
        }

        private static string SceneForMission(int index)
        {
            return new[] { "World_Bastion", "World_Forest", "World_DeepForest", "World_Mines", "World_Caves", "World_Cemetery" }[index % 6];
        }

        private static string MissionDescription(string title, string category)
        {
            return category == "Main"
                ? $"Sigue la historia de Lumbre de Nácar: {title}. Habla, explora y toma decisiones en la frontera."
                : $"Una tarea con consecuencias visibles para la comunidad: {title}.";
        }

        private static string DialogueFor(string name, H11NpcRole role)
        {
            switch (role)
            {
                case H11NpcRole.Blacksmith: return $"Soy {name}. El metal recuerda cada golpe; tráeme materiales y te devolveré una herramienta digna.";
                case H11NpcRole.Merchant: return $"{name} al habla. Todo lo que vendo ha llegado por caminos que no aparecen en los mapas.";
                case H11NpcRole.Healer: return $"Descansa, {name}. Las heridas de esta frontera se curan con paciencia y hierbas limpias.";
                case H11NpcRole.Guard: return $"Soy {name}. Más allá de la puerta, cada sombra puede esconder una historia o un colmillo.";
                case H11NpcRole.Explorer: return $"{name} ha recorrido senderos que todavía no tienen nombre. Pregunta y te señalaré una ruta segura.";
                default: return $"Saludos, viajero. Soy {name}; este lugar es pequeño, pero sus problemas no lo son.";
            }
        }

        private static string Slug(string value)
        {
            var result = value.ToLowerInvariant();
            var replacements = new[] { "á", "é", "í", "ó", "ú", "ñ", "ü" };
            var ascii = new[] { "a", "e", "i", "o", "u", "n", "u" };
            for (var index = 0; index < replacements.Length; index++)
            {
                result = result.Replace(replacements[index], ascii[index]);
            }

            return result.Replace(" ", "_").Replace("·", "").Replace("-", "_");
        }

        private static void EnsureFolders(string path = Root)
        {
            if (AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            var slash = path.LastIndexOf('/');
            var parent = path.Substring(0, slash);
            var folder = path.Substring(slash + 1);
            EnsureFolders(parent);
            AssetDatabase.CreateFolder(parent, folder);
        }
    }
}
