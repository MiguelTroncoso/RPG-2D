using System.Collections;
using Lumbre.Game.Client.Combat;
using Lumbre.Game.Client.NPC;
using Lumbre.Game.Client.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Lumbre.Game.Tests.PlayMode
{
    public sealed class Sprint2VerticalSlicePlayModeTests
    {
        [UnityTest]
        public IEnumerator VerticalSliceContainsLivingWorldSystems()
        {
            SceneManager.LoadScene("VerticalSlice", LoadSceneMode.Single);
            yield return null;
            yield return null;

            var world = Object.FindFirstObjectByType<H11WorldRuntime>();
            Assert.IsNotNull(world);
            Assert.AreEqual(75, world.Wallet.Balance);
            Assert.AreEqual(40, world.Inventory.Capacity);
            Assert.GreaterOrEqual(Object.FindObjectsByType<H11NpcController>(FindObjectsSortMode.None).Length, 6);
            Assert.GreaterOrEqual(Object.FindObjectsByType<H11EnemyController>(FindObjectsSortMode.None).Length, 3);
            Assert.GreaterOrEqual(Object.FindObjectsByType<H11ZoneTrigger>(FindObjectsSortMode.None).Length, 5);
        }

        [UnityTest]
        public IEnumerator WorldRuntimeCanAcceptMultipleMissionDefinitions()
        {
            SceneManager.LoadScene("VerticalSlice", LoadSceneMode.Single);
            yield return null;
            yield return null;

            var world = Object.FindFirstObjectByType<H11WorldRuntime>();
            Assert.IsTrue(world.TryAcceptMission("mission-frontier"));
            Assert.IsTrue(world.TryAcceptMission("mission-forge"));
            Assert.AreEqual(2, world.MissionLog.Snapshots.Count);
        }
    }
}
