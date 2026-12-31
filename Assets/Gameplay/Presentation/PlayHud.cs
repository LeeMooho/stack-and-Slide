using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

namespace StackSlide {
    public sealed class PlayHud : MonoBehaviour {
        RectTransform safe, panel, list, banner, toast, tools, check;
        readonly RectTransform[] sparks = new RectTransform[16];
        readonly Queue<string> messages = new Queue<string>();
        readonly List<Text> rows = new List<Text>();
        Text summary, notice;
        Font font;
        Progress progress;
        Action repaint;
        float until, burst = -10;
        float scale, width, height;
        Rect previous;
        public string Title { get; set; }
        public bool Modal => panel && panel.gameObject.activeSelf;

        static RectTransform Box(Transform parent, string name, bool background = false) {
            var obj = new GameObject(name, typeof(RectTransform));
            var rect = (RectTransform)obj.transform;
            rect.SetParent(parent, false);
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            if (background) obj.AddComponent<Image>().color = new Color(.035f,.075f,.15f,.97f);
            return rect;
        }

        static void Place(RectTransform r, float x, float y, float w, float h) {
            r.anchoredPosition = new Vector2(x, -y);
            r.sizeDelta = new Vector2(w, h);
        }

        Text Label(RectTransform parent, string value, int size = 16) {
            var r = Box(parent, "Label");
            r.anchorMax = Vector2.one;
            r.anchorMin = Vector2.zero;
            r.offsetMin = new Vector2(4, 0);
            r.offsetMax = new Vector2(-4, 0);
            var t = r.gameObject.AddComponent<Text>();
            t.raycastTarget = false;
            t.font = font;
            t.fontSize = size;
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = 11;
            t.resizeTextMaxSize = size;
            t.alignment = TextAnchor.MiddleCenter;
            t.text = value;
            return t;
        }

        RectTransform ButtonAt(RectTransform parent, string name, UnityAction action) {
            var rect = Box(parent, name, true);
            var image = rect.GetComponent<Image>();
            image.color = new Color(.04f,.32f,.38f);
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(action);
            button.navigation = new Navigation { mode = Navigation.Mode.None };
            var text = Label(rect, name);
            if (parent == list) rows.Add(text);
            return rect;
        }

        public void Build(Progress state, Action<int> select, UnityAction judge, Action paint) {
            progress = state;
            repaint = paint;
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 200;
            gameObject.AddComponent<GraphicRaycaster>();
            safe = Box(transform, "Safe area");
            banner = Box(safe, "Run", true);
            banner.GetComponent<Image>().raycastTarget = false;
            summary = Label(banner, "");
            check = ButtonAt(safe, "Check", judge);
            tools = ButtonAt(safe, "Stages / Stats", Toggle);
            toast = Box(safe, "News", true);
            toast.GetComponent<Image>().raycastTarget = false;
            notice = Label(toast, "", 18);
            for (int i = 0; i < sparks.Length; i++) {
                sparks[i] = Box(safe, "Spark", true);
                var image = sparks[i].GetComponent<Image>();
                image.raycastTarget = false;
                image.color = i % 2 == 0 ? Color.yellow : Color.cyan;
            }

            panel = Box(safe, "Progress and settings", true);
            ButtonAt(panel, "Close", Toggle);
            var view = Box(panel, "Scroll", true);
            view.gameObject.AddComponent<RectMask2D>();
            var scroll = view.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 34;
            scroll.viewport = view;
            list = Box(view, "Content");
            scroll.content = list;
            ButtonAt(list, "101   Original tower", () => select(101));
            ButtonAt(list, "102   Warm-up I", () => select(102));
            ButtonAt(list, "103   Flat square", () => select(103));
            ButtonAt(list, "Hints", () => { progress.Hints = !progress.Hints; Changed(); });
            ButtonAt(list, "Contrast", () => { progress.Contrast = !progress.Contrast; Changed(); });
            ButtonAt(list, "Motion", () => { progress.Reduced = !progress.Reduced; Changed(); });
            for (int i = 0; i < 7; i++) rows.Add(Label(Box(list, "Milestone"), ""));
            CancelEffects();
            Layout();
        }

