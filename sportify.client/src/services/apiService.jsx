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

// Obtener el cronograma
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

export const getClasesCronograma = async () => {
    const response = await api.get('/clase/clasesCronograma');
    return response.data;
}
export const eliminarClase = async (id) => {
    const response = await api.put('/clase/eliminar',id);
    return response.data;
}
export const getClaseReal = async (id) => {
    const response = await api.get('/clase/getreal', { params: { id } });
    return response.data;
}
export const reservarTurno = async (id) =>{
    const response = await api.post(`/turno/reservar/${id}`);
    return response.data;
}
export const agegarEspera = async (id) =>{
    const response = await api.post(`/turno/lista-espera/${id}`);
    return response.data; 
}
export const reservarMembresia = async (id) =>{
    const response = await api.post(`/turno/reservar/${id}`);
    return response.data;
}
export const getClasesReales = async (id) => {
    const response = await api.get('/clase/clasesreales', {params: { id }});
    return response.data;
}

import axios from "axios";
import { useEffect, useRef, useState } from "react";

export const getPerfilUsuario = () => api.get("/api/user/perfil");
export const putEditarNombreApellido = (nombre, apellido) => api.put("/api/user/nombre-apellido", { nombre, apellido });
export const putEditarContrasenia = (contraseniaNueva, contraseniaRepetir) => api.put("/api/user/contrasenia", { contraseniaNueva, contraseniaRepetir });
export const getHistorial = (EstadoHistorial) => api.get(`api/user/historial-clases?filtro=${EstadoHistorial}`);
export const putEditarPlanilla = (planilla) => {
    const formData = new FormData();
    formData.append("planilla", planilla);

    return api.put("/api/user/planilla", formData, {
        headers: {
            "Content-Type": "multipart/form-data"
        }
    });
};

// Aca van los endpoints que llamamos desde las paginas. Por ejemplo:
//
// Registra el usuario con los datos pasados
// export const registerUser = (userData) => api.post('/registro', userData);
