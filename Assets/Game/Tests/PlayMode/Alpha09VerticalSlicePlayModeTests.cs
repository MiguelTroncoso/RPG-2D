using System.Collections;
using System.Linq;
using Lumbre.Game.Client.Combat;
using Lumbre.Game.Client.NPC;
using Lumbre.Game.Client.UI;
using Lumbre.Game.Client.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Lumbre.Game.Tests.PlayMode
{
    public sealed class Alpha09VerticalSlicePlayModeTests
    {
        [UnityTest]
        public IEnumerator Alpha09SceneContainsConfiguredWorldContent()
        {
            SceneManager.LoadScene("VerticalSlice", LoadSceneMode.Single);
            yield return null;
            yield return null;

            var world = Object.FindFirstObjectByType<H11WorldRuntime>();
            var alpha = Object.FindFirstObjectByType<Alpha09WorldRuntime>();
            Assert.IsNotNull(world);
            Assert.IsNotNull(alpha);
            Assert.AreEqual(40, world.Inventory.Capacity);
            Assert.AreEqual(75, world.Wallet.Balance);
            Assert.GreaterOrEqual(Object.FindObjectsByType<H11NpcController>(FindObjectsSortMode.None).Length, 14);
            var enemies = Object.FindObjectsByType<H11EnemyController>(FindObjectsSortMode.None);
            Assert.GreaterOrEqual(enemies.Length, 20);
            Assert.GreaterOrEqual(enemies.Count(enemy => enemy.Definition != null
                && enemy.Definition.combatantKind == Lumbre.Game.Domain.Events.CombatantKind.MiniBoss), 3);
            Assert.GreaterOrEqual(enemies.Count(enemy => enemy.Definition != null && enemy.Definition.isBoss), 3);
            Assert.GreaterOrEqual(Object.FindObjectsByType<H11ZoneTrigger>(FindObjectsSortMode.None).Length, 14);
            Assert.GreaterOrEqual(alpha.Recipes.Count, 6);
            Assert.IsTrue(world.Inventory.TryGet("alpha-item-011", out _));
            Assert.IsTrue(world.Inventory.TryGet("blue-crystal", out _));
            Assert.IsNotNull(Object.FindFirstObjectByType<Alpha09Hud>());
        }

        [UnityTest]
        public IEnumerator Alpha09SceneUsesNamedZonesAndOperationsPanel()
        {
            SceneManager.LoadScene("VerticalSlice", LoadSceneMode.Single);
            yield return null;
            yield return null;

            var alpha = Object.FindFirstObjectByType<Alpha09WorldRuntime>();
            var hud = Object.FindFirstObjectByType<H11RpgHud>();
            Assert.IsNotNull(alpha);
            Assert.IsNotNull(hud);
            Assert.IsNotNull(hud.transform.Find("OperationsPanel"));
            Assert.AreEqual("Bastión", Alpha09WorldRuntime.GetZoneDisplayName("Bastion"));
            Assert.AreEqual("Bosque Profundo", Alpha09WorldRuntime.GetZoneDisplayName("DeepForest"));
            Assert.GreaterOrEqual(alpha.UnlockedMaps.Count, 1);
        }

        [UnityTest]
        public IEnumerator Alpha09WorldRuntimeUnlocksZonesAndPersistsCheckpointState()
        {
            SceneManager.LoadScene("VerticalSlice", LoadSceneMode.Single);
            yield return null;
            yield return null;

            var alpha = Object.FindFirstObjectByType<Alpha09WorldRuntime>();
            Assert.IsNotNull(alpha);
            alpha.EnterZone("DeepForest", "Verde");
            alpha.RegisterCheckpoint("DeepForest:checkpoint");
            Assert.AreEqual("DeepForest", alpha.CurrentZoneId);
            Assert.AreEqual("Verde", alpha.CurrentClimate);
            Assert.AreEqual("DeepForest:checkpoint", alpha.CurrentCheckpointId);
            Assert.IsTrue(alpha.UnlockedMaps.Contains("DeepForest"));
        }
    }
}
