import {useState, useEffect, useRef} from "react";
import {getCronograma, getProfesores} from "@/services/apiService.jsx";
import "../assets/styles/CronogramaPage.css"
import ProximasClasesComponent from "@/components/ProximasClasesComponent.jsx";
import calendario_icon from "../assets/img/calendar.svg"

export default function CronogramaPage() {

    // Terminar sistema de proximas clases y separarlo en un componente, agregar errores (try and catch)
    // Hacerlo responsive, verificar si el usuario esta autentificado
    // Agregar fecha de hoy, marcar diferencia entre clases con cupos al maximo y mejroar header del cronograma con opciones
    
    // Si hacemos una tabla de actividades, luego los cambio por llamadas
    const [actividades, setActividades] = useState(["Yoga", "Funcional", "Pilates"]);
    const [actividad, setActividad] = useState("");
    const [semanal, setSemanal] = useState(true);
    const [disponibles, setDisponibles] = useState(false);
    
    const [cronograma, setCronograma] = useState([]);
    
    // Como JS me odia, el domingo es 0, no 6
    const diaActual = useRef(new Date(Date.now()).getDay() === 0 ? 6 : new Date(Date.now()).getDay());
    const [diasSemana, setDiasSemana] = useState(["Lunes ", "Martes ", "Miercoles ", "Jueves ", "Viernes ", "Sabado ", "Domingo "]);
    
    useEffect(() => {
        let dias = []
        let dia = new Date(Date.now()).getDate()
        let i = diaActual.current-1;
        do {
            if (i === 7)
                i = 0
            dias[i] = diasSemana[i] + dia;
            i++;
            dia++;
        }
        while (new Date(Date.now()).getDate()+7 > dia)
        setDiasSemana(dias);
       const  CargarProfes = async () => {
            const data = await getProfesores();
            setProfes(data);
        };
        CargarProfes();
    }, [])
    
    useEffect(() => {
        async function fetchCronograma() {
            try {
                const params = new URLSearchParams();

                if (actividad.length !== 0)
                    params.append('actividad', actividad);                 
                
                params.append('semanal', semanal);
                params.append('disponibles', disponibles);
                
                let cron = await getCronograma(params);
                
                setCronograma(cron.data);
                console.log(cron.data);
            }
            catch (error) {
                // Si el error no fue por el desmontado del componente, notifico segun corresponda
                if (!error.isCancelled) {
                    console.error(error.message);
                }
            }
        }
        
        fetchCronograma();
    }, [actividad, disponibles, semanal]);
    return(
        <div className={"main-cronograma"}>
            <section className={"proximas-container"}>
                <ProximasClasesComponent/>
            </section>
            <section className={"cronograma-container"}>
                <article className="cronograma-header-container">
                    <div>
                        <img className={"calendario-icono"} src={calendario_icon} alt=""/>
                        <h2 className={"cronograma-dia"}>Martes, 19 Mayo</h2>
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
                            <label className={"cronograma-label"} htmlFor="semanal-filtro">Ocultar +7 dias</label>
                            <label htmlFor="semanal-filtro" className={"cronograma-filter-option-label"}>
                                <input defaultChecked={true} onChange={() => setSemanal(!semanal)} id={"semanal-filtro"} type="checkbox" className={"cronograma-filter-option-input"}/>
                                <div className={"cronograma-filter-option-div"}></div>
                            </label>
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
                    {cronograma.map(clase => { 
                         return(
                            <div key={clase.id} className={(clase.today ? "cronograma-clase-today" : clase.full ? "cronograma-clase-full" : undefined) + " cronograma-clase"}>
                                <div className={"cronograma-pin"}></div>
                                <div>
                                    <h3 className={"cronograma-actividad"}>{clase.nombreActividad}</h3>
                                    <div className={"cronograma-fecha-container"}>
                                        <span className={"cronograma-fecha"}>{clase.dia}</span>
                                        <span className={"cronograma-fecha"}>{clase.hora}hs</span>
                                    </div>
                                </div>
                                <div><p className={"cronograma-descripcion"}>{clase.descripcion}</p></div>
                                <div className={"cronograma-boton-container"}><button className={(clase.today ? "cronograma-boton-today" : clase.full ? "cronograma-boton-full" : undefined) + " cronograma-boton" }>VER DETALLES</button></div>
                            </div>)}
                    )
                    }
                    {cronograma.map(clase => {
                         const profe = profes.find( p => p.id === clase.usuarioId);
                     (
                            <div key={clase.id} className={(clase.today ? "cronograma-clase-today" : clase.full ? "cronograma-clase-full" : undefined) + " cronograma-clase"}>
                                <div className={"cronograma-pin"}></div>
                                <div>
                                    <h3 className={"cronograma-actividad"}>{clase.nombreActividad}</h3>
                                    <div className={"cronograma-fecha-container"}>
                                        <span className={"cronograma-fecha"}>{clase.dia}</span>
                                        <span className={"cronograma-fecha"}>{clase.hora}hs</span>
                                    </div>
                                </div>
                                <div><p className={"cronograma-descripcion"}>{clase.descripcion}</p></div>
                                <div className={"cronograma-boton-container"}><button className={(clase.today ? "cronograma-boton-today" : clase.full ? "cronograma-boton-full" : undefined) + " cronograma-boton" }>VER CLASE</button></div>
                            </div>
                        )}
                    )
                    }
                </article>
            </section>
        </div>
    )
    
}