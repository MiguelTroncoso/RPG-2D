using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Lumbre.Game.Client.AlphaOne
{
    public sealed class AlphaOneMainMenuController : MonoBehaviour
    {
        [System.NonSerialized] private Text statusText;

        private void Awake()
        {
            AlphaOneSessionRuntime.Ensure();
            BuildMenu();
        }

        private void Start()
        {
            statusText.text = AlphaOneSessionRuntime.Ensure().HasSave
                ? "Hay una partida local lista para continuar."
                : "La frontera se abre ante ti.";
        }

        private void ContinueGame()
        {
            var session = AlphaOneSessionRuntime.Ensure();
            if (!session.HasSave)
            {
                SceneManager.LoadScene(AlphaOneSceneRuntimeName.CharacterSelect);
                return;
            }

            session.ContinueGame();
            SceneManager.LoadScene(string.IsNullOrWhiteSpace(session.CurrentScene)
                ? AlphaOneSceneRuntimeName.StartingScene
                : session.CurrentScene);
        }

        private void NewGame()
        {
            SceneManager.LoadScene(AlphaOneSceneRuntimeName.CharacterSelect);
        }

        private void BuildMenu()
        {
            var canvas = AlphaOneUiFactory.CreateCanvas("MainMenuCanvas", 10);
            var background = AlphaOneUiFactory.CreatePanel(canvas.transform, "Backdrop",
                new Vector2(0f, 0f), new Vector2(1f, 1f), new Color(0.025f, 0.06f, 0.11f, 1f));
            var art = AlphaOneUiFactory.CreateImage(background.transform, "WorldArt",
                AlphaOneUiArt.CreateBackdrop(), Vector2.zero, Vector2.one, true);
            art.color = new Color(1f, 1f, 1f, 0.9f);
            art.transform.SetAsFirstSibling();
            AlphaOneUiFactory.CreatePanel(background.transform, "Glow",
                new Vector2(0.08f, 0.12f), new Vector2(0.92f, 0.88f), new Color(0.025f, 0.08f, 0.12f, 0.72f));
            var title = AlphaOneUiFactory.CreateText(background.transform, "Title", "LUMBRE DE NÁCAR",
                new Vector2(0.18f, 0.67f), new Vector2(0.82f, 0.86f), 64, new Color(1f, 0.78f, 0.28f, 1f));
            title.alignment = TextAnchor.MiddleCenter;
            var subtitle = AlphaOneUiFactory.CreateText(background.transform, "Subtitle",
                "Una frontera viva entre brasa, bosque y cristal.", new Vector2(0.2f, 0.59f),
                new Vector2(0.8f, 0.68f), 24, new Color(0.72f, 0.86f, 0.92f, 1f));
            subtitle.alignment = TextAnchor.MiddleCenter;
            statusText = AlphaOneUiFactory.CreateText(background.transform, "Status", string.Empty,
                new Vector2(0.24f, 0.52f), new Vector2(0.76f, 0.59f), 18,
                new Color(0.7f, 0.86f, 0.74f, 1f));
            statusText.alignment = TextAnchor.MiddleCenter;
            AlphaOneUiFactory.CreateButton(background.transform, "Continue", "CONTINUAR",
                new Vector2(0.33f, 0.39f), new Vector2(0.67f, 0.49f), ContinueGame);
            AlphaOneUiFactory.CreateButton(background.transform, "NewGame", "NUEVA PARTIDA",
                new Vector2(0.33f, 0.27f), new Vector2(0.67f, 0.37f), NewGame);
            AlphaOneUiFactory.CreateButton(background.transform, "Options", "OPCIONES",
                new Vector2(0.38f, 0.17f), new Vector2(0.62f, 0.24f),
                () => statusText.text = "Opciones: los ajustes locales estarán disponibles durante la Alpha.");
            AlphaOneUiFactory.CreateText(background.transform, "Version", "ALPHA 1.0 · v1.0.1",
                new Vector2(0.03f, 0.03f), new Vector2(0.35f, 0.08f), 16,
                new Color(0.55f, 0.7f, 0.78f, 1f));
        }
    }

    public static class AlphaOneSceneRuntimeName
    {
        public const string StartingScene = "World_Bastion";
        public const string CharacterSelect = "CharacterSelect";
    }

    internal static class AlphaOneUiFactory
    {
        public static Image CreateImage(Transform parent, string name, Sprite sprite, Vector2 min, Vector2 max,
            bool preserveAspect)
        {
            var imageObject = new GameObject(name);
            imageObject.transform.SetParent(parent, false);
            var rect = imageObject.AddComponent<RectTransform>();
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            var image = imageObject.AddComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = preserveAspect;
            return image;
        }

        public static Canvas CreateCanvas(string name, int sortingOrder)
        {
            var canvasObject = new GameObject(name);
            canvasObject.layer = Lumbre.Game.Domain.Constants.ProjectLayers.PlayerUi;
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();
            return canvas;
        }

        public static GameObject CreatePanel(Transform parent, string name, Vector2 min, Vector2 max,
            Color color)
        {
            var panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            var rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            var image = panel.AddComponent<Image>();
            image.color = color;
            var outline = panel.AddComponent<Outline>();
            outline.effectColor = new Color(0.22f, 0.55f, 0.72f, 0.8f);
            outline.effectDistance = new Vector2(1f, 1f);
            return panel;
        }

        public static Text CreateText(Transform parent, string name, string content, Vector2 min,
            Vector2 max, int size, Color color)
        {
            var textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);
            var rect = textObject.AddComponent<RectTransform>();
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = new Vector2(6f, 4f);
            rect.offsetMax = new Vector2(-6f, -4f);
            var text = textObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.text = content;
            text.fontSize = size;
            text.color = color;
            text.alignment = TextAnchor.MiddleLeft;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            return text;
        }

        public static Button CreateButton(Transform parent, string name, string label, Vector2 min,
            Vector2 max, UnityEngine.Events.UnityAction action)
        {
            var buttonObject = CreatePanel(parent, name, min, max, new Color(0.1f, 0.31f, 0.45f, 1f));
            var button = buttonObject.AddComponent<Button>();
            button.onClick.AddListener(action);
            var text = CreateText(buttonObject.transform, "Label", label, Vector2.zero, Vector2.one, 20,
                Color.white);
            text.alignment = TextAnchor.MiddleCenter;
            return button;
        }

        public static InputField CreateInputField(Transform parent, string name, string placeholder,
            Vector2 min, Vector2 max)
        {
            var inputObject = CreatePanel(parent, name, min, max, new Color(0.04f, 0.12f, 0.18f, 1f));
            var input = inputObject.AddComponent<InputField>();
            var text = CreateText(inputObject.transform, "Text", string.Empty, Vector2.zero, Vector2.one,
                20, Color.white);
            var placeholderText = CreateText(inputObject.transform, "Placeholder", placeholder,
                Vector2.zero, Vector2.one, 20, new Color(0.55f, 0.67f, 0.72f, 1f));
            input.textComponent = text;
            input.placeholder = placeholderText;
            return input;
        }
    }
}
