import { api } from "../api/api";

export  const Registrar = (datosToSend) => {
    // Le pasamos el header 'multipart/form-data' de la forma en que a Axios le gusta
    return api.post('auth/register-user', datosToSend, {
        headers: {
            'Content-Type': 'multipart/form-data'
        }
    });
}

/* SESION */

export const LoginUser = (datosLogin) => {
    return api.post('auth/login-user', datosLogin);
}

export const LogoutUser = (refreshToken) => {
    return api.post('auth/logout-user', { refreshToken });
}

export const CrearProfesor = async (datosProfe) => {
    const response = await api.post('/Profesor/crear-profesor', datosProfe, {
        headers: { 'Content-Type': undefined }
    });
    return response.data;
}


/* TURNOS Y CRONOGRAMA */


// Obtener el cronograma
export const getCronograma = (params) => api.get('/Clase/cronograma', {params});

// Obtengo las proxims clases del usuario
export const getProximasClases = () => api.get(`/turno/proximos`);

// Salir lista de espera
export const salirLista = (idClaseReal) => api.delete(`/turno/lista-espera/${idClaseReal}`)

// Verificar si tiene cupon
export const tieneCupon = () => api.get('/PagarSeniaHelper/cupon')

// Verificar si tiene membresia vigente
export const hasMembresiaVigente = (idClaseCronograma) => api.get(`/PagarSeniaHelper/haveMembresia/${idClaseCronograma}`)

// Reservar turno con cupon
export const reservarTurnoCupon = (idClaseReal) => api.post(`/turno/reservar-cupon/${idClaseReal}`);

// Cancelar turno
export const cancelarTurno = (idClaseReal) => api.delete(`/turno/cancelar/${idClaseReal}`);

// Confirmr turno
export const confirmarTurno = (idClaseReal) => api.put(`/turno/confirmar/${idClaseReal}`);

// Obtener consecuencia de cancelar turno
export const getConsecuencia = (idClaseReal) => api.get(`/turno/cancelar/${idClaseReal}`)

