import { auth } from './auth.js';
import { validateCSharpProjectName } from './validationProject.js';
import { showAlert } from './custom_alert.js';

const user = await auth.getUser();
if (user == null) {
    window.location.href = '/signin';
}

const form = document.getElementById('newproj');
form.addEventListener("submit", async (e) => {
    e.preventDefault();

    const name = document.getElementById('input-name').value;

    var errors = validateCSharpProjectName(name);
    if (!errors.length == 0) {
        showAlert(errors.join('\n'), 'Ошибка');
        return;
    }

    const response = await fetch('/api/project/new', {
        method: 'POST',
        headers: auth.headers(),
        body: JSON.stringify({ name })
    });

    if (!response.ok) {
        if (response.status === 400){
            showAlert('Такой проект уже есть', 'Ошибка');
            return;
        }
        showAlert('Неизвестная ошибка', '');
    } else {
        window.location.href = `/${name}`;
    }
});