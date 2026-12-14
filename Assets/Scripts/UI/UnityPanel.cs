#if UNITY_6000_0_OR_NEWER
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
namespace Slip
{
    public sealed class UnityPanel : ICanvas
    {
        readonly List<Graphic> used = new List<Graphic>();
        readonly Transform parent;
        TMP_FontAsset font;
        int index;
        public UnityPanel(Transform parent)
        {
            var root = new GameObject("Telemetry", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
            root.transform.SetParent(parent, false);
            root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(960, 540);
            scaler.matchWidthOrHeight = .5f;
            var panel = new GameObject("Panel", typeof(RectTransform)).GetComponent<RectTransform>();
            panel.SetParent(root.transform, false);
            panel.sizeDelta = new Vector2(960, 540);
            this.parent = panel;
            font = TMP_FontAsset.CreateFontAsset(Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));
        }
        public void Paint(Game g)
        {
            index = 0;
            g.projectionX = g.projectionY = Screen.height * .5f / parent.GetComponentInParent<Canvas>().scaleFactor;
            g.Paint(this);
            for (int i = index; i < used.Count; i++)
            if (used[i].enabled)
                used[i].enabled = false;
        }
        T Get<T>(int x, int y, int w, int h, int col) where T : Graphic
        {
            if (index == used.Count)
                used.Add(null);
            if (!(used[index] is T))
            {
                if (used[index])
                    Object.Destroy(used[index].gameObject);
                var go = new GameObject(typeof(T).Name, typeof(RectTransform));
                go.transform.SetParent(parent, false);
                go.transform.SetSiblingIndex(index);
                used[index] = go.AddComponent<T>();
            }
            T t = (T)used[index++];
            t.enabled = true;
            t.raycastTarget = false;
            t.color = Geometry.Tint(col);
            RectTransform r = t.rectTransform;
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(0, 1);
            r.localRotation = Quaternion.identity;
            r.anchoredPosition = new Vector2(x, -y);
            r.sizeDelta = new Vector2(w, h);
            return t;
        }
        public void Line(int x, int y, int endX, int endY, int width, int color)
        {
            Vector2 d = new Vector2(endX - x, y - endY);
            var r = Get<Image>(x, y, Mathf.RoundToInt(d.magnitude), width, color).rectTransform;
            r.pivot = new Vector2(0, .5f);
            r.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
        }
        public void Rect(int x, int y, int w, int h, int color) => Get<Image>(x, y, w, h, color);
        public void Text(int x, int y, int size, int color, string value)
        {
            var t = Get<TextMeshProUGUI>(x, y + 2, 600, size + 16, color);
            t.font = font;
            t.fontSize = size;
            t.fontStyle = FontStyles.Bold;
            t.text = value;
        }
    }
}
#endif

