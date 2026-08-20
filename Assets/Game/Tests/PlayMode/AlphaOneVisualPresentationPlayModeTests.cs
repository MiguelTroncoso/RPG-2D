using System.Collections;
using Lumbre.Game.Client.AlphaOne;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Lumbre.Game.Tests.PlayMode
{
    public sealed class AlphaOneVisualPresentationPlayModeTests
    {
        [UnityTest]
        public IEnumerator CharacterSelectShowsClassPreviews()
        {
            SceneManager.LoadScene("CharacterSelect", LoadSceneMode.Single);
            yield return null;
            yield return null;

            Assert.IsNotNull(Object.FindFirstObjectByType<AlphaOneCharacterSelectController>());
            Assert.GreaterOrEqual(Object.FindObjectsByType<Image>(FindObjectsSortMode.None).Length, 5);
            Assert.IsNotNull(GameObject.Find("SelectedPreview"));
        }

        [UnityTest]
        public IEnumerator BastionShowsWorldArtHudAndNamedActors()
        {
            SceneManager.LoadScene("World_Bastion", LoadSceneMode.Single);
            yield return null;
            yield return null;
            yield return null;

            Assert.Greater(Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Length, 12);
            Assert.IsNotNull(Object.FindFirstObjectByType<AlphaOneWorldHud>());
            Assert.IsNotNull(GameObject.Find("Minimap"));
            Assert.IsNotNull(GameObject.Find("HealthBar"));
            Assert.Greater(Object.FindObjectsByType<TextMesh>(FindObjectsSortMode.None).Length, 0);
        }
    }
}