// Obtener reseñas
export const getResenias = (idClaseCronograma) => api.get(`/resenia/clase-cronograma/${idClaseCronograma}`)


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
export const editarClaseReal = async (datosClase) => {
    const response = await api.put('/clase/editarReal', datosClase);
    return response.data;
};
export const getAnotados = async (id) => {
    const response = await api.get('/clase/getAnotados', { params: { id } });
    return response.data;
}
export const getClasesCronograma = async () => {
    const response = await api.get('/clase/clasesCronograma');
    return response.data;
}
export const getReales = async () => {
    const response = await api.get('/clase/reales');
    return response.data;
}
export const getClaseEliminadas = async () => {
    const response =await api.get('/clase/clasesEliminadas');
    return response.data;
}
export const getClaseRealesEliminadas = async () => {
    const response =await api.get('/clase/clasesrealesEliminadas');
    return response.data;
}
export const eliminarClase = async (id) => {
    const response = await api.put('/clase/eliminar',id);
    return response.data;
}
export const cancelarClase = async (id) => {
    const response = await api.put('/clase/cancelar',id);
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
export const agregarEspera = async (id) =>{
    const response = await api.post(`/turno/lista-espera/${id}`);
    return response.data; 
}
export const iniciarReservaMembresia = async (idClasesReales) =>{
    const response = await api.post(`/turno/iniciarReservaMembresia`,idClasesReales);
    return response.data;
}
export const onFailMembresia = async (idClasesReales) =>{
    const response = await api.post(`/turno/failMembresia`,idClasesReales);
    return response.data;
}
export const onSuccessMembresia = async (dto) =>{
    const response = await api.post(`/turno/successMembresia`,dto);
    return response.data;
}
export const onSuccessMembresiaRenovada = async (idClasesReales) =>{
    const response = await api.post(`/turno/successMembresiaRenovada`,idClasesReales);
    return response.data;
}
export const getClasesReales = async (id) => {
    const response = await api.get('/clase/clasesReales', {params: { id }});
    return response.data;
}
export const getRealesProfesor = async () => {
    const response = await api.get('/clase/realesProfesor');
    return response.data;
}
export const getClasesPasadas = async () => {
    const response = await api.get('/clase/getclasespasadas');
    return response.data;
}
export const getClasesPasadasprof = async () => {
    const response = await api.get('/clase/getclasespasadasprof');
    return response.data;
}


export const isVencimientoMayorSigMes = (params) => api.get("/Turno/isVencimientoMayorSigMes", {params});
export const getMembresias = () => api.get("/Turno/getMembresias");
export const getClasesRealesConListaDeIds = (params) => api.get("/Clase/getClasesRealesConListaDeIds", {params});
export const hasCuposMembresia = (params) => api.get("/Turno/hasCuposMembresia", {params});
export const getPrecioMembresia = (params) => api.get("/Turno/getPrecioMembresia", {params});
export const getPrecioMembresiaRenovada = (params) => api.get("/Turno/getPrecioMembresiaRenovada", {params});

export const getClasesRealesRenovar = (params) => api.get("/Clase/clasesRealesRenovar", {params});
export const getClasesRealesMesAct = (params) => api.get("/Clase/clasesRealesMesAct", {params});
// Funcionalidades para perfil del profe
export const getPerfilProfe = () => api.get("/api/user/perfil");

export const putEditarNombreApellidoProfe = (nombre, apellido) => api.put("/api/user/nombre-apellido", { nombre, apellido });

export const putEditarContraseniaProfe = (contraseniaNueva, contraseniaRepetir) => api.put("/api/user/contrasenia", { contraseniaNueva, contraseniaRepetir });



export const getPerfilUsuario = () => api.get("/api/user/perfil");

export const putEditarNombreApellido = (nombre, apellido) => api.put("/api/user/nombre-apellido", { nombre, apellido });

export const putEditarContrasenia = (contraseniaNueva, contraseniaRepetir) => api.put("/api/user/contrasenia", { contraseniaNueva, contraseniaRepetir });

export const getHistorial = (EstadoHistorial) => api.get(`api/user/historial-clases?filtro=${EstadoHistorial}`);

export const getUsuarios = (filtroUser) => api.get(`api/usuarios/?filtro=${filtroUser}`);

export const getClasesFaltadasRecargo = () => api.get("/api/user/clases-faltadas-recargo");

export const deleteUsuario = (id) => api.delete(`/api/user/eliminar/${id}`);

export const putEditarPlanilla = (planilla) => {
    const formData = new FormData();
    formData.append("planilla", planilla);

    return api.put("/api/user/planilla", formData, {
        headers: {
            "Content-Type": "multipart/form-data"
        }
    });
};

// Obtener el nombre y apellido para la nav bar
export const getNombre = () => api.get("/api/user/nombre");


/* PAGOS */


// Controller : PagarResto
export const getCantClasesAPagar = () =>
	api.get("/PagarResto/CantidadClases");
export const getClasesAPagar = () =>
	api.get("/PagarResto/ClasesPagar");

// Controller: PagarRestoHelper
export const getPrecioAPagarResto = (params) =>
	api.get("/PagarRestoHelper/precio", {params});

export const onSuccessResto = (claseRealIds) => api.post("/PagarRestoHelper/success", claseRealIds);

// ESTO ES LO QUE EJECUTA PAGAR RESTO Y PAGAR SEniA CUAND HAY UN TIME OUT TODO: CAMBIARLE EL NORMBRE
export const onFailResto = (preferenceId) => api.post("/PagarRestoHelper/fail", {preferenceId});

export const onFailRestoNormal = () => api.post("/PagarRestoHelper/failNormal");
export const getRestoPaymentStatus = (preferenceId) =>
	api.get("/PagarRestoHelper/payment-status", {
		params: { preferenceId },
	});

// Controller: PagarSeniaHelper
export const onSuccessSenia = (claseRealIds) => api.post("/PagarSeniaHelper/success", claseRealIds);
export const onFailSeniaNormal = (claseRealIds) => api.post("/PagarSeniaHelper/failNormal", claseRealIds);
export const getPrecioAPagarSenia = (params) => api.get("/PagarSeniaHelper/precio", {params});

export const getHasCupon = () => api.get("/PagarSeniaHelper/tieneCupon");
export const getHasRecargo = () => api.get("/PagarSeniaHelper/recargo");

export const onSuccessCompleto = (idClaseReal) => api.post("/PagarCompleto/PagarCompletoExito", idClaseReal);

export const onFailCompleto = (idClaseReal) => api.post("/PagarCompleto/PagarCompletoFalla", idClaseReal);

export const onSuccessLista = (idClaseReal) => api.post("/PagarCompleto/ConfirmarEsperaExito", idClaseReal);

export const getPrecioAPagarCompleto = (idClaseReal) => api.get(`/PagarCompleto/GetPrecio/${idClaseReal}`);




// Controller: MercadoPago
export const createMercadoPagoPreference = (payload) =>
	api.post("/MercadoPago/preference", payload);

// Controller: PagarConTarjeta
export const realizarPago = (datosTarjeta) => api.post("/PagarConTarjeta/pagar", datosTarjeta);
export const descontarMonto = (datosTarjeta) => api.post("/PagarConTarjeta/descontarMonto", datosTarjeta);


// Controller: QrController
export const validateQrGeneration = (params) => api.get("/Qr/validateQr", {params});
export const getQrImage = (url) => api.get("/Qr/generar", {
    params: { url },
    responseType: "blob",
});

// Controller: AsistenciaController
export const validateCompleto = (params) => api.get("/Asistencia/validateCompleto", {params});
export const getClaseCronogramaId = (params) => api.get("/Asistencia/getClaseCronogramaId", {params});
export const validateSeniado = (params) => api.get("/Asistencia/validateSeniado", {params});
export const validateReservado = (params) => api.get("/Asistencia/validateReservado", {params});
export const validateYaAsistio = (params) => api.get("/Asistencia/validateYaAsistio", {params});
export const setAsistencia = (idClase) => api.put(`/Asistencia/setAsistencia/${idClase}`);

// Controller: Resenia
export const crearResenia = (reseniaData) => api.post("/Resenia/resenia", reseniaData);

// Controller: ClaseController
export const getUsuariosXClase = async (idClase) => {
    const response = await api.get('/Clase/usuariosXClase', { params: { idClase } });
    return response.data;
}
// Estadisticas
export const getStatsGanancias = (fechaDesde, fechaHasta) => api.get("/api/Stats/stats-ganancias", {
    params: {
        fechaDesde,
        fechaHasta
    }
});

export const getStatsMembresias = (fechaDesde, fechaHasta) => api.get("/api/Stats/stats-membresias", {
    params: {
        fechaDesde,
        fechaHasta
    }
});

export const getStatsAsistencia = (fechaDesde, fechaHasta) => api.get("/api/Stats/stats-asistencia", {
    params: {
        fechaDesde,
        fechaHasta
    }
});

export const getStatsActividades = (fechaDesde, fechaHasta, actividad) => api.get("/api/Stats/stats-actividades", {
    params: {
        fechaDesde,
        fechaHasta,
        actividad
    }
});
