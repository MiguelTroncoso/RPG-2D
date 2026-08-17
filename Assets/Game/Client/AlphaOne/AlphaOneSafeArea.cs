using UnityEngine;

namespace Lumbre.Game.Client.AlphaOne
{
    public sealed class AlphaOneSafeArea : MonoBehaviour
    {
        [System.NonSerialized] private RectTransform rect;
        [System.NonSerialized] private Rect lastSafeArea;
        [System.NonSerialized] private Vector2Int lastScreenSize;

        private void Awake()
        {
            rect = GetComponent<RectTransform>();
            Apply();
        }

        private void Update()
        {
            if (lastSafeArea != Screen.safeArea
                || lastScreenSize.x != Screen.width || lastScreenSize.y != Screen.height)
            {
                Apply();
            }
        }

        private void Apply()
        {
            if (rect == null)
            {
                rect = GetComponent<RectTransform>();
            }

            if (rect == null || Screen.width <= 0 || Screen.height <= 0)
            {
                return;
            }

            var safe = Screen.safeArea;
            rect.anchorMin = new Vector2(safe.xMin / Screen.width, safe.yMin / Screen.height);
            rect.anchorMax = new Vector2(safe.xMax / Screen.width, safe.yMax / Screen.height);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            lastSafeArea = safe;
            lastScreenSize = new Vector2Int(Screen.width, Screen.height);
        }
    }
}
