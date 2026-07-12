import {useState, useEffect, useRef} from "react";
import {getProximasClases, getCronograma, salirLista} from "@/services/apiService.jsx";
import "../assets/styles/CronogramaPage.css"
import ProximasClasesComponent from "@/components/ProximasClasesComponent.jsx";
import DetalleComponent from "@/components/DetalleComponent.jsx";
import calendario_icon from "../assets/img/calendar.svg"
import {toast, Zoom} from 'react-toastify';

export default function CronogramaPage() {

    // Terminar sistema de proximas clases y separarlo en un componente, agregar errores (try and catch)
    // Hacerlo responsive, verificar si el usuario esta autentificado
    // Agregar fecha de hoy, marcar diferencia entre clases con cupos al maximo y mejroar header del cronograma con opciones
    
    // Si hacemos una tabla de actividades, luego los cambio por llamadas
    const [actividades, setActividades] = useState(["Yoga", "Funcional", "Pilates"]);
    const [actividad, setActividad] = useState("");
    const [disponibles, setDisponibles] = useState(false);
    const [idInfo, setIdInfo] = useState(null);
    const [anotados, setAnotados] = useState([]);

    const [proximas ,setProximas] = useState([]);
    const [refresh, setRefresh] = useState(false);
    
    
    const [cronograma, setCronograma] = useState([]);


    useEffect(() => {
        async function loadProximas(){

            try {
                let p = await getProximasClases();
                setProximas(p.data);
                setAnotados(p.data.flatMap(c=> c.idClaseReal))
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
    
    useEffect(() => {
        async function fetchCronograma() {
            try {
                const params = new URLSearchParams();

                if (actividad.length !== 0)
                    params.append('actividad', actividad);                 
                
                params.append('disponibles', disponibles);
                
                let cron = await getCronograma(params);
                console.log(cron.data);
                setCronograma(cron.data);
            }
            catch (error) {
                // Si el error no fue por el desmontado del componente, notifico segun corresponda
                if (!error.isCancelled) {
                    console.error(error.message);
                }
            }
        }
        
        fetchCronograma();
    }, [actividad, disponibles]);
    
    
    function claseCard(clase){
        return <div className={(
            anotados.includes(clase.id) ? "cronograma-clase-anotado" :
                clase.full ? "cronograma-clase-full" :
                    clase.today ? "cronograma-clase-today" :
                        undefined) + " cronograma-clase"}>
            <div className={"cronograma-pin"}></div>
            <div>
                <h3 className={"cronograma-actividad"}>{clase.nombreActividad}</h3>
                <div className={"cronograma-fecha-container"}>
                    <span className={"cronograma-fecha"}>{clase.dia}</span>
                    <span className={"cronograma-fecha"}>{clase.hora}hs</span>
                </div>
            </div>
            <div><p className={"cronograma-descripcion"}>{clase.descripcion}</p></div>
            <div className={"cronograma-boton-container"}>
                <button
                    onClick={() => {
                        console.log(clase.id);
                        setIdInfo(clase.id)
                    }}
                    className={(
                        anotados.includes(clase.id) ? "cronograma-boton-anotado" :
                            clase.full ? "cronograma-boton-full" :
                                clase.today ? "cronograma-boton-today" :
                                    undefined) + " cronograma-boton"}>
                    VER DETALLES
                </button>
            </div>
            <div className={"cronograma-etiqueta-container"}>
                {anotados.includes(clase.id) ? 
                    <p className={"cronograma-etiqueta-anotado cronograma-etiqueta"}>
                        ANOTADO
                    </p> :
                        clase.full ? 
                            <p className={"cronograma-etiqueta-full cronograma-etiqueta"}>
                                LLENA
                            </p> :
                            clase.today ? 
                                <p className={"cronograma-etiqueta-today cronograma-etiqueta"}>
                                    HOY
                                </p> :
                                <p className={"cronograma-etiqueta"}>
                                    DISPONIBLE
                                </p>
                }
            </div>
        </div>
    }
    
    return(
        <div className={"main-cronograma"}>
            {idInfo != null && <DetalleComponent claseId={idInfo} onClose={() => setIdInfo(null)} onRefresh={() => setRefresh(!refresh)} isAnotado={anotados.includes(idInfo)}/>}
            <section className={"proximas-container"}>
                <ProximasClasesComponent proximas={proximas} setProximas={(nueva) => setProximas(nueva)} anotados={anotados} setAnotados={(nueva) => setAnotados(nueva)} />
            </section>
            <section className={"cronograma-container"}>
                <article className="cronograma-header-container">
                    <div>
                        <img className={"calendario-icono"} src={calendario_icon} alt=""/>
                        <h2 className={"cronograma-dia"}>{new Date().toLocaleDateString('es-ES', { month: 'long', day: 'numeric' })}</h2>
                    </div>
                    <div className={"cronograma-filtros-container"}>
                        <div className={"cronograma-label-container"}>
                            <label className={"cronograma-label"} htmlFor="Actividad">Actividad</label>
                            <select name= "Actividad" className={"cronograma-select"} defaultValue={""} onChange={(e) => setActividad(e.target.value)}>
                                {
                                    actividades == null ? (
                                            <>
                                                <option value="" disabled hidden> -- Seleccionar Actividad -- </option>
                                                <option value="" disabled className={"cronograma-option"}> No hay actividades por el momento</option>
                                            </>
                                        ) :
                                        <>
                                            <option value={""} className={"cronograma-option"}>
                                                Todas
                                            </option>
                                            {actividades.map((a) => (
                                                    <option key={a} value={a} className={"cronograma-option"}>{a}</option>
                                                )
                                            )}
                                        </>

                                }
                            </select>
                        </div>
                        <div className={"cronograma-label-container"}>
                            <label className={"cronograma-label"} htmlFor="disponible-filtro">Ocultar llenas</label>
                            <label htmlFor="disponible-filtro" className={"cronograma-filter-option-label"}>
                                <input onChange={() => setDisponibles(!disponibles)} id={"disponible-filtro"} type="checkbox" className={"cronograma-filter-option-input"}/>
                                <div className={"cronograma-filter-option-div"}></div>
                            </label>
                        </div>
                    </div>
                </article>
                <article className={"cronograma-calendario-container"}>
                    {cronograma.filter((dia)=> dia?.length > 0).length === 0 ?
                        <div className={"cronograma-sin-clases"}>
                            <p>¡No se han encontrado clases programadas!</p>
                        </div>
                        :
                        <>
                            <ol className={"cronograma-lista-dia"}>
                                <p className={"calendario-dia"} >Lunes</p>
                                {
                                    cronograma[1].map(clase => <li key={clase.id} className={"cronograma-item-clase"}>{claseCard(clase)}</li>)
                                }
                            </ol>
                            <ol className={"cronograma-lista-dia"}>
                                <p className={"calendario-dia"} >Martes</p>
                                {
                                    cronograma[2].map(clase => <li key={clase.id} className={"cronograma-item-clase"}>{claseCard(clase)}</li>)
                                }
                            </ol>
                            <ol className={"cronograma-lista-dia"}>
                                <p className={"calendario-dia"} >Miercoles</p>
                                {
                                    cronograma[3].map(clase => <li key={clase.id} className={"cronograma-item-clase"}>{claseCard(clase)}</li>)
                                }
                            </ol>
                            <ol className={"cronograma-lista-dia"}>
                                <p className={"calendario-dia"} >Jueves</p>
                                {
                                    cronograma[4].map(clase => <li key={clase.id} className={"cronograma-item-clase"}>{claseCard(clase)}</li>)
                                }
                            </ol>
                            <ol className={"cronograma-lista-dia"}>
                                <p className={"calendario-dia"} >Viernes</p>
                                {
                                    cronograma[5].map(clase => <li key={clase.id} className={"cronograma-item-clase"}>{claseCard(clase)}</li>)
                                }
                            </ol>
                            <ol className={"cronograma-lista-dia"}>
                                <p className={"calendario-dia"} >Sabado</p>
                                {
                                    cronograma[6].map(clase => <li key={clase.id} className={"cronograma-item-clase"}>{claseCard(clase)}</li>)
                                } 
                            </ol>
                        </>
                    }
                </article>
            </section>
        </div>
    )
    
}