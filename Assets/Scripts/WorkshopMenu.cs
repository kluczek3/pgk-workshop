using UnityEngine;

namespace Workshop
{
    public class WorkshopMenu : MonoBehaviour
    {
        [SerializeField] WorldView world;
        [SerializeField] OrbitCamera orbit;

        const float Margin = 12f;
        const float Width = 230f;
        static readonly string[] ModeNames = { "Wszystko", "Rudy", "Przekrój" };

        GUIStyle panel, title, section, rule, label, stat, button, small, toggle, hint;

        void OnGUI()
        {
            if (panel == null) BuildStyles();

            float s = Mathf.Max(1f, Screen.height / 900f);
            GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f));
            OrbitCamera.PanelPixels = (Margin + Width + 8f) * s;

            GUILayout.BeginArea(new Rect(Margin, Margin, Width, Screen.height / s - 2f * Margin));
            GUILayout.BeginVertical(panel);

            GUILayout.Label("GENERATOR ŚWIATA", title);
            Rule();
            GUILayout.Label("GENERACJA", section);

            Row("Seed", world.Seed.ToString());
            if (GUILayout.Button("Wygeneruj ponownie", button)) { world.Seed = Random.Range(0, 100000); world.Regenerate(); }

            GUILayout.Space(4);
            GUILayout.BeginHorizontal();
            GUILayout.Label("Oktawy", label);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("-", small) && world.Octaves > 1) { world.Octaves--; world.Regenerate(); }
            GUILayout.Label(world.Octaves.ToString(), stat, GUILayout.Width(18));
            if (GUILayout.Button("+", small) && world.Octaves < 6) { world.Octaves++; world.Regenerate(); }
            GUILayout.EndHorizontal();

            Rule();
            GUILayout.Label("WIDOK", section);

            GUILayout.Space(4);
            int mode = GUILayout.Toolbar((int)world.Mode, ModeNames, button);
            if (mode != (int)world.Mode) { world.Mode = (ViewMode)mode; world.Remesh(); }

            GUILayout.Space(2);
            bool culling = GUILayout.Toggle(world.FaceCulling, "Face culling", toggle);
            if (culling != world.FaceCulling) { world.FaceCulling = culling; world.Remesh(); }
            bool wire = GUILayout.Toggle(world.Wire, "Siatka trójkątów", toggle);
            if (wire != world.Wire) world.SetWire(wire);
            orbit.AutoRotate = GUILayout.Toggle(orbit.AutoRotate, "Autoobrót", toggle);

            GUILayout.Space(2);
            Row("Trójkąty", world.TriangleCount.ToString("N0"));
            if (GUILayout.Button("Reset kamery", button)) orbit.ResetView();

            GUILayout.Label("Mysz: obrót, kółko: zoom", hint);
            GUILayout.EndVertical();
            GUILayout.EndArea();
        }

        void Rule()
        {
            GUILayout.Space(6);
            GUILayout.Box(GUIContent.none, rule);
            GUILayout.Space(6);
        }

        void Row(string name, string value)
        {
            GUILayout.BeginHorizontal();
            GUILayout.Label(name, label);
            GUILayout.FlexibleSpace();
            GUILayout.Label(value, stat);
            GUILayout.EndHorizontal();
        }

        void BuildStyles()
        {
            Color accent = new Color(0.30f, 0.62f, 1f);
            Color text = new Color(0.82f, 0.86f, 0.92f);

            panel = new GUIStyle { padding = new RectOffset(12, 12, 10, 12) };
            panel.normal.background = Tex(new Color(0.07f, 0.09f, 0.13f, 0.88f));

            title = new GUIStyle(GUI.skin.label) { fontSize = 16, fontStyle = FontStyle.Bold };
            title.normal.textColor = accent;

            section = new GUIStyle(GUI.skin.label) { fontSize = 11, fontStyle = FontStyle.Bold };
            section.normal.textColor = accent;

            rule = new GUIStyle { fixedHeight = 1, margin = new RectOffset(0, 0, 0, 0) };
            rule.normal.background = Tex(new Color(1f, 1f, 1f, 0.18f));

            label = new GUIStyle(GUI.skin.label) { fontSize = 12 };
            label.normal.textColor = text;

            stat = new GUIStyle(label) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleRight };
            stat.normal.textColor = Color.white;

            button = new GUIStyle(GUI.skin.button) { fontSize = 12, fixedHeight = 24, margin = new RectOffset(0, 3, 2, 2) };
            StyleButton(button, accent);
            small = new GUIStyle(button) { fixedWidth = 26 };

            toggle = new GUIStyle(GUI.skin.toggle) { fontSize = 12 };
            foreach (var st in new[] { toggle.normal, toggle.hover, toggle.active, toggle.focused, toggle.onNormal, toggle.onHover, toggle.onActive, toggle.onFocused })
                st.textColor = text;

            hint = new GUIStyle(label) { fontSize = 10, wordWrap = true };
            hint.normal.textColor = new Color(0.55f, 0.60f, 0.68f);
        }

        static void StyleButton(GUIStyle b, Color accent)
        {
            b.normal.background = Tex(new Color(0.16f, 0.19f, 0.26f));
            b.hover.background = Tex(new Color(0.22f, 0.27f, 0.37f));
            b.active.background = Tex(accent);
            b.onNormal.background = Tex(accent);
            b.onHover.background = Tex(accent);
            b.onActive.background = Tex(accent);
            foreach (var st in new[] { b.normal, b.hover, b.active, b.focused, b.onNormal, b.onHover, b.onActive, b.onFocused })
                st.textColor = Color.white;
        }

        static Texture2D Tex(Color c)
        {
            var t = new Texture2D(1, 1) { hideFlags = HideFlags.HideAndDontSave };
            t.SetPixel(0, 0, c);
            t.Apply();
            return t;
        }
    }
}