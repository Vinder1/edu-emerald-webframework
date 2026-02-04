import { auth } from './auth.js';
import { validateDirectoryName, validateFileName } from './validationRepository.js';
import { showAlert } from './custom_alert.js';

const user = await auth.getUser();
if (user == null) {
    window.location.href = '/signin';
}

const d_list = document.getElementById('d_list');
const f_list = document.getElementById('f_list');
const back = document.getElementById('back');
// const fileContentArea = document.getElementById('file-content');
const saveFileBtn = document.getElementById('save-file-btn');
const deleteFileBtn = document.getElementById('delete-file-btn');
const runProjectBtn = document.getElementById('run-project-btn');
const downloadBtn = document.getElementById('download-btn');
const deleteDirBtn = document.getElementById('delete-dir-btn');

const editor = CodeMirror.fromTextArea(document.getElementById("file-content"), {
    mode: "text/x-csharp",
    theme: "default",
    lineNumbers: true,
    matchBrackets: true,
    //lineWrapping: true,
    styleActiveLine: true,
    extraKeys: {
        "Ctrl-Space": "autocomplete",
        "Ctrl-S": function (cm) {
            if (currentOpenedFilePath) {
                saveFileContent(currentOpenedFilePath);
            } else {
                // alert('Нет открытого файла для сохранения.');
                showAlert('Нет открытого файла для сохранения.', 'Ошибка');
            }
        },
        "Ctrl-/": "toggleComment",
        // "Ctrl-Tab": "indentMore",
        "Shift-Tab": "indentLess"
    }
});
editor.setOption("readOnly", true);
// editor.on("inputRead", function(cm, change) {
//     CodeMirror.commands.autocomplete(cm, null, { completeSingle: false });
// });

const consoleArea = document.getElementById('console');

// fileContentArea.value = "";
editor.setValue("");

let currentPath = '';
let currentOpenedFilePath = '';

