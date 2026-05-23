import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { editarClase, getProfesores, getClase, getDias, getActividades } from '../services/apiService';
import '../Style/EditarClase.css';

export default function EditarClase() {
    const [mensaje, setMensaje] = useState('');
    const [Profesores, setProfesores] = useState([]);
    const [Dias, setDias] = useState([]);
    const [Actividad, setActividad] = useState([]);
    const [Clase, setClase] = useState(null); // Iniciamos en null
    const [cupoantiguo, setCupoAntiguo] = useState();
    const [cargando, setCargando] = useState(true); 
    
    const navigate = useNavigate(); 
    const { id } = useParams();

    useEffect(() => {
        const cargarTodo = async () => {
            try {
                // 1. Pedimos TODO al mismo tiempo (mucho más rápido)
                const [dataprofesores, datosclase, datosDias, datosActividades] = await Promise.all([
                    getProfesores(),
                    getClase(id),
                    getDias(),
                    getActividades()
                ]);

                setProfesores(dataprofesores);
                setDias(datosDias);
                setActividad(datosActividades);

                // 2. C# a veces manda la hora como "14:30:00", pero HTML necesita "14:30". Lo cortamos aquí.
                if (datosclase && datosclase.hora && datosclase.hora.length > 5) {
                    datosclase.hora = datosclase.hora.substring(0, 5);
                }

                setClase(datosclase);
                setCupoAntiguo(datosclase.cupo);

            } catch (error) {
                console.error("Error al cargar la API:", error);
                setMensaje('Error al cargar la información. Revisa la consola.');
            } finally {
                setCargando(false);
            }
        };

        cargarTodo();
    }, [id]);

    const handleactualizar = (e) => {
        const { name, value } = e.target; 
        const parsedValue = (name === "usuarioId" || name === "precio" || name === "cupo") && value !== "" 
            ? Number(value) 
            : value;
            
        setClase(prevState => ({ ...prevState, [name]: parsedValue }));
    }

    const handleEditarclase = async (e) => {
        e.preventDefault();
    
        if (!Clase.nombreActividad || !Clase.descripcion || !Clase.dia || !Clase.hora || !Clase.usuarioId) {
            setMensaje('Por favor, complete todos los campos.');
            return;
        }
        if (Clase.precio <= 0 ) {
            setMensaje('El precio no puede ser negativo ni cero.');
            return;
        }
        if (Clase.cupo <= 0 ) {
            setMensaje('El cupo no puede ser negativo ni cero.');
            return;
        }
        if (Clase.cupo < cupoantiguo ){
            setMensaje('El cupo no puede ser menor al cupo antiguo : ' + cupoantiguo);
            return;
        }

        const regexHora = /^([01]?[0-9]|2[0-3]):[0-5][0-9]$/;
        if (!regexHora.test(Clase.hora)) {
            setMensaje('La hora ingresada no es válida. Use el formato HH:MM (ej. 14:30).');
            return;
        }
        
        try {
           
            const claseParaEnviar = {
                ...Clase,
                hora: Clase.hora + ":00"
            };

            const respuesta = await editarClase(claseParaEnviar); 
            setMensaje(respuesta.mensaje || "Clase editada con éxito");
            
            setTimeout(() => {
                navigate("/");//CAMBIAR ESTOOOOOOOOOOOOOOOOOOOOOOO
            }, 1500);

        } catch (error) {
            setMensaje("Error al guardar los cambios: " + (error.response?.data?.mensaje || error.message));
        }
    }

    if (cargando) {
        return <div style={{textAlign: 'center', marginTop: '50px'}}>Cargando datos...</div>;
    }

    if (!Clase) {
        return <div style={{textAlign: 'center', marginTop: '50px'}}>{mensaje}</div>;
    }

    return (
        <div className="editar-clase-page">
            <h1 className='sportify'> Sportify </h1>
            
            {mensaje && (
                <div className="mensaje-editar" style={{color: 'red', marginBottom: '10px'}}>
                    <strong>{mensaje}</strong>
                </div>
            )}

            <form onSubmit={handleEditarclase} className ="editar-clase">
                <select name="nombreActividad" value={Clase.nombreActividad} onChange={handleactualizar}>
                    <option value="" disabled>Seleccione una actividad...</option>
                    {Actividad.map(act => (
                        <option key={act} value={act}>{act}</option>
                    ))}
                </select>

                <article className='descripcion'>   
                    <input type="text" placeholder="Descripción" value={Clase.descripcion} onChange={handleactualizar} name="descripcion" />
                </article> 

                <article className='precio'>
                    <input type="number" placeholder="Precio" value={Clase.precio} onChange={handleactualizar} name="precio" />
                </article>

                <article className='cupo'>
                    <input type="number" placeholder="Cupo" value={Clase.cupo} onChange={handleactualizar} name="cupo" />
                </article>

                <select name="dia" value={Clase.dia} onChange={handleactualizar} >
                    <option value="" disabled>Seleccione un día...</option>
                    {Dias.map(dia => (
                        <option key={dia} value={dia}>{dia}</option>
                    ))}
                </select>

                <article className='hora'>
                    <input type="time" placeholder="Hora" value={Clase.hora} onChange={handleactualizar} name="hora" style={{ padding: '5px' }} />
                </article>

                <select name="usuarioId" value={Clase.usuarioId} onChange={handleactualizar} >
                    <option value="" disabled>Seleccione un Profesor</option>
                    {Profesores.length === 0 && (
                        <option value="" disabled>No hay profesores disponibles</option>
                    )}
                    {Profesores.map(Profesor => (
                        <option key={Profesor.id} value={Profesor.id}>
                             {Profesor.nombre} {Profesor.apellido}
                        </option>
                    ))}
                </select>
                
                <button className='boton-Editar' type='submit'>Guardar Cambios</button>
            </form>

            <button className='boton-volver' onClick={() => navigate("/")}>Volver al Inicio</button>
        </div>
    );
}