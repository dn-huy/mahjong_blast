using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Extensions
{
    public static partial class Extension
    {
        #region Scroll rect
        public static void ScrollToIndex(this ScrollRect scroll, int index, bool center = false)
        {
            RectTransform content = scroll.content;
            RectTransform viewport = scroll.viewport;

            // Rebuild layout
            LayoutRebuilder.ForceRebuildLayoutImmediate(content);

            VerticalLayoutGroup layout = content.GetComponent<VerticalLayoutGroup>();

            float spacing = layout.spacing;
            float paddingTop = layout.padding.top;

            float contentHeight = content.rect.height;
            float viewportHeight = viewport.rect.height;

            float scrollableHeight = contentHeight - viewportHeight;

            if (scrollableHeight <= 0)
            {
                scroll.verticalNormalizedPosition = 1f;
                return;
            }

            float targetPosY = paddingTop;

            // Calculate height above item
            for (int i = 0; i < index; i++)
            {
                RectTransform child = content.GetChild(i) as RectTransform;
                targetPosY += child.rect.height + spacing;
            }

            // Center item
            if (center)
            {
                RectTransform target = content.GetChild(index) as RectTransform;
                targetPosY -= viewportHeight * 0.5f;
                targetPosY += target.rect.height * 0.5f;
            }

            float normalized = 1f - (targetPosY / scrollableHeight);
            scroll.verticalNormalizedPosition = Mathf.Clamp01(normalized);
        }
        #endregion

        #region List
        public static void Shuffle<T>(this List<T> list)
        {
            List<T> result = new();
            result.AddRange(list);
            int n = result.Count;
            System.Random rng = new();
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                (result[k], result[n]) = (result[n], result[k]);
            }
            list = result;
        }
        #endregion
    }
}
