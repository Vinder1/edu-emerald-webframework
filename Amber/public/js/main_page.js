import { auth } from './auth.js';

const user = await auth.getUser();
if (user == null){
    const header = document.getElementById('header');
    header.style = 'display: none;';
}