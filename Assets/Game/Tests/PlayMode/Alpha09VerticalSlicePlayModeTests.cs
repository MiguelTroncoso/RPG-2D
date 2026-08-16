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
            Assert.GreaterOrEqual(Object.FindObjectsByType<H11EnemyController>(FindObjectsSortMode.None).Length, 14);
            Assert.GreaterOrEqual(Object.FindObjectsByType<H11ZoneTrigger>(FindObjectsSortMode.None).Length, 14);
            Assert.GreaterOrEqual(alpha.Recipes.Count, 6);
            Assert.IsNotNull(Object.FindFirstObjectByType<Alpha09Hud>());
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
