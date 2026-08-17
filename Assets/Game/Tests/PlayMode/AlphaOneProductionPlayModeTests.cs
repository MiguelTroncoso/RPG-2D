using System.Collections;
using Lumbre.Game.Client.AlphaOne;
using Lumbre.Game.Client.Combat;
using Lumbre.Game.Client.World;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.Tilemaps;

namespace Lumbre.Game.Tests.PlayMode
{
    public sealed class AlphaOneProductionPlayModeTests
    {
        [UnityTest]
        public IEnumerator MainMenuLoadsProductionFlow()
        {
            SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
            yield return null;
            yield return null;

            Assert.IsNotNull(Object.FindFirstObjectByType<AlphaOneMainMenuController>());
            Assert.IsNotNull(Object.FindFirstObjectByType<Canvas>());
        }

        [UnityTest]
        public IEnumerator BastionLoadsWorldPlayerCombatAndTilemaps()
        {
            SceneManager.LoadScene("World_Bastion", LoadSceneMode.Single);
            yield return null;
            yield return null;
            yield return null;

            Assert.IsNotNull(Object.FindFirstObjectByType<AlphaOneSceneRuntime>());
            Assert.IsNotNull(Object.FindFirstObjectByType<AlphaOneWorldCompositionRoot>());
            Assert.IsNotNull(GameObject.FindWithTag("Player"));
            Assert.IsNotNull(GameObject.FindWithTag("Player").GetComponent<H4CombatHealth>());
            Assert.GreaterOrEqual(Object.FindObjectsByType<Tilemap>(FindObjectsSortMode.None).Length, 2);
            Assert.GreaterOrEqual(Object.FindObjectsByType<AlphaOneNpcActor>(FindObjectsSortMode.None).Length, 1);
        }
    }
}
