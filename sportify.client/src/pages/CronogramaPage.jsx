import {useState, useEffect, useRef} from "react";
import {getCronograma} from "@/services/apiService.jsx";
import "../assets/styles/CronogramaPage.css"
import ProximasClasesComponent from "@/components/ProximasClasesComponent.jsx";
import calendario_icon from "../assets/img/calendar.svg"

export default function CronogramaPage() {

    // Terminar sistema de proximas clases y separarlo en un componente, agregar errores (try and catch)
    // Hacerlo responsive, verificar si el usuario esta autentificado
    // Agregar fecha de hoy, marcar diferencia entre clases con cupos al maximo y mejroar header del cronograma con opciones
    
    // Si hacemos una tabla de actividades, luego los cambio por llamadas
    const [actividades, setActividades] = useState(["Yoga", "Funcional", "Pilates"]);
    const [actividad, setActividad] = useState("Yoga");
    
    
    const [cronograma, setCronograma] = useState();
    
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
            console.log(dias, i, diasSemana[i])
            dias[i] = diasSemana[i] + dia;
            i++;
            dia++;
        }
        while (new Date(Date.now()).getDate()+7 > dia)
        setDiasSemana(dias);
    }, [])
    
    useEffect(() => {
        async function fetchCronograma() {
            try {
                let cron = await getCronograma(actividad);
                setCronograma(cron.data);
                /*console.log(cron.data);*/
            }
            catch (error) {
                // Si el error no fue por el desmontado del componente, notifico segun corresponda
                if (!error.isCancelled) {
                    console.error(error.message);
                }
            }
        }
        
        fetchCronograma();
    }, [actividad])
    
    return(
        <>
            <section className={"proximas-container"}>
                <ProximasClasesComponent/>
            </section>
            <section className={"cronograma-container"}>
                <article className="cronograma-select-container">
                    <div>
                        <img className={"calendario-icono"} src={calendario_icon} alt=""/>
                        <h2 className={"cronograma-dia"}>Martes, 19 Mayo</h2>
                    </div>
                    <div>
                        <select name= "Actividad" className={"cronograma-select"} defaultValue={actividades[0] || ""} onChange={(e) => setActividad(e.target.value)}>
                            {
                                actividades == null ? (
                                        <>
                                            <option value="" disabled hidden> -- Seleccionar Actividad -- </option>
                                            <option value="" disabled className={"cronograma-option"}> No hay actividades por el momento</option>
                                        </>
                                    ) :
                                    actividades.map((a) =>
                                        <option key={a} value={a} className={"cronograma-option"}>{a}</option>
                                    )
                            }
                        </select>
                        {/*<label htmlFor={"lista-espera-filtro"} className={"cronograma-filter-option-label"}>
                            <input id={"lista-espera-filtro"} type="checkbox" className={"cronograma-filter-option-input"}/>
                            <div className={"cronograma-filter-option-div"}></div>
                        </label>       */}                 
                    </div>

                </article>
                <article className={"cronograma-calendario-container"}>
                    <table className={"calendario"}>
                        <thead>
                        <tr>
                            <th className={"calendario-header"}>
                                Hora
                            </th>
                            {diasSemana.map(d =>
                                <th key={d} className={"calendario-header"}>
                                    {d}
                                </th>
                            )}
                            
                        </tr>
                        </thead>
                        <tbody>
                        {
                            cronograma == null || cronograma.filter(d=> Object.keys(d).length !== 0).length === 0 ?
                            (
                                <>
                                    <tr><td></td></tr>
                                    <tr>
                                        <td colSpan={8} className={"td-sin-clase calendario-row-clase"}>No hay ninguna clase programada para esta semana</td>
                                    </tr>
                                    <tr><td></td></tr>
                                </>
                            )
                                :
                            [... new Set(cronograma.flatMap( diaConHoras => Object.keys(diaConHoras || {})))].sort().map((hora,index) => (
                            <tr key={hora} className={ index % 2 === 1 ? "calendario-row-clase" : undefined}>

                                <td className={"calendario-hora"}>{hora}</td>
                                {[1, 2, 3, 4, 5, 6, 0].map( dia => (
                                        <td key={dia + hora} className={diaActual.current === dia ? "calendario-clase-hoy" : undefined}>{
                                            <div className={"calendario-clase"}>
                                                {cronograma[dia][hora] != null && cronograma[dia][hora].map(
                                                    (clase) => (
                                                        <button key={clase.id} className={(clase.today ? "boton-deshabilitado" : clase.full ? "boton-full" : "") + " calendario-clase-boton"}>

                                                        </button>
                                                    )
                                                )}
                                            </div>
                                        }
                                        </td>
                                    )
                                    )
                                }
                            </tr>
                        ))}
                        </tbody>
                    </table>
                </article>
            </section>
        </>
    )
    
}