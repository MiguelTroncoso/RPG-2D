using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Lumbre.Game.Client.Camera;
using Lumbre.Game.Client.AlphaOne;
using Lumbre.Game.Client.Combat;
using Lumbre.Game.Client.Missions;
using Lumbre.Game.Client.NPC;
using Lumbre.Game.Client.Player;
using Lumbre.Game.Client.Progression;
using Lumbre.Game.Client.Presentation;
using Lumbre.Game.Client.UI;
using Lumbre.Game.Client.World;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lumbre.Game.Editor
{
    /// <summary>
    /// Fails editor validation when a scene contains runtime state that can
    /// make Unity's managed object transfer unstable on Android.
    /// </summary>
    public static class AndroidSerializationGuard
    {
        private const string ClientNamespacePrefix = "Lumbre.Game.Client";

        private static readonly RuntimeFieldRule[] RuntimeFields =
        {
            Rule<H3CinemachineFollowTarget>("target"),
            Rule<H3PlayerController>("inputReader"),
            Rule<H4PlayerCombatController>("inputReader", "attacker", "health"),
            Rule<H4BPlayerAbilityController>("inputReader", "combatController", "health", "feedback"),
            Rule<MordeluzController>("target", "health", "attacker"),
            Rule<H11EnemyController>("target", "health", "attacker"),
            Rule<H11EnemyEventBridge>("enemy", "worldRuntime"),
            Rule<H11EnemyRespawnPool>("members"),
            Rule<H5CombatEventBridge>("runtime"),
            Rule<H5MissionHud>("runtime", "nara", "player", "inputReader"),
            Rule<H5NaraController>("runtime"),
            Rule<H5PlayerMissionController>("inputReader", "runtime", "nara"),
            Rule<H11NpcController>("worldRuntime"),
            Rule<H11PlayerInteractionController>("inputReader"),
            Rule<H6ProgressionRuntime>("missionRuntime", "playerController"),
            Rule<H7AudioFeedback>("player"),
            Rule<H11RpgHud>("worldRuntime", "interactionController", "alphaRuntime"),
            Rule<Alpha09Hud>("runtime"),
            Rule<Alpha09Checkpoint>("runtime"),
            Rule<Alpha09ZoneArea>("runtime"),
            Rule<Alpha09WorldRuntime>("worldRuntime"),
            Rule<H11WorldRuntime>("legacyMissionRuntime"),
            Rule<H11ZoneTrigger>("worldRuntime"),
            Rule<AlphaOneWorldCompositionRoot>("worldRuntime", "sceneRuntime"),
            Rule<AlphaOnePlayerController>("inputReader", "body", "currentVelocity", "lookDirection", "sceneRuntime"),
            Rule<AlphaOneClassVisual>("target"),
            Rule<AlphaOnePortal>("travelStarted"),
            Rule<AlphaOneNpcActor>("legacyController", "worldRuntime"),
            Rule<AlphaOneInteractionController>("inputReader", "lastNpc"),
            Rule<AlphaOneWorldHud>("statusText", "questText", "bossText", "overlay", "overlayText", "catalog", "shopNpc"),
            Rule<AlphaOneDialogueController>("panel", "speakerText", "bodyText", "continueButton", "acceptButton", "rejectButton", "currentNpc", "currentInteractor"),
            Rule<AlphaOneCheckpointActor>("activated")
            ,Rule<AlphaOneEnemyRewardBridge>("enemy", "published"),
            Rule<AlphaOneSafeArea>("rect", "lastSafeArea", "lastScreenSize")
        };

        public static string LastReport { get; private set; } = string.Empty;

        public static void ValidateScene(string scenePath)
        {
            if (string.IsNullOrWhiteSpace(scenePath) || !File.Exists(scenePath))
            {
                throw new InvalidOperationException(
                    "AndroidSerializationGuard: scene file does not exist: " + scenePath);
            }

            var sceneText = File.ReadAllText(scenePath);
            var forbiddenMarkers = new[]
            {
                "managedReferencesRegistry",
                "m_ManagedReferences",
                "SerializedManagedReference"
            };
            var markerHits = forbiddenMarkers
                .Where(sceneText.Contains)
                .ToArray();
            if (markerHits.Length > 0)
            {
                throw new InvalidOperationException(
                    "AndroidSerializationGuard: forbidden managed-reference data found in "
                    + scenePath + ": " + string.Join(", ", markerHits));
            }

            var scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || !string.Equals(scene.path, scenePath, StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    "AndroidSerializationGuard: active scene does not match " + scenePath);
            }

            var errors = new List<string>();
            var gameObjectCount = 0;
            var monoBehaviourCount = 0;
            var managedReferenceCount = 0;
            var missingScriptCount = 0;
            var duplicateCount = 0;

            foreach (var root in scene.GetRootGameObjects())
            {
                ValidateGameObject(root, errors, ref gameObjectCount, ref monoBehaviourCount,
                    ref managedReferenceCount, ref missingScriptCount, ref duplicateCount);
            }

            var runtimeFieldCount = 0;
            foreach (var rule in RuntimeFields)
            {
                var type = rule.ComponentType;
                foreach (var fieldName in rule.FieldNames)
                {
                    var field = type.GetField(fieldName,
                        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                    if (field == null)
                    {
                        errors.Add($"Runtime field rule points to missing field {type.FullName}.{fieldName}");
                        continue;
                    }

                    runtimeFieldCount++;
                    if (IsUnitySerialized(field))
                    {
                        errors.Add($"Runtime field is still serializable: {type.FullName}.{fieldName}");
                    }
                }
            }

            if (errors.Count > 0)
            {
                throw new InvalidOperationException(
                    "AndroidSerializationGuard failed:\n- " + string.Join("\n- ", errors));
            }

            LastReport = string.Format(
                "AndroidSerializationGuard passed: scene={0}, gameObjects={1}, "
                + "monoBehaviours={2}, runtimeFields={3}, managedReferences={4}, "
                + "missingScripts={5}, duplicateComponents={6}",
                scenePath, gameObjectCount, monoBehaviourCount, runtimeFieldCount,
                managedReferenceCount, missingScriptCount, duplicateCount);
            Debug.Log(LastReport);
        }

        private static void ValidateGameObject(GameObject gameObject, List<string> errors,
            ref int gameObjectCount, ref int monoBehaviourCount, ref int managedReferenceCount,
            ref int missingScriptCount, ref int duplicateCount)
        {
            gameObjectCount++;
            var components = gameObject.GetComponents<Component>();
            var customTypes = new Dictionary<Type, int>();
            foreach (var component in components)
            {
                if (component == null)
                {
                    missingScriptCount++;
                    errors.Add($"Missing Script on GameObject '{GetHierarchyPath(gameObject)}'");
                    continue;
                }

                if (!(component is MonoBehaviour monoBehaviour)
                    || !IsProjectComponent(monoBehaviour.GetType()))
                {
                    continue;
                }

                monoBehaviourCount++;
                var componentType = monoBehaviour.GetType();
                customTypes.TryGetValue(componentType, out var typeCount);
                customTypes[componentType] = typeCount + 1;

                try
                {
                    var serializedObject = new SerializedObject(monoBehaviour);
                    var property = serializedObject.GetIterator();
                    while (property.NextVisible(true))
                    {
                        if (property.propertyType == SerializedPropertyType.ManagedReference)
                        {
                            managedReferenceCount++;
                            errors.Add($"Managed reference on {componentType.FullName} at "
                                + $"'{GetHierarchyPath(gameObject)}.{property.name}'");
                        }
                    }
                }
                catch (Exception exception)
                {
                    errors.Add($"Could not inspect serialized data on {componentType.FullName} "
                        + $"at '{GetHierarchyPath(gameObject)}': {exception.Message}");
                }
            }

            foreach (var pair in customTypes.Where(pair => pair.Value > 1))
            {
                duplicateCount += pair.Value - 1;
                errors.Add($"Duplicate component {pair.Key.FullName} x{pair.Value} on "
                    + $"'{GetHierarchyPath(gameObject)}'");
            }

            foreach (Transform child in gameObject.transform)
            {
                ValidateGameObject(child.gameObject, errors, ref gameObjectCount,
                    ref monoBehaviourCount, ref managedReferenceCount, ref missingScriptCount,
                    ref duplicateCount);
            }
        }

        private static bool IsProjectComponent(Type type)
        {
            return type.Namespace != null
                && type.Namespace.StartsWith(ClientNamespacePrefix, StringComparison.Ordinal);
        }

        private static bool IsUnitySerialized(FieldInfo field)
        {
            if (field.IsStatic || field.IsInitOnly || field.IsNotSerialized)
            {
                return false;
            }

            return field.IsPublic
                || field.GetCustomAttribute<SerializeField>() != null
                || field.GetCustomAttribute<SerializeReference>() != null;
        }

        private static string GetHierarchyPath(GameObject gameObject)
        {
            var names = new Stack<string>();
            var current = gameObject.transform;
            while (current != null)
            {
                names.Push(current.name);
                current = current.parent;
            }

            return string.Join("/", names);
        }

        private static RuntimeFieldRule Rule<T>(params string[] fieldNames)
        {
            return new RuntimeFieldRule(typeof(T), fieldNames);
        }

        private sealed class RuntimeFieldRule
        {
            public RuntimeFieldRule(Type componentType, string[] fieldNames)
            {
                ComponentType = componentType;
                FieldNames = fieldNames;
            }

            public Type ComponentType { get; }
            public string[] FieldNames { get; }
        }
    }
}
