import { auth } from './auth.js';
import { validateDirectoryName, validateFileName } from './validationRepository.js';
import { showAlert } from './custom_alert.js';

const user = await auth.getUser();
if (user == null) {
    window.location.href = '/signin';
}


const parts = window.location.pathname.split('/').filter(part => part !== '');
if (parts.length !== 2) {
    throw new Error('Неверный формат URI. Ожидается {int}/{str}.');
}

const [intPart, strPart] = parts;

// Преобразуем первую часть в число
const hostId = parseInt(intPart, 10);
if (isNaN(hostId)) {
    throw new Error('Первая часть URI не является числом.');
}

// Вторая часть — строка
const projectName = strPart;
const initialPath = projectName;

const d_list = document.getElementById('d_list');
const f_list = document.getElementById('f_list');
const back = document.getElementById('back');

const editor = CodeMirror.fromTextArea(document.getElementById("file-content"), {
    mode: "text/x-csharp",
    theme: "default",
    lineNumbers: true,
    matchBrackets: true,
    styleActiveLine: true,
    readOnly: true
});

const consoleArea = document.getElementById('console');

// fileContentArea.value = "";
editor.setValue("");

let currentPath = '';
let currentOpenedFilePath = '';

async function loadFileContent(filePath) {
    currentOpenedFilePath = filePath;
    try {
        const response = await fetch(`/api/file/${hostId}/${projectName}/content?path=/${filePath}`, {
            method: 'GET',
            headers: auth.headers()
        });

        if (!response.ok) {
            throw new Error(`Ошибка загрузки файла: ${response.status}`);
        }

        const content = await response.text();
        // fileContentArea.value = content;
        // fileContentArea.readOnly = false;
        editor.setValue(content);
    } catch (error) {
        console.error('Ошибка при загрузке содержимого файла:', error);
        // fileContentArea.value = `Ошибка загрузки: ${error.message}`;
        // fileContentArea.readOnly = true;
        editor.setValue(`Ошибка загрузки: ${error.message}`);
    }
}

async function render_dir(path) {
    currentPath = path;

    d_list.innerHTML = '';
    f_list.innerHTML = '';
    back.innerHTML = '';

    var response = await fetch(`/api/directory/${hostId}/${projectName}/content?path=/${path}`, {
        method: 'GET',
        headers: auth.headers()
    });
    if (!response.ok) {
        window.location.href = '/signin';
    }
    var result = await response.json();

    if (path && path.split('/').length > 1) {
        const parentPath = path.split('/').slice(0, -1).join('/');

        const listItem = document.createElement('li');

        const link = document.createElement('a');
        link.href = '#';
        link.className = 'directory-item';
        link.textContent = '..';
        link.addEventListener('click', (e) => {
            e.preventDefault();
            render_dir(parentPath);
        });

        listItem.appendChild(link);
        back.appendChild(listItem);
    }

    if (result.directories != null) {
        result.directories.forEach(rep => {
            const listItem = document.createElement('li');

            const img = document.createElement('img');
            img.src = 'image/folder_q.png';
            img.alt = 'Д';
            img.className = 'icon';

            const link = document.createElement('a');
            link.href = '#';
            link.className = 'directory-item';
            link.textContent = rep;
            const newPath = currentPath ? `${currentPath}/${rep}` : rep;
            link.addEventListener('click', (e) => {
                e.preventDefault();
                render_dir(newPath);
            });

            const div = document.createElement('div');
            div.style = 'display: flex; flex-direction: row; align-items: center;';
            div.appendChild(img);
            div.appendChild(link);
            listItem.appendChild(div);

            d_list.appendChild(listItem);
        });
    }

    if (result.files != null) {
        result.files.forEach(rep => {
            const listItem = document.createElement('li');

            const img = document.createElement('img');
            img.src = 'image/file_q.png';
            img.alt = 'Ф';
            img.className = 'icon';

            const link = document.createElement('a');
            link.href = '#';
            link.className = 'directory-item';
            link.textContent = rep;
            const filePath = currentPath ? `${currentPath}/${rep}` : rep;
            link.addEventListener('click', (e) => {
                e.preventDefault();
                loadFileContent(filePath);
            });

            const div = document.createElement('div');
            div.style = 'display: flex; flex-direction: row; align-items: center;';
            div.appendChild(img);
            div.appendChild(link);
            listItem.appendChild(div);

            f_list.appendChild(listItem);
        });
    }
}

await render_dir(initialPath);

async function runProject() {
    try {
        consoleArea.value = "";

        const response = await fetch(`/api/project/${hostId}/${projectName}/show`, {
            method: 'POST',
            headers: auth.headers()
        });

        const reader = response.body.getReader();
        const decoder = new TextDecoder();

        while (true) {
            const { done, value } = await reader.read();
            if (done) break;

            const text = decoder.decode(value);
            const lines = text.split('\n');
            for (const line of lines) {
                if (line.startsWith('data: ')) {
                    const data = line.slice(6);
                    consoleArea.value += `${data}\n`;
                }
            }
        }

        if (!response.ok) {
            let errorMessage = `Ошибка запуска проекта: ${response.status}`;
            throw new Error(errorMessage);
        }
    } catch (error) {
        console.error('Ошибка при запуске проекта:', error);
        showAlert(`Ошибка запуска: ${error.message}`, 'Ошибка');
    }
}

// await runProject();