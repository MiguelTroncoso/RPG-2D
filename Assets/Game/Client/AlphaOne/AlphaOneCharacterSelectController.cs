using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Lumbre.Game.Client.AlphaOne
{
    public sealed class AlphaOneCharacterSelectController : MonoBehaviour
    {
        [System.NonSerialized] private InputField nameField;
        [System.NonSerialized] private string selectedClass = "guardian";
        [System.NonSerialized] private Text selectedText;
        [System.NonSerialized] private Image selectedPreview;

        private void Awake()
        {
            BuildUi();
        }

        private void SelectClass(string classId, string displayName)
        {
            selectedClass = classId;
            selectedText.text = "Arquetipo elegido: " + displayName;
            if (selectedPreview != null)
            {
                selectedPreview.sprite = CreateClassPreview(classId);
            }
        }

        private void StartGame()
        {
            var starterItem = selectedClass == "ranger" ? "weapon_vela_bow"
                : selectedClass == "arcanist" ? "weapon_nacre_staff"
                : selectedClass == "stalker" ? "weapon_shadow_dagger"
                : "weapon_ember_sword";
            AlphaOneSessionRuntime.Ensure().NewGame(nameField.text, selectedClass, starterItem);
            SceneManager.LoadScene(AlphaOneSceneRuntimeName.StartingScene);
        }

        private void BuildUi()
        {
            var canvas = AlphaOneUiFactory.CreateCanvas("CharacterSelectCanvas", 10);
            var root = AlphaOneUiFactory.CreatePanel(canvas.transform, "Root",
                new Vector2(0.04f, 0.05f), new Vector2(0.96f, 0.95f), new Color(0.035f, 0.08f, 0.13f, 1f));
            var title = AlphaOneUiFactory.CreateText(root.transform, "Title", "ELIGE TU CAMINO",
                new Vector2(0.15f, 0.84f), new Vector2(0.85f, 0.95f), 42,
                new Color(1f, 0.78f, 0.28f, 1f));
            title.alignment = TextAnchor.MiddleCenter;
            nameField = AlphaOneUiFactory.CreateInputField(root.transform, "Name", "Nombre del aventurero",
                new Vector2(0.3f, 0.75f), new Vector2(0.7f, 0.82f));
            selectedText = AlphaOneUiFactory.CreateText(root.transform, "Selected", "Arquetipo elegido: Guardián de Brasa",
                new Vector2(0.27f, 0.03f), new Vector2(0.75f, 0.1f), 20, Color.white);
            selectedText.alignment = TextAnchor.MiddleCenter;
            selectedPreview = AlphaOneUiFactory.CreateImage(root.transform, "SelectedPreview",
                CreateClassPreview("guardian"), new Vector2(0.08f, 0.04f), new Vector2(0.2f, 0.23f), true);

            CreateClassCard(root.transform, "GUARDIÁN DE BRASA", "Espada · escudo · defensa", "guardian",
                new Vector2(0.08f, 0.42f), new Vector2(0.28f, 0.7f));
            CreateClassCard(root.transform, "EXPLORADOR VELA", "Arco · movilidad · precisión", "ranger",
                new Vector2(0.3f, 0.42f), new Vector2(0.5f, 0.7f));
            CreateClassCard(root.transform, "ARCANISTA DE NÁCAR", "Magia · proyectiles · área", "arcanist",
                new Vector2(0.52f, 0.42f), new Vector2(0.72f, 0.7f));
            CreateClassCard(root.transform, "ACECHADOR UMBRÍO", "Dagas · velocidad · crítico", "stalker",
                new Vector2(0.74f, 0.42f), new Vector2(0.94f, 0.7f));
            AlphaOneUiFactory.CreateButton(root.transform, "Start", "ENTRAR EN LA FRONTERA",
                new Vector2(0.36f, 0.13f), new Vector2(0.64f, 0.22f), StartGame);
        }

        private void CreateClassCard(Transform parent, string title, string subtitle, string classId,
            Vector2 min, Vector2 max)
        {
            var card = AlphaOneUiFactory.CreatePanel(parent, classId, min, max,
                new Color(0.09f, 0.2f, 0.28f, 1f));
            var cardTitle = AlphaOneUiFactory.CreateText(card.transform, "Title", title,
                new Vector2(0.04f, 0.7f), new Vector2(0.96f, 0.93f), 17, Color.white);
            cardTitle.alignment = TextAnchor.MiddleCenter;
            var main = classId == "guardian" ? new Color(0.12f, 0.32f, 0.58f) :
                classId == "ranger" ? new Color(0.16f, 0.48f, 0.28f) :
                classId == "arcanist" ? new Color(0.32f, 0.18f, 0.62f) : new Color(0.2f, 0.2f, 0.3f);
            var accent = classId == "guardian" ? new Color(0.95f, 0.58f, 0.16f) :
                classId == "ranger" ? new Color(0.92f, 0.8f, 0.28f) :
                classId == "arcanist" ? new Color(0.35f, 0.8f, 0.95f) : new Color(0.76f, 0.22f, 0.42f);
            AlphaOneUiFactory.CreateImage(card.transform, "Preview",
                AlphaOneUiArt.CreateCharacter(classId, main, accent),
                new Vector2(0.2f, 0.31f), new Vector2(0.8f, 0.72f), true);
            var cardSubtitle = AlphaOneUiFactory.CreateText(card.transform, "Subtitle", subtitle,
                new Vector2(0.05f, 0.22f), new Vector2(0.95f, 0.34f), 12,
                new Color(0.68f, 0.82f, 0.9f, 1f));
            cardSubtitle.alignment = TextAnchor.MiddleCenter;
            AlphaOneUiFactory.CreateButton(card.transform, "Select", "ELEGIR", new Vector2(0.18f, 0.05f),
                new Vector2(0.82f, 0.22f), () => SelectClass(classId, title));
        }

        private static Sprite CreateClassPreview(string classId)
        {
            var main = classId == "guardian" ? new Color(0.12f, 0.32f, 0.58f) :
                classId == "ranger" ? new Color(0.16f, 0.48f, 0.28f) :
                classId == "arcanist" ? new Color(0.32f, 0.18f, 0.62f) : new Color(0.2f, 0.2f, 0.3f);
            var accent = classId == "guardian" ? new Color(0.95f, 0.58f, 0.16f) :
                classId == "ranger" ? new Color(0.92f, 0.8f, 0.28f) :
                classId == "arcanist" ? new Color(0.35f, 0.8f, 0.95f) : new Color(0.76f, 0.22f, 0.42f);
            return AlphaOneUiArt.CreateCharacter(classId, main, accent);
        }
    }
}
