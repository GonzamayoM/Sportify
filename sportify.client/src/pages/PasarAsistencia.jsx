import { useEffect } from "react";
import { useSearchParams } from "react-router-dom";

export default function PasarAsistencia(){
    const [searchParams] = useSearchParams();
    const claseId = searchParams.get("idClase");

    useEffect = (()=>{
        
    },[])

    return (
        <>
            <h1>Has marcado asistencia correctamente {claseId}</h1>
        </>
    )
};