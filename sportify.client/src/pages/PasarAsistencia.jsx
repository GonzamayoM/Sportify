import { useEffect, useState } from "react";
import { useSearchParams } from "react-router-dom";
import { validateCompleto, validateReservado, validateSeniado, validateYaAsistio, setAsistencia, getPrecioAPagarResto } from '../services/apiService';
import PopupComponent from "../components/PopupComponent";

export default function PasarAsistencia(){
    const [searchParams] = useSearchParams();
    const claseId = searchParams.get("idClase");
    const [error, setError] = useState("");
    const [isOpen, setIsOpen] = useState(false);
    const [monto, setMonto] = useState(0);
    const [casoRechazo, setCasoRechazo] = useState(0);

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
                    setError("El usuario no esta inscriptio a la clase");
                    return;
                }
            }
        }catch{
            console.error("Error al marcar la asistencia:", error.response.data.message);
            setError(error.response.data.message);
            return;
        }
    },[])

    const getMontoAPagar = async () => {
        try {
          const url = new URLSearchParams();
          url.append("claseRealIds", claseId);
    
          const response = await getPrecioAPagarResto(url);
          return response.data;
        }catch (error){
          console.error("Error al obtener el precio a pagar:", error);
          return 0;
        }
      };
    const onClickPagar = async () => {

        const montoCalculado = await getMontoAPagar();

        if (montoCalculado <= 0) {
            return;
        }

        setMonto(montoCalculado);
        setIsOpen(true);
    };

    if (error) {
        return <p>{error}</p>;
    }

    if (casoRechazo == 1){
        return (
            <>
                <h1>Debes terminar de pagar la clase antes de asistir</h1>
                <button onClick={onClickPagar}>Pagar resto</button>
                <div>
                    <PopupComponent 
                        open={isOpen} 
                        onClose={()=>setIsOpen(false)} 
                        onPay={()=>{}}
                        monto={monto}
                        operacion={1}
                        selectedIds={selectedIds}
                        pagoTodo={getIfPagoTodo()}>
                    </PopupComponent>
                </div>
            </>
        )
    }

    if (casoRechazo == 2){

    }

    return (
        <>
            <h1>Has marcado asistencia correctamente</h1> 
        </>
    )
};