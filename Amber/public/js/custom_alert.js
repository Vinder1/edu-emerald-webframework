export function showAlert(message, title = "Внимание!", onClick = null) {
    const overlay = document.getElementById('customAlert');
    const messageEl = document.getElementById('alertMessage');
    const titleEl = overlay.querySelector('h3');
    const okBtn = document.getElementById('alertOkBtn');

    titleEl.textContent = title;
    messageEl.textContent = message;

    overlay.classList.remove('hidden');

    okBtn.onclick = function() {
        overlay.classList.add('hidden');
        if (typeof onClick === 'function') {
            onClick();
        }
    };

    // Закрытие по клику вне окна
    overlay.onclick = function(e) {
        if (e.target === overlay) {
            overlay.classList.add('hidden');
        }
    };
}