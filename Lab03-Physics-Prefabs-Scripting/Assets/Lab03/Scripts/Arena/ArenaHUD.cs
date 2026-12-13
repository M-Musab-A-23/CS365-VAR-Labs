using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// On-screen panel that shows the live properties of the scripted Morph Core and the spawner, plus the
/// controls. Built at runtime with a Screen Space - Overlay canvas. H hides it, R reloads the scene.
/// </summary>
public class ArenaHUD : MonoBehaviour
{
    public MorphCoreController core;
    public PrefabSpawner spawner;
    public CameraRig cameraRig;
    public KeyCode toggleKey = KeyCode.H;
    public KeyCode reloadKey = KeyCode.R;

    Text _text, _controls;
    GameObject _root;
    float _next, _fps, _fpsTimer;
    int _fpsFrames;

    void Awake()
    {
        Build();
    }

    void Build()
    {
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        _root = new GameObject("HUD Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        _root.transform.SetParent(transform, false);
        var canvas = _root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;
        var scaler = _root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 720f);
        scaler.matchWidthOrHeight = 0.5f;

        _text = MakePanel("Status Panel", font, new Vector2(12f, -12f), new Vector2(520f, 172f), TextAnchor.UpperLeft, 14);
        _controls = MakePanel("Controls Panel", font, new Vector2(12f, 12f), new Vector2(700f, 28f), TextAnchor.MiddleLeft, 13, true);
        _controls.text = "<b>[1-4]</b> camera   <b>[Space]</b> burst   <b>[B]</b> auto-spawn   <b>[M]</b> core mode   <b>[C]</b> colour   <b>[T]</b> ghost   <b>[R]</b> reload   <b>[H]</b> hide";
    }

    Text MakePanel(string name, Font font, Vector2 offset, Vector2 size, TextAnchor anchor, int fontSize, bool bottom = false)
    {
        var panel = new GameObject(name, typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(_root.transform, false);
        var rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = bottom ? new Vector2(0f, 0f) : new Vector2(0f, 1f);
        rt.anchoredPosition = offset;
        rt.sizeDelta = size;
        panel.GetComponent<Image>().color = new Color(0.03f, 0.04f, 0.07f, 0.72f);

        var txt = new GameObject("Text", typeof(RectTransform), typeof(Text));
        txt.transform.SetParent(panel.transform, false);
        var trt = txt.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
        trt.offsetMin = new Vector2(10f, 6f); trt.offsetMax = new Vector2(-10f, -6f);
        var t = txt.GetComponent<Text>();
        t.font = font;
        t.fontSize = fontSize;
        t.alignment = anchor;
        t.color = new Color(0.92f, 0.94f, 0.98f);
        t.supportRichText = true;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.lineSpacing = 1.05f;
        return t;
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleKey)) _root.SetActive(!_root.activeSelf);
        if (Input.GetKeyDown(reloadKey))
        {
            Debug.Log("[HUD] GetKeyDown(R): reloading the scene");
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }

        _fpsFrames++;
        _fpsTimer += Time.unscaledDeltaTime;
        if (_fpsTimer >= 0.5f) { _fps = _fpsFrames / _fpsTimer; _fpsFrames = 0; _fpsTimer = 0f; }

        if (Time.unscaledTime < _next || _text == null) return;
        _next = Time.unscaledTime + 0.08f;

        var sb = new System.Text.StringBuilder(512);
        sb.Append("<b>CS-365 LAB 03 - PHYSICS ARENA</b>    t = ").Append(Time.time.ToString("F1")).Append(" s");
        if (cameraRig != null) sb.Append("    view: ").Append(cameraRig.CurrentName);
        sb.Append('\n');
        if (core != null)
        {
            Transform t = core.transform;
            Rigidbody rb = core.Body;
            BoxCollider box = core.Box;
            sb.Append("<color=#7fd4ff><b>MORPH CORE</b></color>  mode <b>").Append(core.CurrentMode.ToString().ToUpper()).Append("</b> (")
              .Append(core.ModeTimeLeft.ToString("F1")).Append(" s left)\n");
            sb.Append("  position ").Append(t.position.ToString("F2")).Append("   rotation ").Append(t.eulerAngles.ToString("F0")).Append('\n');
            sb.Append("  scale ").Append(t.localScale.x.ToString("F2")).Append("   colour <color=#").Append(ColorUtility.ToHtmlStringRGB(core.CurrentColour)).Append(">#")
              .Append(ColorUtility.ToHtmlStringRGB(core.CurrentColour)).Append("</color>   collider: trigger=").Append(box != null && box.isTrigger)
              .Append(", ").Append(box != null && box.sharedMaterial != null ? box.sharedMaterial.name : "-").Append('\n');
            if (rb != null)
                sb.Append("  rigidbody: kinematic=").Append(rb.isKinematic).Append("  gravity=").Append(rb.useGravity)
                  .Append("  mass=").Append(rb.mass.ToString("F0")).Append("  damping=").Append(rb.linearDamping.ToString("F2"))
                  .Append("  speed=").Append((rb.isKinematic ? 0f : rb.linearVelocity.magnitude).ToString("F1")).Append(" m/s\n");
        }
        if (spawner != null)
            sb.Append("<color=#ffd27f><b>SPAWNER</b></color>  released ").Append(spawner.Released).Append("   alive ").Append(spawner.Alive)
              .Append("   every ").Append(spawner.interval.ToString("F2")).Append(" s   auto ").Append(spawner.autoSpawn ? "ON" : "OFF").Append('\n');
        sb.Append("<color=#9aa3b5>frame ").Append(Time.frameCount).Append("   physics step ").Append(Time.fixedDeltaTime.ToString("F2")).Append(" s</color>");
        _text.text = sb.ToString();
    }
}
