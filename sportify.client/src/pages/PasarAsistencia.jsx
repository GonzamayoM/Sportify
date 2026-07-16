import { useEffect, useState } from "react";
import { useSearchParams } from "react-router-dom";
import { getHasRecargo, getClaseCronogramaId, validateCompleto, validateReservado, validateSeniado, validateYaAsistio, setAsistencia, getPrecioAPagarResto, getClasesRealesRenovar, getPrecioMembresiaRenovada } from '../services/apiService';
import PopupComponent from "../components/PopupComponent";
import '../assets/styles/PagarConTarjetaPage.css'
import '../assets/styles/PagarRestoPage.css'

export default function PasarAsistencia(){
    const [searchParams] = useSearchParams();
    const claseId = searchParams.get("idClase");
    const [error, setError] = useState("");
    const [isOpen, setIsOpen] = useState(false);
    const [monto, setMonto] = useState(0);
    const [selectedIds, setSelectedIds] = useState([]);
    const [casoRechazo, setCasoRechazo] = useState(0);
    const [recargo, setRecargo] = useState(false);

    useEffect = (()=>{
        // para ver si el user ya esta marcado como asistido
        const chequeoYaAsistio = async () => {
            try{
                const params = new URLSearchParams();
                params.append('idClase',claseId);

                await validateYaAsistio(params);
            }catch(error){
                console.error("Error al validar asistencia:", error.response.data.message);
                setError(error.response.data.message);
                return;
            }
        }
        const marcarAsistencia = async () => {
            try{
                await setAsistencia(claseId);
            }catch(error){
                console.error("Error al marcar la asistencia:", error.response.data.message);
                setError(error.response.data.message);
                return;
            }
        }
        const ejecutar = async () => {
            try{
                await chequeoYaAsistio();

                const params = new URLSearchParams();
                params.append('idClase',claseId);

                if (await validateCompleto(params)){
                    await marcarAsistencia();
                    return;
                }
                else{
                    if(await validateSeniado(params)){
                        // dar posibilidad de pagar resto
                        setCasoRechazo(1);
                        return;
                    }
                    else if(await validateReservado(params)){
                        // dar posibilidad de renovar membresia
                        setCasoRechazo(2);
                        return;
                    }else{
                        setError("El usuario no esta inscripto a la clase");
                        return;
                    }
                }
            }catch{
                console.error("Error al marcar la asistencia:", error.response.data.message);
                setError(error.response.data.message);
                return;
            }
            ejecutar();
        }
        
        noSeQueEsEsto();
    },[])

    const getMontoResto = async () => {
        try {
          const url = new URLSearchParams();
          url.append("claseRealIds", claseId);
    
          const response = await getPrecioAPagarResto(url);
          return response.data;
        }catch (error){
          console.error("Error al obtener el precio a pagar:", error);
          setError(error.response?.data?.message);
          return 0;
        }
      };
    const getRecargo = async () => {
        try {
            const response = await getHasRecargo();
            return response.data;
        }catch (error){
            console.error("Error al obtener el recargo:", error);
            setError(error.response?.data?.message);
            return 0;
        }
    };
    const onClickResto = async () => {
        try{
            const montoCalculado = await getMontoResto();
            if (montoCalculado <= 0) {
                return;
            }

            setMonto(montoCalculado);
            setSelectedIds(claseId);
            setRecargo(await getRecargo());

            setIsOpen(true);
        }catch (error){
            setError(error.response?.data?.message);
        }
    };
    const onClickRenovar = async () => {
        try{
            // obtengo la idCronograma en base a la claseId
            const params = new URLSearchParams();
            params.append('idClaseReal',claseCronogramaId);
            const responseCrono = await getClasesRealesRenovar(params);

            // obtengo las clases a renovar pertenecientes a la id cronograma pasada
            const params2 = new URLSearchParams();
            params.append('idClaseCrono',responseCrono.data);
            const responseClases = await getClasesRealesRenovar(params2);
            setSelectedIds(responseClases.data);

            // obtengo el precio
            const params3 = new URLSearchParams()   
            responseClases.data.forEach(id => params3.append("idClasesReales", id));
            const responsePrecio = await getPrecioMembresiaRenovada(params3);            
            setMonto(responsePrecio.data);
            
            setIsOpen(true);
        }catch (error){
            setError(error.response?.data?.message);
        }
    };

    const onClickVolver = async () => {
        navigate("../", {replace: true});
    };

    if (error) {
        return <p>{error}</p>;
    }

    if (casoRechazo == 1){
        return (
            <>
                <h1>Debes terminar de pagar la clase antes de asistir</h1>
                <button onClick={onClickResto}>Pagar resto</button>
                <button className='boton-secundario' onClick={onClickVolver}>Volver</button>
                <div>
                    <PopupComponent 
                        open={isOpen} 
                        onClose={()=>setIsOpen(false)} 
                        onPay={()=>{}}
                        monto={monto}
                        operacion={1}
                        selectedIds={selectedIds}
                        pagoTodo={1}
                        semanaInicio={0}
                        fechaInicio={null}
                        tieneRecargo={recargo}>
                    </PopupComponent>
                </div>
            </>
        )
    }

    if (casoRechazo == 2){
        return (
            <>
                <h1>Debes renovar la membresia correspondiente a esta clase antes de asistir</h1>
                <button onClick={onClickRenovar}>Renovar membresia</button>
                <button className='boton-secundario' onClick={onClickVolver}>Volver</button>
                <div>
                    <PopupComponent 
                        open={isOpen}
                        onClose={() => setIsOpen(false)}
                        onPay={()=>{}}
                        monto={monto}
                        operacion={6}
                        selectedIds={selectedIds}
                        pagoTodo={1}
                        semanaInicio={0}
                        fechaInicio={null}
                        tieneRecargo={false}>
                    </PopupComponent>
                </div>
            </>
        )
    }

    return (
        <>
            <h1>Has marcado tu asistencia correctamente</h1> 
            <button className='boton-secundario' onClick={onClickVolver}>Volver</button>
        </>
    )
};