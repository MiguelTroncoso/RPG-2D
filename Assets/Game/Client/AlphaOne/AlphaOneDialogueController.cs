using UnityEngine;
using UnityEngine.UI;

namespace Lumbre.Game.Client.AlphaOne
{
    public sealed class AlphaOneDialogueController : MonoBehaviour
    {
        [System.NonSerialized] private GameObject panel;
        [System.NonSerialized] private Text speakerText;
        [System.NonSerialized] private Text bodyText;
        [System.NonSerialized] private Image portrait;
        [System.NonSerialized] private Button continueButton;
        [System.NonSerialized] private Button acceptButton;
        [System.NonSerialized] private Button rejectButton;
        [System.NonSerialized] private AlphaOneNpcActor currentNpc;
        [System.NonSerialized] private Transform currentInteractor;

        private void Awake()
        {
            CreatePanel();
        }

        public void Open(AlphaOneNpcActor npc, Transform interactor)
        {
            if (npc == null)
            {
                return;
            }

            currentNpc = npc;
            currentInteractor = interactor;
            var message = npc.Interact(interactor);
            speakerText.text = npc.DisplayName + " · " + npc.RoleLabel;
            bodyText.text = string.IsNullOrWhiteSpace(message) ? npc.Dialogue : message;
            portrait.sprite = AlphaOneUiArt.CreateCharacter("npc-" + npc.NpcId,
                new Color(0.18f, 0.42f, 0.58f), new Color(0.95f, 0.68f, 0.25f));
            continueButton.GetComponentInChildren<Text>().text = npc.OpensShop ? "Continuar / Tienda" : "Continuar";
            acceptButton.gameObject.SetActive(true);
            rejectButton.gameObject.SetActive(true);
            panel.SetActive(true);
        }

        public void OpenMessage(string title, string message)
        {
            currentNpc = null;
            currentInteractor = null;
            speakerText.text = title ?? "Lumbre de Nácar";
            bodyText.text = message ?? string.Empty;
            portrait.sprite = AlphaOneUiArt.CreateIcon("dialogue", new Color(0.4f, 0.8f, 0.9f));
            continueButton.GetComponentInChildren<Text>().text = "Continuar";
            acceptButton.gameObject.SetActive(false);
            rejectButton.gameObject.SetActive(false);
            panel.SetActive(true);
        }

        private void Accept()
        {
            Continue();
        }

        private void Reject()
        {
            panel.SetActive(false);
            currentNpc = null;
            currentInteractor = null;
        }

        private void Continue()
        {
            if (currentNpc != null && currentNpc.OpensShop)
            {
                FindFirstObjectByType<AlphaOneWorldHud>()?.OpenShop(currentNpc);
            }

            panel.SetActive(false);
            currentNpc = null;
            currentInteractor = null;
        }

        private void CreatePanel()
        {
            var canvasObject = new GameObject("AlphaOne_DialogueCanvas");
            canvasObject.layer = Lumbre.Game.Domain.Constants.ProjectLayers.PlayerUi;
            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 220;
            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasObject.AddComponent<GraphicRaycaster>();

            panel = new GameObject("DialoguePanel");
            panel.transform.SetParent(canvasObject.transform, false);
            var rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.08f, 0.07f);
            rect.anchorMax = new Vector2(0.92f, 0.3f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            var image = panel.AddComponent<Image>();
            image.color = new Color(0.035f, 0.055f, 0.08f, 0.96f);
            var outline = panel.AddComponent<Outline>();
            outline.effectColor = new Color(0.9f, 0.55f, 0.18f, 0.9f);
            outline.effectDistance = new Vector2(2f, 2f);

            speakerText = CreateText(panel.transform, "Speaker", new Vector2(0.035f, 0.68f),
                new Vector2(0.7f, 0.95f), 25, Color.white);
            var portraitObject = new GameObject("Portrait");
            portraitObject.transform.SetParent(panel.transform, false);
            var portraitRect = portraitObject.AddComponent<RectTransform>();
            portraitRect.anchorMin = new Vector2(0.035f, 0.2f);
            portraitRect.anchorMax = new Vector2(0.18f, 0.88f);
            portraitRect.offsetMin = Vector2.zero;
            portraitRect.offsetMax = Vector2.zero;
            portrait = portraitObject.AddComponent<Image>();
            portrait.preserveAspect = true;
            bodyText = CreateText(panel.transform, "Body", new Vector2(0.2f, 0.22f),
                new Vector2(0.72f, 0.68f), 21, new Color(0.82f, 0.88f, 0.92f, 1f));
            continueButton = CreateButton(panel.transform, "Continue", "Continuar",
                new Vector2(0.78f, 0.2f), new Vector2(0.96f, 0.54f));
            continueButton.onClick.AddListener(Continue);
            acceptButton = CreateButton(panel.transform, "Accept", "ACEPTAR",
                new Vector2(0.57f, 0.2f), new Vector2(0.76f, 0.54f));
            acceptButton.onClick.AddListener(Accept);
            rejectButton = CreateButton(panel.transform, "Reject", "RECHAZAR",
                new Vector2(0.35f, 0.2f), new Vector2(0.55f, 0.54f));
            rejectButton.onClick.AddListener(Reject);
            panel.SetActive(false);
        }

        private static Text CreateText(Transform parent, string name, Vector2 min, Vector2 max,
            int size, Color color)
        {
            var textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);
            var rect = textObject.AddComponent<RectTransform>();
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = new Vector2(12f, 6f);
            rect.offsetMax = new Vector2(-12f, -6f);
            var text = textObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = size;
            text.color = color;
            text.alignment = TextAnchor.UpperLeft;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Truncate;
            return text;
        }

        private static Button CreateButton(Transform parent, string name, string label,
            Vector2 min, Vector2 max)
        {
            var buttonObject = new GameObject(name);
            buttonObject.transform.SetParent(parent, false);
            var rect = buttonObject.AddComponent<RectTransform>();
            rect.anchorMin = min;
            rect.anchorMax = max;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            var image = buttonObject.AddComponent<Image>();
            image.color = new Color(0.12f, 0.31f, 0.45f, 1f);
            var button = buttonObject.AddComponent<Button>();
            var text = CreateText(buttonObject.transform, "Label", Vector2.zero, Vector2.one, 20,
                Color.white);
            text.text = label;
            text.alignment = TextAnchor.MiddleCenter;
            return button;
        }
    }
}
