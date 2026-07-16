import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import {getRealesProfesor, cancelarClase , getClasesPasadasprof} from '../services/apiService';
import '../assets/styles/ListarClasesReales.css';
import EstasSeguroComponent from "@/components/EstasSeguroComponent.jsx";
import PopupComponent from "../components/PopUpGenerarQrComponent.jsx";

export default function ClasesProfesor() {
    const [clasesReales, setClasesReales] = useState([]);
    const [mensaje, setMensaje] = useState('');
    const navigate = useNavigate();
    const [clasesRealesPasadas, setClasesRealesPasadas] = useState([]);
    const [Profesores, setProfesores] = useState([]);
    const [mostrarCartel, setMostrarCartel] = useState(false);
    const [claseABorrar, setClaseABorrar] = useState(null);
    const [isOpen, setIsOpen] = useState(false);
    const [claseIdSeleccionada, setClaseIdSeleccionada] = useState(0);
    const [diaFiltro, setDiaFiltro] = useState('Lunes'); 
    const [pasadasFiltro, setPasadasFiltro] = useState(false);
    const [horaActual, setHoraActual] = useState(new Date()); 

   /* useEffect(() => {
        const intervalo = setInterval(() => {
            setHoraActual(new Date());
        }, 60000); 
        return () => clearInterval(intervalo);
    }, []);*/

   /* const MostrarGenerarQR = (fechaClaseString) => {
        const fechaClase = new Date(fechaClaseString);
        
        const tiempoClaseMs = fechaClase.getTime();
        const tiempoActualMs = horaActual.getTime();
        const unaHoraMs = 60 * 60 * 1000; 
        const inicioVentana = tiempoClaseMs - unaHoraMs;
        const finVentana = tiempoClaseMs + unaHoraMs;
        return tiempoActualMs >= inicioVentana && tiempoActualMs <= finVentana;
    };*/


    const CargarClases = async () => {
        try {
            const data = await getRealesProfesor();
            setClasesReales(data);
            const pasadas = await getClasesPasadasprof();
            setClasesRealesPasadas(pasadas);
        } catch (error) {
            setMensaje("No se pudieron cargar las clases");
            return;
        }
    }

    useEffect(() => {
        CargarClases();
    }, []);
 

    const diasSemana = ['Lunes', 'Martes', 'Miércoles', 'Jueves', 'Viernes', 'Sábado'];
    const ordenDias = ['Lunes', 'Martes', 'Miércoles', 'Jueves', 'Viernes', 'Sábado'];
    const listaActiva = pasadasFiltro ? clasesRealesPasadas : clasesReales;
    const clasesAgrupadas = listaActiva.reduce((acc, clase) => {
        const numeros = clase.fecha.match(/\d+/g); 
        let year, month, day;
        
        if (numeros[0].length === 4) {
            year = numeros[0]; month = numeros[1]; day = numeros[2];
        } else {
            day = numeros[0]; month = numeros[1]; year = numeros[2];
        }

        const fechaLocal = new Date(year, month - 1, day -1);
        const nombreDia = diasSemana[fechaLocal.getDay()];

        if (!acc[nombreDia]) {
            acc[nombreDia] = [];
        }
        acc[nombreDia].push(clase);
        return acc;
    }, {});

const diasAMostrar = [diaFiltro];

    return (
        <div className='main2'>
            
            <div className="filtros-container">
                <label htmlFor="filtro-estado">Mostrar: </label>
                 <select 
                    id="filtro-estado" 
                    value={pasadasFiltro ? "pasadas" : "futuras"} 
                    onChange={(e) => setPasadasFiltro(e.target.value === "pasadas")}
                >
                    <option value="futuras">Clases Próximas</option>
                    <option value="pasadas">Clases Pasadas</option>
                </select>
                <label htmlFor="filtro-dia">Filtrar por día: </label>
                <select 
                    id="filtro-dia" 
                    value={diaFiltro} 
                    onChange={(e) => setDiaFiltro(e.target.value)}
                >
                    {ordenDias.map(dia => (
                        <option key={dia} value={dia}>{dia}</option>
                    ))}
                </select>
            </div>

            <section className='contenedor'>
                {mostrarCartel && (
                    <EstasSeguroComponent
                        advertencia={"¿Estás seguro de que deseas eliminar esta clase?"}
                        confirmar={"Sí, eliminar"}
                        onCancelar={() => {
                            setMostrarCartel(false);
                            setClaseABorrar(null);
                        }}
                        onConfirmar={() => { handleEliminar() }}
                    />
                )}

                {clasesReales.length === 0 ? (
                    <div className="mensaje-vacio">
                        <h1>No tienes clases cargadas este dia </h1>
                    </div>
                ) : (
                    diasAMostrar.map((dia) => {
                        const clasesDelDia = clasesAgrupadas[dia];

                        if (!clasesDelDia || clasesDelDia.length === 0) return(
                             <div key={dia} className="mensaje-vacio">
                        <h1>No tienes clases cargadas este dia</h1>
                    </div>
                        );

                        return (
                            <div key={dia} className="contenedor-dia">
                                <h2 className="titulo-dia">{dia}</h2>
                                <hr />
                                
                                {clasesDelDia.map((clases) => {
                                    const profe = Profesores.find(p => p.id === clases.usuarioId);
                                    const fechaLimpia = clases.fecha.replace('T', ' ').slice(0, 16);
                                    
                                    return (
                                        <article key={clases.id} className='contendor-clase'>
                                           <div className='claseinfo'>
                                              <span className="actividad">Actividad: {clases.nombreActividad} </span>
                                             <span className="fecha">Fecha: {fechaLimpia}</span>
                                              <span className="cupo">Cupos: {clases.cupo}</span>
                                             <span className="precio">Precio: {clases.precio}</span>
                                              <span className="inscriptos">Inscriptos: {clases.inscriptos}</span>
                                            {!pasadasFiltro &&(/*MostrarGenerarQR(clases.fecha) && (*/
                                                 <button 
                                                  className='boton-editar' 
                                                 onClick={() => {setIsOpen(true); setClaseIdSeleccionada(clases.id) }}>
                                                 GENERAR QR 
                                             </button>/*)*/)}
                                             {pasadasFiltro && (
                                                    <button className= 'boton-listar-usuarios' onClick={() => navigate(`/listar-datos-usuarios-x-clase/${clases.id}`)}>ASISTENCIAS</button>
                                                )}
                                            </div>
                                        </article>
                                    );
                                })}
                            </div>
                        );
                    })
                )}
                <div>
                    <PopupComponent 
                        open={isOpen} 
                        onClose={()=>setIsOpen(false)} 
                        claseId={claseIdSeleccionada}>
                    </PopupComponent>
                </div>
            </section>
        </div>
    );
}