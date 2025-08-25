window.setVideoSourceFromBytes = (id, bytes) => {
    const blob = new Blob([bytes], { type: "video/mp4" });
    const url = URL.createObjectURL(blob);
    document.getElementById(id).src = url;
};