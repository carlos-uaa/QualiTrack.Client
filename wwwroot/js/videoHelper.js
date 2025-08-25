window.videoReady = (videoId, dotNetHelper) => {
    const video = document.getElementById(videoId);
    if (!video) return;

    video.addEventListener('canplay', () => {
        dotNetHelper.invokeMethodAsync('OnVideoReady');
    });
};