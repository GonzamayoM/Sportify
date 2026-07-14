import { useEffect, useMemo, useState, useRef } from "react";
import { useLocation, useNavigate } from "react-router-dom";
import { initMercadoPago, Payment } from "@mercadopago/sdk-react";
import {
    createMercadoPagoPreference,
    getPrecioAPagarCompleto, onFailCompleto,
    onFailResto,
    onFailRestoNormal,
    onFailSeniaNormal
} from "../services/apiService";
import { getPrecioAPagarResto, getPrecioAPagarSenia, getHasCupon } from "../services/apiService";
import { getRestoPaymentStatus } from "../services/apiService";
import { onFailMembresia, getPrecioMembresia, getPrecioMembresiaRenovada } from "../services/apiService";
import '../assets/styles/PagarRestoPage.css'

initMercadoPago("APP_USR-f22fb670-31af-4b9e-b7ca-55ffe138ac69");

export default function PagoConMpPage (){
    const [preferenceId, setPreferenceId] = useState("");
    const [isLoadingPreference, setIsLoadingPreference] = useState(true);
    const [error, setError] = useState("");

    const location = useLocation();
    const navigate = useNavigate();
    const data = location.state;
    const [montoReal, setMontoReal] = useState(0);
    const from = data?.from ?? sessionStorage.getItem("paymentFrom");
    const op = data?.operacion ?? sessionStorage.getItem("paymentOp");
    const selectedIds = data?.selectedIds ?? sessionStorage.getItem("paymentSelectedIds");

    const timeLimit = 300000; // 5 segundos 
    const timeoutIdRef = useRef(null);
    const statusPollingIdRef = useRef(null);

    const returnToOriginPage = () => {
        sessionStorage.removeItem("paymentFrom");
        navigate(from || "/", { replace: true });
    };
    const clearPaymentTimeout = () => {
        if (timeoutIdRef.current !== null) {
            window.clearTimeout(timeoutIdRef.current);
            timeoutIdRef.current = null;
        }
    };
    const clearStatusPolling = () => {
        if (statusPollingIdRef.current !== null) {
            window.clearInterval(statusPollingIdRef.current);
            statusPollingIdRef.current = null;
        }
    };
    
    useEffect(()=>{
         // Si faltan datos de pago, volvemos al origen guardado.
        if (!data || data.monto == null || !data.selectedIds || data.operacion == null) {
            clearPaymentTimeout();
            clearStatusPolling();
            void onFail();
            return undefined;
        }
        const CheckForCupones = async () => {
            if (data.operacion == 2 && (await getHasCupon()).data){
                setError("Tienes cupos que gastar");
                setTimeout(() => {
                    clearPaymentTimeout();
                    clearStatusPolling();
                    void onFail();    
                }, 2000)
                return undefined;
            }
        }
        // Reemplazamos el state en el historial para eliminar datos sensibles,
        // pero preservamos la referencia `from` para redirecciones posteriores.
        window.history.replaceState({ from, op, selectedIds }, "", window.location.href);

        // inicio timeout 
        timeoutIdRef.current = window.setTimeout(() => {
            void onTimeout();
        }, timeLimit);

        // el return solo se ejecuta al despontar la pagina o cuando hay un cambio en las dependencias  [data, from, navigate]
        return () => {
            clearPaymentTimeout();
            clearStatusPolling();
        };

    }, [data, from, navigate]);
    useEffect(() => {

        const getPrecioRealAPagar = async () => {
            //const idUsuario = 1 // temporal
            try{
                const url = new URLSearchParams();

                data.selectedIds.forEach(id => url.append("claseRealIds", id));
                //url.append("userId", idUsuario);

                switch (op) {
                    case 1:{
                        const response = await getPrecioAPagarResto(url);
                        return response.data;
                        break;
                    }
                    case 2:{
                        const response = await getPrecioAPagarSenia(url);
                        return response.data;
                        break;
                    }
                    case 3 :
                    case 4 :{
                        let response = await getPrecioAPagarCompleto(data.selectedIds[0]);
                        return response.data;
                        break;
                    }
                    case 5 : {
                        const params = new URLSearchParams();
                        data.selectedIds.forEach(id => params.append("idClasesReales", id));
                        params.append("fechaClaseInicial", data.fechaInicio);
                        const response = await getPrecioMembresia(params);
                    
                        return response.data;
                        break;
                    }
                    case 6: {
                        const params = new URLSearchParams();
                        data.selectedIds.forEach(id => params.append("idClasesReales", id));
                                            
                        const response = await getPrecioMembresiaRenovada(url);
                        return response.data;
                        break;
                    }
                }
                
            }catch(error){
                console.error("Error al obtener el precio a pagar:", error);
                return data.monto;
            }
            //return data.monto;
        };

        const createPreference = async () => {
            try {
                const montoCalculado = await getPrecioRealAPagar();
                setMontoReal(montoCalculado);
                const response = await createMercadoPagoPreference({
                    amount: montoCalculado,
                    claseRealIds: data.selectedIds ?? [],
                    operation: data.operacion,
                    fechaClaseInicial: data.operacion === 5 ? data.fechaInicio : null,
                    title: data.operacion >= 5 ? "Pago de membresia" : (data.operacion === 1 ? "Pago de resto" : "Pago de senia"),
                    description: data.operacion >= 5 ? "Pago total de membresia reservada" : (data.operacion === 1 ? "Pago del resto de clases pendientes" : "Pago de senia de clase reservada"),
                    currencyId: "ARS",
                });

                setPreferenceId(response.data.preferenceId);
            } catch (requestError) {
                console.error("Error al crear la preferencia de Mercado Pago:", requestError);
                setError("No se pudo crear la preferencia de pago.");
            } finally {
                setIsLoadingPreference(false);
            }
        };

        // Si faltan datos de pago, volvemos al origen guardado.
        if (!data || data.monto == null || !data.selectedIds || data.operacion == null || data.pagoTodo == null) {
            //returnToOriginPage();
            return undefined;
        }else createPreference();
    }, [data, navigate]);
    //chequea constantemente (cada 2s) si se completo el pago desde mp, ya sea con fallo o exito
    // en cualquier caso para el timer y para este chequeo 
    useEffect(() => {
        if (!preferenceId) {
            return undefined;
        }

        const stopTimerIfPaymentFinished = async () => {
            try {
                const response = await getRestoPaymentStatus(preferenceId);
                const status = response?.data?.status;

                // dios que triste estos if
                if (status === "approved" || status === "failed" || status === "ignored") {
                    clearPaymentTimeout();
                    clearStatusPolling();
                    
                    if (status === "approved"){
                        // si se pago todo, volves al inicio
                        if(data.pagoTodo == 1){
                            sessionStorage.removeItem("paymentFrom");
                            navigate("/", { replace: true });
                        }else{
                            // vuelvo a la pagina origen 
                            returnToOriginPage();
                        }
                    }
                }
            } catch (requestError) {
                console.error("Error al consultar el estado del pago:", requestError);
            }
        };
        // chequea cada 1 segundos
        statusPollingIdRef.current = window.setInterval(() => {
            void stopTimerIfPaymentFinished();
        }, 1000);

        return () => {
            clearStatusPolling();
        };
    }, [preferenceId]);
    
    useEffect(() => {

        const handleCerrar = (e) => {
            clearPaymentTimeout();
            onFail();
            e.preventDefault();
            e.returnValue = "";
        };

        window.addEventListener("beforeunload", handleCerrar);

        return () => {
            window.removeEventListener("beforeunload", handleCerrar);
        };
    }, [])

    const onFail = async () => {
        try { 
            // esto le indica a mercado pago que no haga caso a ningun pago porque se termino el tiempo
            // esto es igual tanto para pago de resto como pago de senia
            // chequeo la operacion recivida y llamo al endpoint onFail correspondiente
            await onFailResto(preferenceId);
            switch (op) {
                case 1:{
                    await onFailRestoNormal();
                    break;
                }
                case 2:{
                    await onFailSeniaNormal(selectedIds);
                    break;
                }
                case 3:{
                    await onFailCompleto(data.selectedIds[0]);
                    break;
                }
                case 5:{
                    await onFailMembresia(data.selectedIds);
                    break;
                }
            }
            returnToOriginPage();
        } catch (error) {
            console.error("Error al notificar el fallo del pago:", error);
        }
    }

    const onTimeout = async () => {
        clearPaymentTimeout();
        clearStatusPolling();

        // onFail tambien vuelve a la pagina origen 
        onFail();
    };

    const initialization = useMemo(() => ({
        amount: montoReal ?? 0,
        preferenceId,
    }), [montoReal, preferenceId]);

    const customization = {
        paymentMethods: {
        mercadoPago: "all",
        },
    };

    const onSubmit = async () => {
        //clearPaymentTimeout();
        Promise.resolve();
    }
    const onError = async (brickError) => {
        clearPaymentTimeout();
        clearStatusPolling();

        console.log(brickError);

        if (data?.operacion === 1) {
            try {
                await onFailResto(preferenceId);
            } catch (requestError) {
                console.error("Error al notificar el fallo del pago:", requestError);
            }
        }
    };

    const onClickVolver = async () => {
        clearPaymentTimeout();
        clearStatusPolling();
        onFail();
    };

    // evita renderizar contenido si data esta vacia (si se refresco o se entro directo desde la ruta)
    if (!data || data.monto == null || !data.selectedIds || data.operacion == null) {
        return null;
    }

    if (isLoadingPreference) {
        return <p>Cargando preferencia de Mercado Pago...</p>;
    }

    if (error) {
        return <p>{error}</p>;
    }
    
    return (
        <>
            <Payment
                initialization={initialization}
                customization={customization}
                onSubmit={onSubmit}
                onError={onError}
            />
            <button className='boton-secundario' onClick={onClickVolver}>Volver</button>
        </>
    );
} 