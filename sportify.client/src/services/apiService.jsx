import { api } from "../api/api";
export const getProfesores = () => {
    return api.get('/Profesor/profesores');
};

// Crear una nueva clase en el cronograma
export const crearClase = (datosClase) => {
    return api.post('/clase', datosClase);
};
export const editarClase = (datosClase) => {
    // La ruta debe coincidir con [Route("api/[controller]")] y [HttpPut("editar")]
    return api.put('/api/clase/editar', datosClase);
};
// Aca van los endpoints que llamamos desde las paginas. Por ejemplo:
//
// Registra el usuario con los datos pasados
// export const registerUser = (userData) => api.post('/registro', userData);