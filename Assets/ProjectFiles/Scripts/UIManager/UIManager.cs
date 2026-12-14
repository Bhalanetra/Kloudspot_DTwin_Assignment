using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class UIManager : MonoBehaviour
{
    #region Variables

    [SerializeField] float animateDur = 0.3f;

    [Space, Header("UI HOME")]
    [SerializeField] GameObject homeControlPanel;
    [SerializeField] RectTransform zoomButton;

    [Space]
    [SerializeField] float outValue_Home;
    [SerializeField] float inValue_Home;

    [Space, Header("UI INTERIOR")]
    [SerializeField] GameObject interiorControlPanel;
    [SerializeField] RectTransform homeButton;

    [Space]
    [SerializeField] float outValue_Interior;
    [SerializeField] float inValue_Interior;

    [Space]
    [SerializeField] bool overviewVisible = false;
    [SerializeField] RectTransform overviewPanel;

    [Space]
    [SerializeField] float outValue_ovPanel;
    [SerializeField] float inValue_ovPanel;

    [Space]
    [SerializeField] RectTransform weatherPanel;

    [Space]
    [SerializeField] float outValue_wPanel;
    [SerializeField] float inValue_wPanel;

    [Space, Header("UI ZONE")]
    [SerializeField] GameObject zoneControlPanel;
    [SerializeField] RectTransform zoneLeftPanel;
    [SerializeField] RectTransform zoneRightPanel;


    [Space]
    [SerializeField] float outValue_zoneLeft;
    [SerializeField] float inValue_zoneLeft;

    [Space]
    [SerializeField] float outValue_zoneRight;
    [SerializeField] float inValue_zoneRight;


    #endregion Variables

    #region Unity

    private void OnEnable()
    {
        AssignCallbacks();
    }

    private void OnDisable()
    {
        RemoveCallbacks();
    }

    #endregion Unity

    #region Initialization

    void AssignCallbacks()
    {
        EventsHandler.OnEnableHomeControls += EnableHomeControls;
        EventsHandler.OnEnableInteriorControls += EnableInteriorControls;
        EventsHandler.OnEnableZoneControls += EnableZoneControls;
    }

    void RemoveCallbacks()
    {
        EventsHandler.OnEnableHomeControls -= EnableHomeControls;
        EventsHandler.OnEnableInteriorControls -= EnableInteriorControls;
        EventsHandler.OnEnableZoneControls -= EnableZoneControls;
    }

    #endregion Initialization

    #region Functions

    void EnableHomeControls(bool enable)
    {
        //homeControlPanel.SetActive(enable);


        if (enable)
        {
            ShowFactoryOverview(true);
            EventsHandler.OnStateChanged?.Invoke(ActivityState.Home);
        }

        float value = enable ? inValue_Home : outValue_Home;

        zoomButton.DOAnchorPosX(value, animateDur);
    }

    void EnableInteriorControls(bool enable)
    {
        //interiorControlPanel.SetActive(enable);


        if(enable)
        {
            ShowFactoryOverview(true);
            EventsHandler.OnStateChanged?.Invoke(ActivityState.InteriorView);
        }

        float value = enable ? inValue_Interior : outValue_Interior;

        homeButton.DOAnchorPosX(value, animateDur);
    }

    void EnableZoneControls(bool enable)
    {
        //zoneControlPanel.SetActive(enable);


        if (enable)
        {
            ShowFactoryOverview(false);
            EventsHandler.OnStateChanged?.Invoke(ActivityState.ZoneInspection);
        }

        float valueL = enable ? inValue_zoneLeft : outValue_zoneLeft;

        float valueR = enable ? inValue_zoneRight : outValue_zoneRight;

        zoneLeftPanel.DOAnchorPosX(valueL, animateDur);
        zoneRightPanel.DOAnchorPosX(valueR, animateDur);
    }

    void ShowFactoryOverview(bool show)
    {
        if (show && overviewVisible || !show && !overviewVisible) return;

        overviewVisible = show;

        float valueOV = show ? inValue_ovPanel : outValue_ovPanel;

        overviewPanel.DOAnchorPosX(valueOV, animateDur);

        float valueW = show ? inValue_wPanel : outValue_wPanel;

        weatherPanel.DOAnchorPosX(valueW, animateDur);
    }

    #endregion Functions

    #region UI Animate



    #endregion UI Animate
}
