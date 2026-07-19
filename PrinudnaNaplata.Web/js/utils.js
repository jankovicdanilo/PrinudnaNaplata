const API_URL = 'https://localhost:7206/api';
const pageSize = 10;

function getToken(){
    return localStorage.getItem('token');
}

function getBool(id){
    const val = document.getElementById(id).value;
    if(val === '')
        return null;
    return val === 'true';
}

async function apiFetch(url, options = {}) {
    try {
        const response = await fetch(url, {
            ...options,
            headers: {
                'Authorization': `Bearer ${getToken()}`,
                ...options.headers
            },
            credentials: 'include'
        });

        if (response.status === 401) {
            window.location.href = 'index.html';
            return null;
        }

        if (!response.ok) {
            throw new Error(`Request failed: ${response.status}`);
        }

        const json = await response.json();
        return json.data;

    } catch (error) {
        console.error('apiFetch error:', error);
        return null;
    }
}

function formatDate(dateStr){
    if(!dateStr)
        return '';
    return new Date(dateStr).toLocaleDateString('sr-RS');
}

function debounce(fn, delay = 400) {
    let timer;
    return function(...args) {
        clearTimeout(timer);
        timer = setTimeout(() => fn(...args), delay);
    }
}

function setLoading(show) {
    document.getElementById('loadingOverlay').classList.toggle('show', show);
}