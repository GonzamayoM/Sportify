import { useEffect } from "react";
import { useSearchParams } from "react-router-dom";

export default function PasarAsistencia(){
    const [searchParams] = useSearchParams();
    const claseId = searchParams.get("idClase");

    useEffect = (()=>{
        // para ver si el usuario esta anotado a la clase 
        const chequeoUsuarioAnotado = async () => {
            try{
                        
            }catch(error){
                console.error("Error al validar usuario:", error.response.data.message);
                setError(error.response.data.message);
                return;
            }
        }
        // para ver si el usuario termino de pagar la clase 
        const chequeoUsuarioAbonado = async () => {
            try{
                        
            }catch(error){
                console.error("Error al validar usuario:", error.response.data.message);
                setError(error.response.data.message);
                return;
            }
        }
        // para ver si el user ya esta marcado como asistido
        const chequeoExtra = async () => {
            try{
                        
            }catch(error){
                console.error("Error al validar usuario:", error.response.data.message);
                setError(error.response.data.message);
                return;
            }
        }
        try{
            chequeoUsuarioAnotado();
            chequeoUsuarioAbonado();
            chequeoExtra();
        }catch{
            return;
        }
    },[])

    return (
        <>
            <h1>Has marcado asistencia correctamente {claseId}</h1>
        </>
    )
};