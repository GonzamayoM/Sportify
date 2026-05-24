import {useState, useEffect} from 'react';
import "../assets/styles/ProximasClasesComponent.css"
import {getProximasClases} from "@/services/apiService.jsx";

export default function ProximasClasesComponent() {


    const [proximas ,setProximas] = useState([]);

    useEffect(() => {
        async function loadProximas(){
            
            // Temporal le paso id usuario
            try {
                let proximas = await getProximasClases(1);
                setProximas(proximas.data);
                /*console.log(proximas.data)*/
            }
            catch (error) {
                if (!error.isAxiosError) {
                    console.log(error)
                }
            }
        }
        loadProximas();
    }, []);
    
    return (
        <div className={"proximas-div-container"}>
            <div className={"proximas-header box"}>
                <h2 className={"proximas-titulo"}>Proximas Clases</h2>
            </div>
            <div className={"proximas-lista-container"}>
                {proximas.length === 0 ? (
                    <div className={"proximas-vacio"}>
                        <div>
                            <span>No hay clases programadas :(</span>
                        </div>
                    </div>
                ) : (
                    <ol className={"proximas-lista"}>
                        {proximas.map((clase) => (
                            <li key={"proximas"+clase.idAnotado} className={"proximas-item"}>
                                <div className={"proximas-item-color"}></div>
                                <div className={"proximas-item-divider"}>
                                    <span className={"proximas-actividad"}>{clase.nombreActividad}</span>
                                    <span className={"proximas-actividad"}>{clase.dia}</span>
                                    <span className={"proximas-actividad"}>{clase.hora}hs</span>
                                </div>
                             
                            </li>
                        ))}
                    </ol>
                )}
            </div>
        </div>
            
    )
}