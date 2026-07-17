import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { getProfesores, getReales, cancelarClase, getClasesPasadas } from '../services/apiService';
import '../assets/styles/ListarClasesReales.css';
import EstasSeguroComponent from "@/components/EstasSeguroComponent.jsx";

export default function ListarClases() {
    const [clasesReales, setClasesReales] = useState([]);
     const [clasesRealesPasadas, setClasesRealesPasadas] = useState([]);
    const [mensaje, setMensaje] = useState('');
    const navigate = useNavigate();
    const [Profesores, setProfesores] = useState([]);
    const [mostrarCartel, setMostrarCartel] = useState(false);
    const [claseABorrar, setClaseABorrar] = useState(null);
    const [isOpen, setIsOpen] = useState(false);
    const [claseIdSeleccionada, setClaseIdSeleccionada] = useState(0);
    const [pasadasFiltro, setPasadasFiltro] = useState(false);
    const [diaFiltro, setDiaFiltro] = useState('Lunes'); 

    const CargarClases = async () => {
        try {
            const data = await getReales();
            setClasesReales(data);
            const pasadas = await getClasesPasadas();
            setClasesRealesPasadas(pasadas);
        } catch (error) {
            setMensaje("No se pudieron cargar las clases");
            return;
        }
    }

    useEffect(() => {
        CargarClases();
        const cargarProfesores = async () => {
            try {
                const datos = await getProfesores();
                setProfesores(datos);
            } catch (error) {
                setMensaje('Error al cargar los profesores disponibles.');
                return;
            }
        };
        cargarProfesores();
    }, []);

    const handleEliminar = async () => {
        try {
            await cancelarClase(claseABorrar);
            setMensaje('Clase cancelada exitosamente');
            setClasesReales(clasesReales.filter(clase => clase.id !== claseABorrar));
            setMostrarCartel(false);
            setClaseABorrar(null);
        } catch (error) {
            setMensaje('Error al cancelar clase');
        }
    };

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
                        advertencia={"¿Estás seguro de que deseas cancelar esta clase?"}
                        confirmar={"Sí, Cancelar"}
                        onCancelar={() => {
                            setMostrarCartel(false);
                            setClaseABorrar(null);
                        }}
                        onConfirmar={() => { handleEliminar() }}
                    />
                )}

                {clasesReales.length === 0 ? (
                    <div className="mensaje-vacio">
                        <h1>No hay clases cargadas en este dia </h1>
                    </div>
                ) : (
                    diasAMostrar.map((dia) => {
                        const clasesDelDia = clasesAgrupadas[dia];

                        if (!clasesDelDia || clasesDelDia.length === 0) return(
                             <div key={dia} className="mensaje-vacio">
                        <h1>No hay clases cargadas en este dia </h1>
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
                                                <span className="profesor">Profe: {profe ? profe.nombre + " " + profe.apellido : "Sin asignar"}</span>
                                                <span className="fecha">Fecha: {fechaLimpia}</span>
                                                <span className="cupo">Cupos: {clases.cupo}</span>
                                                <span className="precio">Precio: {clases.precio}</span>
                                                <span className="inscriptos">Inscriptos: {clases.inscriptos}</span>
                                               {!pasadasFiltro && (
                                                    <>
                                                        <button className='boton-editar' onClick={() => navigate(`/editar-claseReal/${clases.id}`)}>EDITAR PROFESOR</button>
                                                        <button className='boton-eliminar' onClick={() => { setClaseABorrar(clases.id); setMostrarCartel(true); }}>CANCELAR CLASE </button>
                                                    </>
                                                )}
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
            </section>
        </div>
    );
}