async function loadFileContent(filePath) {
    currentOpenedFilePath = filePath;
    try {
        const response = await fetch(`/api/file/content?path=/${filePath}`, {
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
        editor.setOption("readOnly", false);
        saveFileBtn.style.display = 'inline-block';
        deleteFileBtn.style.display = 'inline-block';
    } catch (error) {
        console.error('Ошибка при загрузке содержимого файла:', error);
        // fileContentArea.value = `Ошибка загрузки: ${error.message}`;
        // fileContentArea.readOnly = true;
        editor.setValue(`Ошибка загрузки: ${error.message}`);
        editor.setOption("readOnly", true);
        saveFileBtn.style.display = 'none';
        deleteFileBtn.style.display = 'none';
    }
}

async function saveFileContent(filePath) {
    const newContent = editor.getValue(); //fileContentArea.value;

    try {
        const response = await fetch(`/api/file/content?path=/${filePath}`, { // <-- Предполагаемый endpoint
            method: 'PUT',
            headers: {
                ...auth.headers(),
                'Content-Type': 'text/plain'
            },
            body: newContent
        });

        if (!response.ok) {
            throw new Error(`Ошибка сохранения файла: ${response.status}`);
        }

        // alert('Файл успешно сохранён!');
        showAlert('Файл успешно сохранён', 'Успешно!');
    } catch (error) {
        console.error('Ошибка при сохранении файла:', error);
        //alert();
        showAlert(`Ошибка сохранения: ${error.message}`, 'Ошибка!');
    }
}

saveFileBtn.addEventListener('click', () => {
    if (currentOpenedFilePath) {
        saveFileContent(currentOpenedFilePath);
    } else {
        // alert();
        showAlert('Нет открытого файла для сохранения.', 'Успешно!');
    }
});

async function render_dir(path) {
    currentPath = path;

    d_list.innerHTML = '';
    f_list.innerHTML = '';
    back.innerHTML = '';

    var response = await fetch(`/api/directory/content?path=/${path}`, {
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

            // <img src="image/folder_q.png" alt="Директория" class="icon"></img>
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

            // listItem.appendChild(img);
            // listItem.appendChild(link);
            d_list.appendChild(listItem);
        });
    }

    if (result.files != null) {
        result.files.forEach(rep => {
            const listItem = document.createElement('li');
            // listItem.className = 'file';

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

    if (currentPath == initialPath) {
        deleteDirBtn.style.display = 'none';
    } else {
        deleteDirBtn.style.display = 'inline-block';
    }
}

async function deleteDirContent(dirPath) {
    try {
        const response = await fetch(`/api/directory/delete?path=/${dirPath}`, { // <-- Предполагаемый endpoint
            method: 'DELETE',
            headers: auth.headers()
        });

        if (!response.ok) {
            throw new Error(`Ошибка удаления файла: ${response.status}`);
        }

        // alert('Файл успешно удалён!');
        showAlert('Директория успешно удалена!', 'Успешно!');

        if (currentOpenedFilePath && currentOpenedFilePath.startsWith(`${dirPath}/`)) {
            editor.setValue('');
            editor.setOption("readOnly", true);
            currentOpenedFilePath = null;
        }

        const parentPath = currentPath.split('/').slice(0, -1).join('/');
        currentPath = parentPath;
        render_dir(currentPath);
    } catch (error) {
        console.error('Ошибка при удалении директории:', error);
        showAlert(error.message, 'Ошибка!');
    }
}

deleteDirBtn.addEventListener('click', () => {
    if (currentPath) {
        if (currentPath === initialPath) {
            showAlert('Придурок, нельзя удалять корневую папку проекта!', 'Ошибка');
            return;
        }
        deleteDirContent(currentPath);
    } else {
        showAlert('Нет открытого файла для удаления.', 'Ошибка');
    }
});

async function deleteFileContent(filePath) {
    try {
        const response = await fetch(`/api/file/delete?path=/${filePath}`, { // <-- Предполагаемый endpoint
            method: 'DELETE',
            headers: auth.headers()
        });

        if (!response.ok) {
            throw new Error(`Ошибка удаления файла: ${response.status}`);
        }

        // alert('Файл успешно удалён!');
        showAlert('Файл успешно удалён!', 'Успешно!');
        editor.setValue('');
        render_dir(currentPath);
    } catch (error) {
        console.error('Ошибка при удалении файла:', error);
        showAlert(error.message, 'Ошибка!');
    }
}

deleteFileBtn.addEventListener('click', () => {
    if (currentOpenedFilePath) {
        deleteFileContent(currentOpenedFilePath);
    } else {
        showAlert('Нет открытого файла для удаления.', 'Ошибка');
    }
});

async function downloadProject() {
    try {
        const response = await fetch(`/api/zip?path=/${initialPath}`, {
            method: 'GET',
            headers: auth.headers()
        });

        if (!response.ok) {
            throw new Error(`Ошибка скачивания проекта: ${response.status}`);
        }

        const blob = await response.blob();
        const url = window.URL.createObjectURL(blob);

        const a = document.createElement('a');
        a.href = url;
        a.download = `${initialPath.split('/').pop()}.zip`;

        document.body.appendChild(a);
        a.click();

        document.body.removeChild(a);
        window.URL.revokeObjectURL(url);
    } catch (error) {
        console.error('Ошибка скачивания проекта', error);
        showAlert(error.message, 'Ошибка!');
    }
}

downloadBtn.addEventListener('click', () => {
    if (initialPath) {
        downloadProject();
    } else {
        showAlert('Нет открытого файла для удаления.', 'Ошибка');
    }
});

const parts = window.location.pathname.split('/');
let initialPath = parts[parts.length - 1];
await render_dir(initialPath);

async function runProject(projectName) {
    try {
        consoleArea.value = "";

        const response = await fetch(`/api/project/${projectName}/run`, {
            method: 'POST',
            headers: auth.headers()
        });

        const reader = response.body.getReader();
        const decoder = new TextDecoder();

        while (true) {
            const { done, value } = await reader.read();
            if (done) break;

            const text = decoder.decode(value);
            //console.log(text);
            const lines = text.split('\n');
            for (const line of lines) {
                if (line.startsWith('data: ')) {
                    const data = line.slice(6);
                    // console.log(data);
                    consoleArea.value += `${data}\n`;
                }
            }
        }

        if (!response.ok) {
            let errorMessage = `Ошибка запуска проекта: ${response.status}`;
            // try {
            //     //const errorData = await response.json(); // или response.text()
            //     if (errorData && errorData.message) {
            //         errorMessage = errorData.message;
            //     }
            // } catch (e) {
            //     // Если тело не JSON, игнорируем
            // }
            throw new Error(errorMessage);
        }

        // alert('Проект успешно запущен!');
    } catch (error) {
        console.error('Ошибка при запуске проекта:', error);
        showAlert(`Ошибка запуска: ${error.message}`, 'Ошибка');
    }
}

runProjectBtn.addEventListener('click', () => {
    if (!initialPath) {
        showAlert('Не удалось определить имя проекта для запуска. Убедитесь, что вы находитесь внутри проекта.', 'Ошибка');
        return;
    }

    showAlert(`Вы уверены, что хотите запустить проект "${initialPath}"?`, 'Подтвердите действие', () => {
        runProject(initialPath);
    });
});

async function createFile(currentPath, fileName) {
    if (!fileName) {
        showAlert('Введите имя файла.', '');
        return;
    }

    var errors = validateFileName(fileName);
    if (!errors.length == 0) {
        showAlert(errors.join('\n'), 'Ошибка!');
        return;
    }

    try {
        const response = await fetch('/api/file/new', {
            method: 'PUT',
            headers: auth.headers(),
            body: JSON.stringify({
                path: currentPath,
                name: fileName
            })
        });

        if (!response.ok) {
            const result = await response.json();
            if (result.errors) {
                showAlert(result.errors.join('\n'), 'Ошибка');
            }
        }

        console.log('Файл создан:', fileName);
        await render_dir(currentPath);
        document.getElementById('new-item-name').value = '';
    } catch (error) {
        console.error('Ошибка при создании файла:', error);
        showAlert(error.message, 'Ошибка');
    }
}

async function createDirectory(currentPath, dirName) {
    if (!dirName) {
        showAlert('Введите имя директории.', '');
        return;
    }

    var errors = validateDirectoryName(dirName);
    if (!errors.length == 0) {
        showAlert(errors.join('\n'), 'Ошибка');
        return;
    }

    try {
        const response = await fetch('/api/directory/new', { // <-- Предполагаемый endpoint
            method: 'PUT',
            headers: auth.headers(),
            body: JSON.stringify({
                path: currentPath,
                name: dirName
            })
        });

        if (!response.ok) {
            const result = await response.json();
            if (result.errors) {
                showAlert(result.errors.join('\n'), 'Ошибка');
            }
        }

        console.log('Директория создана:', dirName);
        await render_dir(currentPath);
        document.getElementById('new-item-name').value = '';
    } catch (error) {
        console.error('Ошибка при создании директории:', error);
        showAlert(error.message, 'Ошибка');
    }
}

// --- НОВОЕ: Обработчики событий для кнопок ---
document.getElementById('create-file-btn').addEventListener('click', async (e) => {
    e.preventDefault();
    const input = document.getElementById('new-item-name');
    const name = input.value.trim();

    if (!currentPath) {
        showAlert('Не удалось определить текущую директорию для создания файла.', 'Ошибка');
        return;
    }

    await createFile(currentPath, name);
});

document.getElementById('create-dir-btn').addEventListener('click', async (e) => {
    e.preventDefault();
    const input = document.getElementById('new-item-name');
    const name = input.value.trim();

    if (!currentPath) {
        showAlert('Не удалось определить текущую директорию для создания директории.', 'Ошибка');
        return;
    }

    await createDirectory(currentPath, name);
});

const deleteRepBtn = document.getElementById('delete-rep-btn');

deleteRepBtn.addEventListener('click', () => {
    showAlert(`Вы уверены, что хотите  безвозвратно удалить проект "${initialPath}"?`, 'УВАГА!', async () => {
        await fetch(`/api/project/${initialPath}/delete`, {
            method: 'DELETE',
            headers: auth.headers()
        });
        window.location.href = '/repo';
    });
});

const visibilityRadios = document.querySelectorAll('input[name="visibility"]');
const viewersSection = document.getElementById('viewers-section');
const settings = document.getElementById('settings-form');
// const addViewerBtn = document.getElementById('add-viewer-btn');
// const viewerInput = document.getElementById('viewer-input');
// const viewersList = document.getElementById('viewers-list');

const response = await fetch(`/api/project/${initialPath}/getInfo`, {
    method: 'GET',
    headers: auth.headers()
});
const project = await response.json();

let savedLink = null;

visibilityRadios.forEach(radio => {
    if (radio.value === 'private') {
        radio.checked = project.isPrivate;
    } else {
        radio.checked = !project.isPrivate;
    }
})

if (!project.isPrivate) {
    const linkElement = document.createElement('a');
    linkElement.href = `http://localhost:5000/${user.id}/${initialPath}`;
    linkElement.textContent = `http://localhost:5000/${user.id}/${initialPath}`;

    settings.appendChild(linkElement);
    savedLink = linkElement;
}

// if (project.isPrivate) {
//     viewersSection.classList.remove('hidden');
// } else {
//     viewersSection.classList.add('hidden');
// }

visibilityRadios.forEach(radio => {
    radio.addEventListener('change', async () => {
        if (radio.value === 'private' && radio.checked) {
            const response = await fetch(`/api/project/${initialPath}/isPrivate/1`, {
                method: 'POST',
                headers: auth.headers()
            });

            if (response.ok) {
                //viewersSection.classList.remove('hidden');
                settings.removeChild(savedLink);
            }
        } else {
            const response = await fetch(`/api/project/${initialPath}/isPrivate/0`, {
                method: 'POST',
                headers: auth.headers()
            });
            if (response.ok) {
                const linkElement = document.createElement('a');
                linkElement.href = `http://localhost:5000/${user.id}/${initialPath}`;
                linkElement.textContent = `http://localhost:5000/${user.id}/${initialPath}`;

                settings.appendChild(linkElement);
                savedLink = linkElement;
            }
        }
    });
});

// addViewerBtn.addEventListener('click', () => {
//     const viewerName = viewerInput.value.trim();
//     if (viewerName) {
//         const li = document.createElement('li');
//         li.textContent = viewerName;
//         const removeBtn = document.createElement('button');
//         removeBtn.textContent = '×';
//         removeBtn.className = 'remove-viewer-btn';
//         removeBtn.onclick = () => li.remove();
//         li.appendChild(removeBtn);
//         viewersList.appendChild(li);
//         viewerInput.value = '';
//     }
// });

// document.getElementById('settings-form').addEventListener('submit', (e) => {
//     e.preventDefault();
//     const formData = new FormData(e.target);
//     const visibility = formData.get('visibility');
//     const newOwner = formData.get('newOwner');

//     const viewers = [];
//     document.querySelectorAll('#viewers-list li').forEach(li => {
//         viewers.push(li.firstChild.textContent.trim());
//     });

//     console.log({
//         visibility,
//         newOwner,
//         viewers
//     });

//     // Здесь можно отправить данные на сервер
//     // fetch('/api/settings', { method: 'POST', body: JSON.stringify(...) })
// });