(function () {
    var toggleBtn = document.getElementById('chat-toggle-btn');
    var closeBtn = document.getElementById('chat-close-btn');
    var chatWindow = document.getElementById('chat-window');
    var messagesEl = document.getElementById('chat-messages');
    var form = document.getElementById('chat-form');
    var input = document.getElementById('chat-input');

    if (!toggleBtn) return;

    var history = [];
    var greeted = false;

    function addBubble(text, sender) {
        var bubble = document.createElement('div');
        bubble.className = 'chat-bubble ' + sender;
        bubble.innerHTML = renderMarkdownLite(text);
        messagesEl.appendChild(bubble);
        messagesEl.scrollTop = messagesEl.scrollHeight;
    }

    // Very small markdown-ish renderer: **bold** and line breaks only (keeps it dependency-free).
    function renderMarkdownLite(text) {
        var escaped = text
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;');
        escaped = escaped.replace(/\*\*(.+?)\*\*/g, '<strong>$1</strong>');
        escaped = escaped.replace(/\n/g, '<br/>');
        return escaped;
    }

    toggleBtn.addEventListener('click', function () {
        chatWindow.classList.toggle('d-none');
        if (!chatWindow.classList.contains('d-none') && !greeted) {
            greeted = true;
            addBubble('Dạ xin kính chào quý khách! Em là trợ lý AI của Kềm Bến Thành, em có thể giúp gì cho anh/chị ạ? 😊', 'bot');
        }
    });

    closeBtn.addEventListener('click', function () {
        chatWindow.classList.add('d-none');
    });

    form.addEventListener('submit', function (e) {
        e.preventDefault();
        var message = input.value.trim();
        if (!message) return;

        addBubble(message, 'user');
        input.value = '';

        var typingBubble = document.createElement('div');
        typingBubble.className = 'chat-bubble bot';
        typingBubble.textContent = 'Đang trả lời...';
        messagesEl.appendChild(typingBubble);
        messagesEl.scrollTop = messagesEl.scrollHeight;

        fetch('/api/chat', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ message: message, history: history })
        })
            .then(function (res) { return res.json(); })
            .then(function (data) {
                typingBubble.remove();
                var reply = data.text || 'Xin lỗi, hệ thống đang bận. Quý khách vui lòng thử lại sau.';
                addBubble(reply, 'bot');
                history.push({ role: 'user', text: message });
                history.push({ role: 'model', text: reply });
            })
            .catch(function () {
                typingBubble.remove();
                addBubble('Xin lỗi, không thể kết nối tới máy chủ tư vấn. Quý khách vui lòng gọi hotline 0916 18 88 18.', 'bot');
            });
    });
})();
