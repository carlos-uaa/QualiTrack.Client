window.startVideoWebSocket = function(fileName) {
    const socket = new WebSocket(`wss://ec2amaz-s74pd8m.compas-mexico.com:10301/ws/proxy?file=${fileName}`);
    const chunks = [];
    socket.binaryType = "arraybuffer";

    socket.onmessage = (event) => {
        console.log("Un Especiaal...")
        if (event.data.byteLength == 0) {
            console.log("Im in xd...")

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