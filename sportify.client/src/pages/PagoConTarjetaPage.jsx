import { useState, useEffect, useRef } from "react";
import { useLocation, useNavigate } from "react-router-dom";
import { getPrecioAPagarResto, getPrecioAPagarSenia, onFailSeniaNormal, getPrecioAPagarCompleto } from "../services/apiService";
import { onFailRestoNormal, onFailResto } from "../services/apiService";
import { onSuccessResto, onSuccessSenia, getHasCupon, onSuccessCompleto, onSuccessLista, onFailCompleto } from "../services/apiService";
import { onFailMembresia, onSuccessMembresia, getPrecioMembresia, getPrecioMembresiaRenovada, onSuccessMembresiaRenovada } from "../services/apiService";
import { realizarPago } from "../services/apiService";
import { descontarMonto } from "../services/apiService";
import '../assets/styles/PagarConTarjetaPage.css'
import '../assets/styles/PagarRestoPage.css'



export default function PagoConTarjetaPage() {
    
    const [tarjeta, setTarjeta] = useState({
        nroTarjeta: "",
        cvv: "",
        expMonth: "",
        expYear: ""
    });
    const [precioPagar, setPrecioPagar] = useState(0);
    const [mensaje, setMensaje] = useState("");
    const [error, setError] = useState("");
    const timeoutIdRef = useRef(null);

    const location = useLocation();
    const navigate = useNavigate();
    const data = location.state;
    const from = data?.from ?? sessionStorage.getItem("paymentFrom");
    const op = data?.operacion ?? sessionStorage.getItem("paymentOp");
    const selectedIds = data?.selectedIds ?? sessionStorage.getItem("paymentSelectedIds");
    const timeLimit = 300000; // 5 segundos 
    // IMPORTANTE: tienen que guardar en session storage "paymentFrom" con la direccion de donde viene el pago
    
    const currentYear = new Date().getFullYear();
    // los anios validos seran desde el actual hasta 20 en el futuro
    const validYears = Array.from({ length: 21 }, (_, index) => currentYear + index);
    // los meses validos son desde el 1 al 12
    const validMonths = Array.from({ length: 12 }, (_, index) => index + 1);

    const returnToOriginPage = () => {
        sessionStorage.removeItem("paymentFrom");
        console.log("ultimo from "+from);
        navigate(from || "/", { replace: true });
    };
    const clearPaymentTimeout = () => {
        if (timeoutIdRef.current !== null) {
            window.clearTimeout(timeoutIdRef.current);
            timeoutIdRef.current = null;
        }
        
    };

    // se recive data por state y se cheque si no esta vacia, en caso de que lo este, devuelve a la pagina de donde vino el user
    // si no esta vacia, osea fue pasado correctamente, replaceState lo borra del historial, asi al refrescar no se reemplazara automaticamente 
    useEffect(() => {
        
        async function fail(){
            // Si faltan datos de pago, volvemos al origen guardado.
            if (!data || data.monto == null || !data.selectedIds || data.operacion == null) {
                clearPaymentTimeout();
                await onFail();
                return undefined;
            }
        }
        
        fail();
        
        const CheckForCupones = async () => {
            if (data?.operacion === 2 && (await getHasCupon()).data){
                setError("Tienes cupones que gastar");
                setTimeout(async () => {
                    clearPaymentTimeout();
                    await onFail();    
                }, 2000)
                return undefined;
            }
        }

        CheckForCupones();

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
        };
        
    }, [data, from]);

    useEffect(() => {
        const getPrecioRealAPagar = async () => {
            //const userId = 1 // temporal
            try{
                const url = new URLSearchParams();

                data.selectedIds.forEach(id => url.append("claseRealIds", id));
                //url.append("userId", userId);

                switch (op) {
                    case 1:{
                        const response = await getPrecioAPagarResto(url);
                        setPrecioPagar(response.data);
                        break;
                    }
                    case 2:{
                        const response = await getPrecioAPagarSenia(url);
                        setPrecioPagar(response.data);
                        break;
                    }
                    case 3 :
                    case 4 :{
                        console.log(data.selectedIds[0])
                        let response = await getPrecioAPagarCompleto(data.selectedIds[0]);
                        setPrecioPagar(response.data);
                        break;
                    }
                    case 5 : {
                        const params = new URLSearchParams();
                        data.selectedIds.forEach(id => params.append("idClasesReales", id));
                        params.append("fechaClaseInicial", data.fechaInicio);
                        
                        const response = await getPrecioMembresia(params);
                        setPrecioPagar(response.data);
                        break;
                    }
                    case 6: {
                        const params = new URLSearchParams();
                        data.selectedIds.forEach(id => params.append("idClasesReales", id));
                        
                        const response = await getPrecioMembresiaRenovada(url);
                        setPrecioPagar(response.data);
                        break;
                    }
                }
                
            }catch(error){
                console.error("Error al obtener el precio a pagar:", error);
                setPrecioPagar(data.monto)
            }
            //setPrecioPagar(data.monto); POR QUE ESTA ESTO ACAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA
        };
        // Si faltan datos de pago, volvemos al origen guardado.
        if (!data || data.monto == null || !data.selectedIds || data.operacion == null || data.pagoTodo == null) {
           // returnToOriginPage();
            return undefined;
        }else {
            getPrecioRealAPagar();
        }
        
        async function addEvento(){
            window.addEventListener("beforeunload", await handleCerrar);
            window.addEventListener("popstate", await handleCerrar);
        }
        
        addEvento();

        async function removeEvento(){
            window.removeEventListener("beforeunload", await handleCerrar);
            window.removeEventListener("popstate", await handleCerrar);
        }
        
        return () => {
            removeEvento();
        };
        
    }, []);

    const handleCerrar = async (e) => {
        clearPaymentTimeout();
        await onFail();
        e.preventDefault();
        e.returnValue = "";
    };
    
    // el unico momento en que se puede "fallar" es cuando hay timeout o el usuario presiona "volver"
    const onFail = async () => {
        try{
            // chequeo la operacion recivida y llamo al endpoint onFail correspondiente 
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
                    console.log(data.selectedIds[0])
                    await onFailCompleto(data.selectedIds[0]);
                    break;
                }
                case 5:{
                    await onFailMembresia(data.selectedIds);
                    break;
                }
            }

        }catch(error){
            console.error("Error al notificar el fallo del pago:", error);
        }finally {
            // vuelvo a la pagina origen 
            returnToOriginPage();
        }
    } ;

    const onTimeout = async () => {
        clearPaymentTimeout();
        // TODO: mostrar un mensaje y dejar un delay antes de sacarte
        await onFail();
    };
    const onClickVolver = async () => {
        clearPaymentTimeout();
        await onFail();
    };

    const onSuccess = async () => {
        try{
            clearPaymentTimeout();
            console.log(data);
            
            // chequeo la operacion recivida y llamo al endpoint onSuccess correspondiente 
            switch (op) {
                case 1:{
                    await onSuccessResto(data.selectedIds); // clasese reales
                    break;
                }
                case 2:{
                    await onSuccessSenia(data.selectedIds);
                    break;
                }
                case 3:{
                    await onSuccessCompleto(data.selectedIds[0]);
                    break;
                }
                case 4:{
                    await onSuccessLista(data.selectedIds[0]);
                    break;
                }
                case 5:{

                    await onSuccessMembresia({idClasesReales: data.selectedIds, 
                                              fechaClaseInicial: data.fechaInicio});
                    break;
                }
                case 6:{
                    await onSuccessMembresiaRenovada(data.selectedIds);
                    break;
                }
            }

            // reducir de la tarjeta el monto pagado
            await descontarMonto({
                    monto: precioPagar,
                    cardNumber: tarjeta.nroTarjeta,
                    expMonth: tarjeta.expMonth,
                    expYear: tarjeta.expYear,
                    cvv: tarjeta.cvv,
            });

            setMensaje('pago realizado exitosamente');
            window.removeEventListener("beforeunload", await handleCerrar);
            window.removeEventListener("popstate", await handleCerrar);

            sessionStorage.removeItem("paymentFrom");

            // si se pago todo, volves al inicio
            setTimeout(() => {
                    if(data.pagoTodo === 1) {
                        if (data.operacion == 1 || data.operacion == 6) {
                            navigate("../", { replace: true });
                        }
                        else{
                            navigate("../cronograma", {replace: true});
                        }
                    }
                    else
                        // vuelvo a la pagina origen 
                        returnToOriginPage();
                    
                }, 2000)
            
        }catch (error) {
                console.error("Error al modificar la base de datos del pago:", error);
            }
    };
    

    // actualizacion de "tarjeta" tras un cambio en el formulario
    const handleinsercion = async (e) => {
        const { name, value } = e.target; 
        
        // convierte a número solo mes y anio; CVV se mantiene como string
        const parsedValue = (name === "expMonth" || name === "expYear") && value !== "" 
            ? Number(value) 
            : value;

        setTarjeta(prev => ({ ...prev, [name]: parsedValue }));  // Actualiza el estado de tarjeta con el nuevo valor
    }

    // chequea los dato de la tarjeta y realiza el pago si son correctos
    const handleTarjeta = async (e) => {
        e.preventDefault();

        if (!tarjeta.cvv || !tarjeta.expMonth || !tarjeta.expYear || !tarjeta.nroTarjeta){
            setMensaje("Por favor, complete todos los campos");
            return;
        }

        try {
            await realizarPago({
                monto: precioPagar,
                cardNumber: tarjeta.nroTarjeta,
                expMonth: tarjeta.expMonth,
                expYear: tarjeta.expYear,
                cvv: tarjeta.cvv,
            }); 

            onSuccess(); 
        }catch (error){
            const backendMessage = error?.response?.data?.message;
            const genericMessage = error?.message;
            setMensaje(backendMessage || genericMessage || "No se pudo procesar el pago.");
            return;
        }
    }

    // evita renderizar contenido si data esta vacia (si se refresco o se entro directo desde la ruta)
    if (!data || data.monto == null || !data.selectedIds || data.operacion == null) {
        return null;
    }
    if (error) {
        return <p>{error}</p>;
    }
    return (
        <section className="pagar-tarjeta-page"> 
            {/*<div>{JSON.stringify(data)}</div>*/}
            {/*<div>{precioPagar}</div>*/}
            <section className="titulo-pagina">
                <strong>Pago con tarjeta</strong>
            </section>
            <div className='mensaje'>
                    <strong>{mensaje}</strong>
            </div>
            <section>
                {(data.tieneRecargo && data.operacion < 5) && <h2>Tienes un recargo del 25%</h2>}
                {(data.tieneRecargo && data.operacion >= 5) && <h2>Se van a tomar en cuenta las clases perdidas</h2>}
                {(data.tieneRecargo && data.operacion < 5) && <h1 className="subtitle">Vas a pagar: {data.monto * 1.25}</h1>}
                {((data.tieneRecargo && data.operacion >= 5)|| data.tieneRecargo == false) && <h1 className="subtitle">Vas a pagar: {data.monto}</h1>}
                <h1 className="subtitle">Ingresa los datos de la tarjeta</h1>
                <form onSubmit={handleTarjeta} className="obtener-tarjeta">
                    <article className='numeroTarjeta'>   
                        <input type="text" placeholder="Numero de tarjeta" value={tarjeta.nroTarjeta} onChange={handleinsercion} name="nroTarjeta" />
                    </article>
                    <article className='cvv'>   
                        <input type="text" inputMode="numeric" pattern="[0-9]*" maxLength={3} placeholder="CVV" value={tarjeta.cvv} onChange={handleinsercion} name="cvv" />
                    </article>
                    <article className='expYear'>   
                        <select name="expYear" value={tarjeta.expYear} onChange={handleinsercion}>
                            <option value="">Anio</option>
                                {validYears.map((year) => (
                                <option key={year} value={year}>
                                    {year}
                                </option>
                            ))}
                        </select>
                    </article>
                    <article className='expMonth'>   
                        <select name="expMonth" value={tarjeta.expMonth} onChange={handleinsercion}>
                            <option value="">Mes</option>
                                {validMonths.map((month) => (
                                <option key={month} value={month}>
                                    {String(month).padStart(2, "0")}
                                </option>
                            ))}
                        </select>
                    </article>
                    <button className='boton-principal' type='submit'>Confirmar Tarjeta</button>
                </form>
            </section>
            <button className='boton-secundario' onClick={onClickVolver}>Cancelar Pago</button>
        </section>
    );
}