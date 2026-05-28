import axios from 'axios'; // Trae la librería Axios, que es la que se encarga de hacer los llamados HTTP al backend.
import { useEffect, useRef, useState } from "react"; 

// Creación de la instancia base.
export const api = axios.create({ // Crea una config personalizada de Axios.
    baseURL: 'http://localhost:8080/api', //La raíz del servidor.
    headers: {
        'Content-Type': 'application/json', // Le avisa al backend que la info que le mando en los Post viaja en formato JSON.
    },
});

// Agregamos un interceptor para incluir el token en cada solicitud
api.interceptors.request.use(config => { // config es un objeto que contiene todo lo que tiene la petición actual.
    const token = localStorage.getItem('token');
    if (token) {
        // Se lo inyectamos en las cabeceras HTTP como Bearer Token
        config.headers['Authorization'] = `Bearer ${token}`; // Bearer + token es el estándar que exige el back en .NET para validar la seguridad y los roles.
    }
    return config; // Deja que la petición siga su viaje al servidor, ahora ya 'inyectada' con el token.

    }, error => {
        return Promise.reject(error);
    }
);

// Interceptor de respuesta. Este es el que se encarga de detectar si el token expiró (401) y pedir uno nuevo usando el refresh token.
api.interceptors.response.use(
    (response) => response, // Si el servidor responde con un estado exitoso, el interceptor no hace nada y deja pasar la rta limpia.
    async (error) => {
        const originalRequest = error.config; // Caso contrario (rt con error) se guarda el request original por si hay que intentarlo más adelante.

        if (error.response && error.response.status === 401 && !originalRequest._retry) { // 401 -> Unauthorized, osea que el token ya no es válido.
            originalRequest._retry = true; // Evitamos bucles infinitos de reintentos

            try {
                const refreshToken = localStorage.getItem('refreshToken');
                
                // Si no existe un refresh token, entonces el user nunca se logueó o ya cerró sesión.
                if (!refreshToken) {
                    cerrarSesionForzado(); // Rompe la ejecución.
                    return Promise.reject(error);
                }

                // Llamamos al backend para pedir nuevos tokens. 
                // IMPORTANTE: Usamos 'axios' directo y NO 'api' para que no use el interceptor viejo y cause conflicto.
                // Post al endponint del back mandándole el refreshToken viejo para pedir tokens nuevos
                const response = await axios.post('https://localhost:7124/api/auth/refresh-user', {
                    refreshToken: refreshToken
                });

                if (response.status === 200) { // Si el back acepta el refresh token.
                    const { token, refreshToken: nuevoRefreshToken } = response.data;

                    // Actualizamos el localStorage con el nuevo par de tokens
                    localStorage.setItem('token', token);
                    if (nuevoRefreshToken) {
                        localStorage.setItem('refreshToken', nuevoRefreshToken);
                    }

                    // Le ponemos el nuevo token a la petición que originalmente había fallado
                    originalRequest.headers['Authorization'] = `Bearer ${token}`;

                    // Volvemos a ejecutar la petición original y devolvemos su resultado
                    return api(originalRequest);
                }
            } catch (refreshError) {
                console.error('El Refresh Token también expiró o falló. Forzando logout.', refreshError);
                cerrarSesionForzado();
                return Promise.reject(refreshError);
            }
        }

        // Si es cualquier otro error (400, 404, 500, etc.), lo dejamos pasar para que lo maneje el catch de tu componente
        return Promise.reject(error);
    }
);

// Función auxiliar para limpiar la basura del localStorage si todo falla
const cerrarSesionForzado = () => {
    localStorage.removeItem('token');
    localStorage.removeItem('refreshToken');
    localStorage.removeItem('userId');
    localStorage.removeItem('userRol');
    
    // Redirección directa al login
    window.location.href = '/login'; 
};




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


import axios from "axios";
import { useEffect, useRef, useState } from "react";

export const getCronograma = (params) => api.get('/Clase/cronograma', {params});

// Temporal pasado como parametro idUsuario
export const getProximasClases = (idUsuario) => api.get(`/turno/proximos/${idUsuario}`);



export const createClass = () => api.post("/Clase");
// 1. OBTENER PROFESORES
export const getProfesores = async () => {
    const response = await api.get('/profesor/profesores');
    return response.data; // Extraemos la info real del cascarón de Axios
};

// 2. OBTENER DÍAS
export const getDias = async () => {
    const response = await api.get('/enum/getDias');
    return response.data;
};

// 3. OBTENER ACTIVIDADES
export const getActividades = async () => {
    const response = await api.get('/enum/getActividades');
    return response.data;
};

// 4. OBTENER CLASE POR ID
export const getClase = async (id) => {
    const response = await api.get(`/clase/${id}`);
    return response.data;
};

// 5. CREAR CLASE
// (Para POST y PUT a veces devolvemos todo el response por si necesitamos ver el status)
export const crearClase = async (datosClase) => {
    const response = await api.post('/clase/crearClase', datosClase);
    return response.data; 
};

// 6. EDITAR CLASE
export const editarClase = async (datosClase) => {
    const response = await api.put('/clase/editar', datosClase);
    return response.data;
};
// Aca van los endpoints que llamamos desde las paginas. Por ejemplo:
//
// Registra el usuario con los datos pasados
// export const registerUser = (userData) => api.post('/registro', userData);
