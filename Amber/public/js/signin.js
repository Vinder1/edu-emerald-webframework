import { auth } from './auth.js';
import { showAlert } from './custom_alert.js';

const form = document.getElementById('sign-in');
form.addEventListener("submit", async (e) => {
    e.preventDefault();

    const login = document.getElementById('input-login').value;
    const password = document.getElementById('input-password').value;
    const response = await fetch('/signin', {
        method: 'POST',
        headers: auth.headers(),
        body: JSON.stringify({ login, password })
    });
    
    if (response.ok) {
        const data = await response.json();
        auth.setToken(data.token);
    }
    else {
        showAlert('Несуществующий пользователь или неверный пароль', 'Ошибка');
        return;
    }

    window.location.href = '/repo';
});