        void Layout() {
            Rect r = Screen.safeArea;
            if (previous == r && scale > 0) return;
            previous = r;
            scale = Mathf.Clamp(Mathf.Min(r.width / 420f, r.height / 520f), 1, 3);
            safe.localScale = Vector3.one * scale;
            width = r.width / scale;
            height = r.height / scale;
            Place(safe, r.xMin, Screen.height - r.yMax, width, height);
            float w = Mathf.Min(width, 660);
            float bannerWidth = Mathf.Min(560, width - (width > 520 ? 180 : 0));
            Place(banner, (width-bannerWidth)/2, 0, bannerWidth, 76);
            Place(check, width-90, 78, 90, 44);
            Place(tools, 0, 78, 114, 44);
            Place(toast, (width-w)/2, 124, w, 44);
            Place(panel, 0, 0, width, height);
            Place((RectTransform)panel.GetChild(0), width-98, 0, 98, 44);
            Place((RectTransform)list.parent, (width-w)/2, 48, w, height-48);
            list.sizeDelta = new Vector2(w, rows.Count*48);
            for (int i = 0; i < rows.Count; i++)
                Place((RectTransform)rows[i].transform.parent, 0, i*48, w, 44);
        }

        void Changed() {
            progress.Save();
            repaint();
            Refresh();
        }

        void Refresh() {
            rows[3].text = "Hints   " + (progress.Hints ? "ON" : "OFF");
            rows[4].text = "High contrast   " + (progress.Contrast ? "ON" : "OFF");
            rows[5].text = "Reduce motion   " + (progress.Reduced ? "ON" : "OFF");
            int earned = 0;
            for (int i = 0; i < Progress.Names.Length; i++) {
                bool unlocked = (progress.Badges & (1 << i)) != 0;
                if (unlocked) earned++;
                rows[i+7].text = (unlocked ? "DONE   " : "Locked   ") + Progress.Names[i];
            }
            rows[6].text = $"Total XP {progress.XP}    {earned}/6 badges\n{progress.Clears} stages    {progress.Blocks} blocks"
                + (progress.Unsaved ? "   UNSAVED" : "");
        }

        void Toggle() {
            if (!Modal) { Refresh(); list.anchoredPosition = Vector2.zero; }
            panel.gameObject.SetActive(!Modal);
        }

        public void CancelEffects() {
            panel.gameObject.SetActive(false);
            ClearFeedback();
            burst = -10;
            foreach (var spark in sparks) spark.gameObject.SetActive(false);
        }

        public void ClearFeedback() {
            messages.Clear();
            until = 0;
            toast.gameObject.SetActive(false);
        }

        public void Notify(string message, bool cleared = false) {
            if (cleared) {
                messages.Clear();
                until = 0;
                if (!progress.Reduced) burst = Time.unscaledTime;
            }
            if (messages.Count == 3) messages.Dequeue();
            messages.Enqueue(message);
        }

        public void Draw(Attempt a, Verdict result, bool playing) {
            Layout();
            banner.gameObject.SetActive(a != null || progress.Unsaved);
            check.gameObject.SetActive(playing && a != null && !a.Complete);
            Place(tools, 0, a == null ? 0 : 78, 114, 44);
            string status = progress.Unsaved ? "  UNSAVED" : "";
            if (a == null) summary.text = status;
            else {
                var best = progress.Best(a.Level);
                string detail = progress.Hints ? "Match the highlighted tiles. Check again after moving." : "";
                if (result != null) {
                    var e = result.Errors;
                    detail = $"Last check   Floor {e[0]}   Wall {e[1]}   Front {e[2]}   Combo {a.Combo}\n" +
                        $"Missing {result.Missing}   Extra {result.Extra}   Match {192-result.Total}";
                    if (progress.Hints) detail += progress.Contrast ? "   yellow / pink / cyan" : "   orange / red / green";
                }
                summary.text = $"{Title}    {a.Seconds:0.0}s    Checks {a.Checks}    Blocks {a.Used}{status}\n" +
                    $"Best {best.Score} / {best.Seconds:0.0}s    Score {a.Score}    Stars {a.Stars}/3\n" + detail;
            }
            float now = Time.unscaledTime;
            if (now >= until && messages.Count > 0) {
                notice.text = messages.Dequeue();
                until = now + 2;
            }
            toast.gameObject.SetActive(now < until);
            float age = now - burst;
            for (int i = 0; i < sparks.Length; i++) {
                bool show = !progress.Reduced && age < 1;
                sparks[i].gameObject.SetActive(show);
                if (!show) continue;
                float angle = i * Mathf.PI / 8;
                Place(sparks[i], width/2 + Mathf.Cos(angle)*age*125,
                    height/2 + Mathf.Sin(angle)*age*125 + age*age*48, 7, 7);
            }
        }
    }
}
