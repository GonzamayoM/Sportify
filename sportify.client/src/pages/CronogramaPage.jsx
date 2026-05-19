import {useState, useEffect, useRef} from "react";
import {getCronograma} from "@/services/apiService.jsx";
import "../assets/styles/CronogramaPage.css"
import ClaseSiguienteComponent from "@/components/ClaseSiguienteComponent.jsx";

export default function CronogramaPage() {

    // Terminar sistema de proximas clases y separarlo en un componente, agregar errores (try and catch)
    // Hacerlo responsive, verificar si el usuario esta autentificado
    // Agregar fecha de hoy, marcar diferencia entre clases con cupos al maximo y mejroar header del cronograma con opciones
    
    const [actividad, setActividad] = useState({});
    const [cronograma, setCronograma] = useState({});
    const [calendario, setCalendario] = useState();
    const [proximas ,setProximas] = useState([]);
    const diaActual = useRef(0);
    
    useEffect(() => {
        async function fetchCronograma() {
            try {
                let cron = await getCronograma();

                setCronograma(cron.data);
                setActividad(Object.keys(cron.data)[0]);
            }
            catch (error) {
                // Si el error no fue por el desmontado del componente, notifico segun corresponda
                if (!error.isCancelled) {
                    console.error(error);
                }
            }
        }
        
        fetchCronograma();

        // Como JS me odia, el domingo es 0, no 6
        let aux = new Date(Date.now()).getDay() - 1
        diaActual.current = aux === -1 ? 6 : aux;
    }, [])
    
    // Mejorable
    useEffect(() => {
        setCalendario(cronograma[actividad])
    }, [actividad]);
    
    return(
        <>
            <section className={"proximas-container"}>
                <article className={"proximas-header"}>
                    <h2 className={"proximas-titulo"}>Proximas Clases</h2>
                </article>
                <article className={"proximas-lista"}>
                    {proximas.length === 0 ? (
                        <div className={"proximas-vacio"}>
                            <div>
                                <span>No hay clases programadas :(</span>
                            </div>
                        </div>
                    ) : (
                        <ol>
                            {proximas.map((clase) => (
                                <li key={"proximas"+clase.id} className={"proximas-item"}><ClaseSiguienteComponent {...clase}/></li>
                            ))}
                        </ol>
                    )}
                </article>
            </section>
            <section className={"cronograma-container"}>
                <article className="cronograma-select-container">
                    <select name= "Actividad" className={"cronograma-select"} value={actividad} onChange={(e) => setActividad(e.target.value)}>
                        {Object.keys(cronograma).map((a) =>
                            <option key={a} value={a} className={"cronograma-option"}>{a}</option>
                        )}
                    </select>
                </article>
                <article className={"cronograma-calendario-container"}>
                    <table className={"calendario"}>
                        <thead>
                        <tr>
                            <th className={"calendario-header"}>
                                Hora
                            </th>
                            <th className={"calendario-header"}>
                                Lunes
                            </th>
                            <th className={"calendario-header"}>
                                Martes
                            </th>
                            <th className={"calendario-header"}>
                                Miercoles
                            </th>
                            <th className={"calendario-header"}>
                                Jueves
                            </th>
                            <th className={"calendario-header"}>
                                Viernes
                            </th>
                            <th className={"calendario-header"}>
                                Sabado
                            </th>
                            <th className={diaActual.current === 6 ? "calendario-header calendario-header-hoy" : "calendario-header"}>
                                Domingo
                            </th>
                        </tr>
                        </thead>
                        <tbody>
                        {[... new Set(calendario?.flatMap( dia => Object.keys(dia || {})))].sort().map((hora,index) => (
                            <tr key={hora}
                                className={ index % 2 === 1 ? "calendario-row-clase" : undefined}
                            >

                                <td className={"calendario-hora"}>{hora}</td>
                                {calendario
                                    .map((claseDia, dia) => (
                                        <td key={dia + hora} className={diaActual.current === dia ? "calendario-clase-hoy" : undefined}>{
                                            <div className={"calendario-clase"}>
                                                {claseDia[hora] != null && claseDia[hora].map(
                                                    (clase) => (
                                                        <button key={clase.id} className={"calendario-clase-boton"}>

                                                        </button>
                                                    )
                                                )}
                                            </div>
                                        }
                                        </td>
                                    ))}
                            </tr>
                        ))}
                        </tbody>
                    </table>
                </article>
            </section>
        </>
    )
    
}