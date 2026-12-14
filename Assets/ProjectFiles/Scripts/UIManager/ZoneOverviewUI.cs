using TMPro;
using UnityEngine;

public class ZoneOverviewUI : MonoBehaviour
{
    #region Variables

    [SerializeField] TextMeshProUGUI overviewTitle;

    #endregion Variables

    #region Unity

    public void OnEnable()
    {
        EventsHandler.OnZoneSelected += SetZoneInfo;
    }

    private void OnDisable()
    {
        EventsHandler.OnZoneSelected -= SetZoneInfo;
    }

    #endregion Unity

    #region Functions

    public void SetZoneInfo(Zone zone)
    {
        overviewTitle.text = zone.ZoneTitle;
    }

    #endregion Functions
}
