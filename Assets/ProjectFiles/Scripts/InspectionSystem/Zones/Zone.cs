using UnityEngine;

public class Zone : Inspectable
{
    #region Variables

    [Space]
    [SerializeField] string zoneID;
    [SerializeField] string zoneTitle;
    [SerializeField] bool selected;

    [Space]
    [SerializeField] GameObject cctv;
    [SerializeField] GameObject zoneCam;

    public string ZoneID => zoneID;
    public string ZoneTitle => zoneTitle;

    #endregion Variables

    #region Functions

    public override void Select(bool select)
    {
        //Debug.Log($"{gameObject.name} Select A = {select}");
        selected = select;
        base.Select(select);

        ResetHighlight();
        //Debug.Log($"{gameObject.name} Select B = {select}");
    }

    public override void OnHoverEnter(bool enter)
    {
        if (selected || ZonesManager.Instance.GetState == ActivityState.ZoneInspection) return;

        base.OnHoverEnter(enter);
    }

    public void SelectZone()
    {
        if (ZonesManager.Instance.GetState == ActivityState.ZoneInspection) return;

        ZonesManager.Instance.SelectZone(this);
    }

    public void ShowCCTV(bool show)
    {
        //zoneCam.SetActive(!show);
        cctv.SetActive(show);
    }

    #endregion Functions
}
