window.startVideoWebSocket = function(fileName) {
    const socket = new WebSocket(`wss://localhost:7225/ws/proxy?file=${fileName}`);
    const chunks = [];
    socket.binaryType = "arraybuffer";

    socket.onmessage = (event) => {

        if (event.data.byteLength == 0) {
            const blob = new Blob(chunks, {type: "video/mp4" });
            const url = URL.createObjectURL(blob);
            const video = document.getElementById("videoPlayer");
            video.src = url;


            video.load();
            video.play();
        } else {
            chunks.push(event.data);
        }
    };

    socket.onerror = (err) => {
        console.error("WebSocket error:", err);
    };
};