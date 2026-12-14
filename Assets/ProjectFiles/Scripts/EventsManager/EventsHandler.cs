using System;
using UnityEngine;

public static class EventsHandler
{
    #region UI Events

    public static Action<bool> OnEnableHomeControls;
    public static Action<bool> OnEnableInteriorControls;
    public static Action<bool> OnEnableZoneControls;

    public static Action<Zone> OnZoneSelected;

    #endregion UI Events

    #region System Events

    public static Action<ActivityState> OnStateChanged;

    #endregion System Events
}
