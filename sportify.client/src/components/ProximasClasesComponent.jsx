import {useState, useEffect} from 'react';
import {toast, Zoom} from 'react-toastify';
import "../assets/styles/ProximasClasesComponent.css"
import "../assets/styles/CronogramaPage.css"
import {getProximasClases, salirLista} from "../services/apiService.jsx";
import cancelar from "../assets/img/cancelar.svg";
import confirmar from "../assets/img/confirmar-asistencia.svg";

export default function ProximasClasesComponent(refresh) {


    const [proximas ,setProximas] = useState([]);

    useEffect(() => {
        async function loadProximas(){
            
            // Temporal le paso id usuario
            try {
                let proximas = await getProximasClases();
                setProximas(proximas.data);
                console.log(proximas.data)
            }
            catch (error) {
                if (!error.isCancel) {
                    console.log(error.response.data);
                    toast.error(error.response.data, {
                        position: "top-center",
                        autoClose: 5000,
                        hideProgressBar: false,
                        closeOnClick: true,
                        pauseOnHover: true,
                        draggable: true,
                        progress: undefined,
                        theme: "colored",
                        transition: Zoom,
                    });
                }
            }
        }
        loadProximas();
    }, [refresh]);
    
    async function salirEsperar(idClaseReal){
        try{
            await salirLista(idClaseReal);
            setProximas(proximas.filter(proxima => proxima.idClaseReal !== idClaseReal));
        }
        catch(error){
            if (!error.isCancel) {
                console.log(error.response.data);
                toast.error(error.response.data, {
                    position: "top-center",
                    autoClose: 5000,
                    hideProgressBar: false,
                    closeOnClick: true,
                    pauseOnHover: true,
                    draggable: true,
                    progress: undefined,
                    theme: "colored",
                    transition: Zoom,
                });
            }
        }
    }
    
    return (
        <div className={"proximas-div-container"}>
            <div className={"proximas-header"}>

                <ul className={"proximas-anillos-container"}>
                    <li></li>
                    <li></li>
                    <li></li>
                    <li></li>
                    <li></li>
                    <li></li>
                    <li></li>
                    <li></li>
                    <li></li>
                </ul>
                <ul className={"proximas-anillos-container p2"}>
                    <li></li>
                    <li></li>
                    <li></li>
                    <li></li>
                    <li></li>
                    <li></li>
                    <li></li>
                    <li></li>
                    <li></li>
                </ul>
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
                                <div className={(!clase.seniado && "proximas-item-color-lista") + " proximas-item-color"}></div>
                                <div className={"proximas-item-content"}>
                                    <div className={"proximas-item-info"}>
                                        <h3 className={"cronograma-actividad"}>{clase.nombreActividad}</h3>
                                        <span className={"cronograma-fecha"}>{clase.dia} | {clase.hora}hs</span>
                                    </div>
                                    {
                                        !clase.seniado ? (
                                            <>
                                                <div className={"proximas-posicion-container"}>
                                                    <h3 className={"proximas-posicion-titulo"}>POSICION</h3>
                                                    <span className={"proximas-posicion"}>{clase.posicion}#</span>
                                                </div>
                                                <div className={"proximas-item-boton-container"}>
                                                    {clase.siguiente && <button className={"proximas-boton"}>
                                                        <img className={"proximas-boton-img"} src={confirmar} alt="Boton de ver mas informacion"/>
                                                    </button>}
                                                    <button className={"proximas-boton"} onClick={() => salirEsperar(clase.idClaseReal)}>
                                                        <img className={"proximas-boton-img"} src={cancelar} alt="Boton de ver mas informacion"/>
                                                    </button>
                                                </div>
                                            </>
                                        ): (
                                            <div className={"proximas-item-boton-container"}>
                                                {/*<button className={"proximas-boton"}><img className={"proximas-boton-img"} src={cancelar} alt="Boton de ver mas informacion"/>
                                                </button>*/}
                                            </div>
                                        )
                                    }
                                </div>
                             
                            </li>
                        ))}
                    </ol>
                )}
            </div>
        </div>
            
    )
}