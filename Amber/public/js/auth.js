export const auth = {
    isSignedInLight() {
        return this.getToken() != null;
    },

    getToken() {
        const token = localStorage.getItem("token");
        return token;
    },

    async getUser() {
        const response = await fetch('/api/getLocalUser', {
            method: 'GET',
            headers: this.headers()
        });
        const newToken = response.headers.get('X-New-Token');
        if (newToken) {
            this.setToken(newToken);
        }
        if (!response.ok) {
            this.clear();
            return null;
        }
        var result = await response.json();
        return result.user;
    },

    setToken(value) {
        localStorage.setItem("token", value);
    },

    headers() {
        const headers = { "Content-Type": "application/json" };
        const token = this.getToken();
        if (token) {
            headers["Authorization"] = `Bearer ${token}`;
        }
        return headers;
    },

    clear() {
        //document.cookie = 'login=; expires=Thu, 01 Jan 1970 00:00:00 GMT; path=/';
        localStorage.removeItem("token");
    }
}