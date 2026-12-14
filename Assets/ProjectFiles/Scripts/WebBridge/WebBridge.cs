using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class WebBridge : MonoBehaviour
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void ON_CameraFeed_CLICK(string id);
#endif

    public void CameraClicked(string cameraID)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        ON_CameraFeed_CLICK(cameraID);
#else
        Debug.Log("CCTV Camera Selected: " + cameraID);
#endif
    }
}

//< script >
//    function ON_CameraFeed_CLICK(cameraID) {
//    console.log("Unity CCTV Camera Clicked:", cameraID);

//    alert("CCTV Camera Selected!\nCamera ID: " + cameraID);
//}
//</ script >