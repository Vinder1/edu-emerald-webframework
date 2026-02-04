import { auth } from './auth.js';
import { showAlert } from './custom_alert.js';

const user = await auth.getUser();
if (user == null){
    window.location.href = '/signin';
}

document.getElementById('input-login').value = user.login;
document.getElementById('input-name').value = user.username;
document.getElementById('input-password').value = '';

const form = document.getElementById('sign-in');
form.addEventListener("submit", async (e) => {
    e.preventDefault();

    if (e.submitter.id == "delete-btn") {
        showAlert('Вы только что снесли свой аккаунт. Поздравляю!', 'Победа');
        const response2 = await fetch(`/profile`, {
            method: 'DELETE',
            headers: auth.headers()
        });
        auth.clear();
        const result = await response2.json();
        if (result.redirect) {
            window.location.href = result.redirect;
        } else {
            window.location.href = '/home';
        }
        return;
    }

    const password = document.getElementById('input-password').value;
    const username = document.getElementById('input-name').value;

    var response = await fetch('/profile/update', {
        method: 'PUT',
        headers: auth.headers(),
        body: JSON.stringify({ username, password })
    });
    var result = await response.json();
    if (!response.ok){
        if (result.errors) {
            showAlert(result.errors.join('\n'), 'Ошибка');    
        } else {
            showAlert('Пользователь с таким логином уже существует.', 'Ошибка');
        }
        return;
    }
    showAlert('Данные обновлены!', 'Успешно!');
});
