window.loadAndPlayVideo = (videoId, src) => {
    console.log("Found the function:", src); // 👈 debug
    const video = document.getElementById(videoId);
    if (!video) {
        console.log(`No se encontró el elemento con id "${videoId}". Cancelando carga de video.`);
        return;
    }

    console.log("Asignando src dinámico:", src); // 👈 debug
    // asignar la fuente solo cuando toque
    video.src = src;

    video.load();
    video.play().catch(err => console.log("No autoplay, usuario debe dar play:", err));
};