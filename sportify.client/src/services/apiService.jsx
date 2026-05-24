import { api } from "../api/api";
export  const Registrar = (datosToSend) => {
    // Le pasamos el header 'multipart/form-data' de la forma en que a Axios le gusta
    return api.post('auth/register-user', datosToSend, {
        headers: {
            'Content-Type': 'multipart/form-data'
        }
    });
}

export const LoginUser = (datosLogin) => {
    return api.post('auth/login-user', datosLogin);
}

export const LogoutUser = (refreshToken) => {
    return api.post('auth/logout-user', { refreshToken });
}

// Aquí puedes agregar todas las funciones que necesites para interactuar con tu API.

// Aca van los endpoints que llamamos desde las paginas. Por ejemplo:
//
// Registra el usuario con los datos pasados
// export const registerUser = (userData) => api.post('/registro', userData);