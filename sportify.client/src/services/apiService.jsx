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