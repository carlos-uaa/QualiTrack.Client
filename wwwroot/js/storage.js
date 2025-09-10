window.tokenStorage = {
    save: function (token, uri) {
        localStorage.setItem(token, uri);
    },
    resolveAndRemove: function (token) {
        const uri = localStorage.getItem(token);
        if (uri) {
            localStorage.removeItem(token);
        }
        return uri || "";
    }
};
