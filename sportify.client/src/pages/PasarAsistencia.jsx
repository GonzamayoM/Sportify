import { useSearchParams } from "react-router-dom";

export default function PasarAsistencia(){
    const [searchParams] = useSearchParams();
    const claseId = searchParams.get("idClase");

    return (
        <>
            <h1>HOLAAAAAAAAAAAAAAAAAAAAAA {claseId}</h1>
        </>
    )
};