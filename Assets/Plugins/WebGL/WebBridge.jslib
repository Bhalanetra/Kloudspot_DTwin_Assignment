
mergeInto(LibraryManager.library, {
    ON_CameraFeed_CLICK: function (cameraIDPtr) {

        var cameraID = UTF8ToString(cameraIDPtr);

        console.log("Unity CCTV Camera Clicked:", cameraID);

        alert("CCTV Camera Selected!\nCamera ID: " + cameraID);
    }
});
