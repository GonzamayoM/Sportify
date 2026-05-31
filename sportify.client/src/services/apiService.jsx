import { api } from "../api/api";

import axios from "axios";
import { useEffect, useRef, useState } from "react";

export const getPerfilUsuario = () => api.get("/api/user/perfil");
export const putEditarNombreApellido = (nombre, apellido) => api.put("/api/user/nombre-apellido", { nombre, apellido });
export const putEditarContrasenia = (contraseniaNueva, contraseniaRepetir) => api.put("/api/user/contrasenia", { contraseniaNueva, contraseniaRepetir });
export const getHistorial = (EstadoHistorial) => api.get(`api/user/historial-clases?filtro=${EstadoHistorial}`);
export const getUsuarios = () => api.get("/api/usuarios");
export const getClasesFaltadasRecargo = () => api.get("/api/user/clases-faltadas-recargo");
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