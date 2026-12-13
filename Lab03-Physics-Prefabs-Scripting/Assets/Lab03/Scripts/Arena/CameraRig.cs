using UnityEngine;

/// <summary>
/// Camera presets for the arena. Keys 1-3 pick a fixed view, 4 follows the Morph Core, Tab cycles.
/// The camera is moved in LateUpdate() - after every object has finished moving in Update() - which is
/// the usual use of LateUpdate() for cameras, so the followed object never jitters.
/// </summary>
[RequireComponent(typeof(Camera))]
public class CameraRig : MonoBehaviour
{
    [System.Serializable]
    public class View
    {
        public string name = "View";
        public Vector3 position;
        public Vector3 lookAt;
        public float fieldOfView = 50f;
    }

    public View[] views;
    public Transform followTarget;
    public Vector3 followOffset = new Vector3(-2.5f, 3.2f, -7.5f);
    public float followFieldOfView = 55f;
    public int startView = 0;
    public float smoothing = 3.5f;
    public bool snapOnStart = true;

    [Header("Automatic tour (used for the demo video)")]
    public bool autoTour = false;
    public int[] tourViews = { 0, 1, 3, 0 };
    public float[] tourDurations = { 9f, 7f, 7f, 99f };
    int _tourStep;
    float _tourTimer;
    static CameraRig _instance;

    public string CurrentName { get { return _current < views.Length ? views[_current].name : "Follow Morph Core"; } }

    Camera _cam;
    int _current;
    Vector3 _look;

    void Awake() { _instance = this; }

    /// Used by the editor tools: CameraRig.SetView("2")
    public static void SetView(string index)
    {
        if (_instance != null) _instance.Select(int.Parse(index));
    }

    void Start()
    {
        _cam = GetComponent<Camera>();
        _current = Mathf.Clamp(autoTour && tourViews.Length > 0 ? tourViews[0] : startView, 0, views.Length);
        if (snapOnStart && _current < views.Length)
        {
            transform.position = views[_current].position;
            transform.LookAt(views[_current].lookAt);
            _look = views[_current].lookAt;
            _cam.fieldOfView = views[_current].fieldOfView;
        }
    }

    void Update()
    {
        for (int i = 0; i <= views.Length && i < 9; i++)
            if (Input.GetKeyDown(KeyCode.Alpha1 + i)) { autoTour = false; Select(i); }
        if (Input.GetKeyDown(KeyCode.Tab)) { autoTour = false; Select((_current + 1) % (views.Length + 1)); }

        if (autoTour && tourViews.Length > 0)
        {
            _tourTimer += Time.deltaTime;
            if (_tourTimer >= tourDurations[Mathf.Min(_tourStep, tourDurations.Length - 1)] && _tourStep < tourViews.Length - 1)
            {
                _tourTimer = 0f;
                _tourStep++;
                Select(tourViews[_tourStep]);
            }
        }
    }

    public void Select(int index)
    {
        _current = Mathf.Clamp(index, 0, views.Length);
        Debug.Log($"[CameraRig] view {index + 1}: {CurrentName}");
    }

    void LateUpdate()
    {
        Vector3 pos, look;
        float fov;
        if (_current >= views.Length && followTarget != null)
        {
            look = followTarget.position;
            pos = look + followOffset;
            fov = followFieldOfView;
        }
        else
        {
            View v = views[Mathf.Min(_current, views.Length - 1)];
            pos = v.position; look = v.lookAt; fov = v.fieldOfView;
        }
        float k = 1f - Mathf.Exp(-smoothing * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, pos, k);
        _look = Vector3.Lerp(_look, look, k);
        transform.rotation = Quaternion.LookRotation(_look - transform.position);
        _cam.fieldOfView = Mathf.Lerp(_cam.fieldOfView, fov, k);
    }
}
