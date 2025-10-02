window.scrollHelper = {
    isScrolledToBottom: function (element) {
        if (!element) return false;
        return element.scrollTop + element.clientHeight >= element.scrollHeight - 10;
    }
};