import {useState, useEffect} from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { editarClase, getProfesores } from '../services/apiService';
import {getClase, getDias, getActividades} from '../services/apiService';
import '../Style/EditarClase.css';
export default function EditarClase() {
   
    const [mensaje, setMensaje] = useState('');
    const [Profesores, setProfesores] = useState([]);
    const navigate = useNavigate(); // Hook para redirigir después de editar
    const { id } = useParams();
    const [Dias, setDias] = useState([]);
     const [Actividad, setActividad] = useState([]);
      const [Clase, setClase] = useState();
    const [cargando, setCargando] = useState(true); // Estado para manejar la carga de datos
  useEffect(() => {
        const cargarDatos = async () => {
            try {
                    const dataprofesores= getProfesores();
                    setProfesores(dataprofesores);
                    const datosclase= ObtenerClaseCronograma(id);
                    setClase(datosclase);
                setCargando(false); 
            } catch (error) {
                setMensaje('Error al cargar los datos de la clase.');
                return;
            }
        };
        cargarDatos();
         const cargarDias = async () => {
            try {
                const datos = await getDias();
                setDias(datos);
            }
            catch(error){
                setMensaje('Error al cargar los dias de la semana.');
                return;
            }
        }
        cargarDias();
        const cargarActividades = async () => {
            try {
                const datos = await getActividades();
                setActividad(datos);
            }
            catch(error){
                setMensaje('Error al cargar las actividades disponibles.');
                return;
            }
        }
        cargarActividades();
    }, [id]);
    const handleactualizar = async (e) => {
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
            setMensaje('El precio no puede ser negativo.');
            return;
        }
        if (Clase.cupo <= 0 ) {
            setMensaje('El cupo no puede ser negativo.');
            return;
        }
        // validacion de la hora (Para TimeOnly en C#)
    // Este Regex verifica el formato HH:mm en 24 horas (ej. "09:30" o "14:45")
    const regexHora = /^([01]?[0-9]|2[0-3]):[0-5][0-9]$/;
    
    if (!regexHora.test(Clase.hora)) {
        setMensaje('La hora ingresada no es válida. Use el formato HH:MM (ej. 14:30).');
        return;
    }
        const EditarClase = async () => {
        try {
                setMensaje(editarClase(Clase)); // Llama a la función para editar la clase en el backend
            }
            catch (error) {
            setMensaje(error);
            return;
        }
        EditarClase();
        navigate("/Cronograma"); // Redirige al cronograma después de editar
    }
    }
    if (cargando) {
        return <div>Cargando datos...</div>;
    }
    return (
        <div className = "editar-clase-page">
            <h1 className='sportify'> Sportify </h1>
                <div className="mensaje">
                    <strong>{mensaje}</strong>
                </div>
            <form onSubmit={handleEditarclase} className ="editar-clase">
                <select name="nombreActividad" value={Clase.nombreActividad} onChange={handleactualizar}>
                    <option value="" disabled>Seleccione una actividad...</option>
                    {Actividad.map(act => (
                        <option key={act} value={act}>
                            {act}
                        </option>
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
                {/* opciones de dias */}
                <select name="dia" value={Clase.dia} onChange={handleactualizar} >
                    <option value="" disabled>Seleccione un día...</option>
                    {Dias.map(dia => (
                        <option key={dia} value={dia}>
                            {dia}
                        </option>
                    ))}
                </select>
                {/* valida el formato de la hora con type="time" para que el usuario solo pueda ingresar horas válidas */}
                <article className='hora'>
                <input 
                    type="time" 
                    placeholder="Hora" 
                    value={Clase.hora} 
                    onChange={handleactualizar} 
                    name="hora" 
                    style={{ padding: '5px' }}
                />
                </article>
                {/* seleccionar el profesor actualiza automáticamente Clase.usuarioId */}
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
                
                <button className='boton-Editar' type='button' onClick={handleEditarclase}>Editar Clase </button>
            </form>
            <button className='boton-volver' onClick={() => Navigate("/Cronograma")}>Volver al Inicio</button>
        </div>
    );


    }