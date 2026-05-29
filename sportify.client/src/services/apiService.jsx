import { api } from "../api/api";

// Aca van los endpoints que llamamos desde las paginas.

// Controller : PagarResto
export const getCantClasesAPagar = (id) =>
	api.get("/PagarResto/CantidadClases", {
		params: { id },
	});
export const getClasesAPagar = (id) =>
	api.get("/PagarResto/ClasesPagar", {
		params: { id },
	});

// Controller: PagarRestoHelper
export const getPrecioAPagarResto = (params) =>
	api.get("/PagarRestoHelper/precio", {params});

export const onSuccessResto = (claseRealIds) => api.post("/PagarRestoHelper/success", claseRealIds);
// ESTO ES LO QUE EJECUTA PAGAR RESTO Y PAGAR SEÑA CUAND HAY UN TIME OUT TODO: CAMBIARLE EL NORMBRE
export const onFailResto = (preferenceId) => api.post("/PagarRestoHelper/fail", {preferenceId});
export const onFailRestoNormal = () => api.post("/PagarRestoHelper/failNormal");
export const getRestoPaymentStatus = (preferenceId) =>
	api.get("/PagarRestoHelper/payment-status", {
		params: { preferenceId },
	});

// Controller: PagarSeñaHelper
export const onSuccessSeña = (claseRealIds) => api.post("/PagarSeñaHelper/success", claseRealIds);
export const onFailSeñaNormal = (claseRealIds) => api.post("/PagarSeñaHelper/failNormal", claseRealIds);

// Controller: MercadoPago
export const createMercadoPagoPreference = (payload) =>
	api.post("/MercadoPago/preference", payload);

// Controller: PagarConTarjeta
export const realizarPago = (datosTarjeta) => api.post("/PagarConTarjeta/pagar", datosTarjeta);
export const descontarMonto = (datosTarjeta) => api.post("/PagarConTarjeta/descontarMonto", datosTarjeta);
