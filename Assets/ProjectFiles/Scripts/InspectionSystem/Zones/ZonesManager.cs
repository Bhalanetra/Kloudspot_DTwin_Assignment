using UnityEngine;

public class ZonesManager : MonoBehaviour
{
    #region Variables

    public static ZonesManager Instance;

    [Space]
    [SerializeField] WebBridge webBridge;
    [SerializeField] private Zone cuurentZone;

    [Space]
    [SerializeField] GameObject cctvView;

    [Space]
    public ActivityState state;

    public ActivityState GetState => state;

    #endregion Variables

    #region Unity

    public void Awake()
    {
        if(Instance != null) { return; }

        Instance = this;
    }

    private void OnEnable()
    {
        EventsHandler.OnStateChanged += OnStateChanged;
    }

    private void OnDisable()
    {
        EventsHandler.OnStateChanged -= OnStateChanged;
    }

    #endregion Unity

    #region Functions

    public void SelectZone(Zone zone)
    {
        if (cuurentZone != null)
        {
            if (cuurentZone == zone) return;

            Debug.Log($"{cuurentZone.gameObject.name} Deselected!");
            cuurentZone.Select(false);
            cuurentZone = null;
        }

        if (zone == null)
        {
            EventsHandler.OnEnableZoneControls?.Invoke(false);
            return;
        }

        EventsHandler.OnEnableInteriorControls?.Invoke(false);

        EventsHandler.OnEnableZoneControls?.Invoke(true);

        EventsHandler.OnZoneSelected?.Invoke(zone);

        cuurentZone = zone;
        cuurentZone.Select(true);
    }

    public void Deselect()
    {
        SelectZone(null);
    }

    public void ShowCCTV()
    {
        if (cuurentZone != null)
        {
            webBridge.CameraClicked(cuurentZone.ZoneID);
            cctvView.SetActive(true);
            cuurentZone.ShowCCTV(true);
        }
    }

    public void CloseCCTV()
    {
        cctvView.SetActive(false);
        cuurentZone.ShowCCTV(false);
    }

    void OnStateChanged(ActivityState _state)
    {
        state = _state;
    }

    #endregion Functions
}


public enum ActivityState
{
    Home,
    InteriorView,
    ZoneInspection
}
