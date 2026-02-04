import { auth } from './auth.js';

const user = await auth.getUser();
if (user == null) {
    window.location.href = '/signin';
}

const list = document.getElementById('list');

var response = await fetch('/api/repos', {
    method: 'GET',
    headers: auth.headers()
});
if (!response.ok) {
    window.location.href = '/signin';
}
var result = await response.json();
if (result.repos != null) {
    result.repos.forEach(rep => {
        const listItem = document.createElement('li');

        const img = document.createElement('img');
        img.src = 'image/code_q.png';
        img.alt = 'К';
        img.className = 'icon';

        const link = document.createElement('a');
        link.href = `/${rep}`;
        link.className = 'directory-item';
        link.textContent = rep;

        const div  = document.createElement('div');
        div.style = 'display: flex; flex-direction: row; align-items: center;';
        div.appendChild(img);
        div.appendChild(link);
        listItem.appendChild(div);

        list.appendChild(listItem);
    });
}

const logo = document.getElementById('logo');
logo.innerHTML = `Добро пожаловать, ${user.username}!`;