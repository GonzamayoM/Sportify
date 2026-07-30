
import React, { useState , useEffect } from 'react';
import { getProfesores } from '../services/apiService';
import { crearClase } from '../services/apiService';
import '../assets/styles/CrearClase.css'; 
import { useNavigate } from 'react-router-dom';
import { getDias, getActividades } from '../services/apiService';
export default function CrearClase() {
    const [Clase, setClase] = useState({
        nombreActividad: "",
        descripcion: "",
        precio: "",
        cupo: "",
        dia: "",
        hora: "",
        usuarioId:""
    });
    // estado para mostrar mensajes
    const [mensaje, setMensaje] = useState('');
    // etado para los usuarios que son profesores, es un vector y permite mostrar un dropdown con los profesores disponibles
    const [Profesores, setProfesores] = useState([]); 
    //estados para los dias y actividade, mas facil ya estan definidos
    const [Dias, setDias] = useState([]);
    const [Actividad, setActividad] = useState([]);
    const Navigate = useNavigate();
    const [esError, setEsError] = useState(false);
const horasDisponibles = [
    "08:00", "09:00", "10:00", "11:00", "12:00", 
    "13:00", "14:00", "15:00", "16:00", "17:00", 
    "18:00", "19:00", "20:00"
];
    //carga los profesores disponibles al vector
    useEffect(() => {
       const cargarProfesores = async () => {
        try {
            const datos = await getProfesores(); 
            setProfesores(datos); 
        } catch(error) {
            setMensaje('Error al cargar los profesores disponibles.');
        }
       };
        cargarProfesores();
        const cargarDias = async () => {
            try {
               const datos = await getDias();
               const diasSinDomingo = datos.filter(d => d.toLowerCase() !== "domingo");
                    setDias(diasSinDomingo);
            }
            catch(error){
                setMensaje('Error al cargar los dias de la semana.');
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
            }
        }
        cargarActividades();
    }, []);

    // maneja loccambios en los campos del formulario y actualiza el estado de Clase
   const handleinsercion = async (e) => {
        const { name, value } = e.target; 
        
        // convierte a num los campos que deben ser numéricos (usuarioId, precio, cupo) y solo si el valor no está vacío
        const parsedValue = (name === "usuarioId" || name === "precio" || name === "cupo") && value !== "" 
            ? Number(value) 
            : value;

        setClase(prevState => ({ ...prevState, [name]: parsedValue }));  // Actualiza el estado de Clase con el nuevo valor
    }
    
    // 
    const handleCrearclase = async (e) => {
        e.preventDefault();
    
        if (!Clase.nombreActividad || !Clase.descripcion || !Clase.dia || !Clase.hora || !Clase.usuarioId) {
             setEsError(true);
            setMensaje('Por favor, complete todos los campos.');
            return;
        }
        if (Clase.precio <= 0 ) {
             setEsError(true);
            setMensaje('El precio no puede ser negativo o 0.');
            return;
        }
        if (Clase.cupo <= 0 ) {
             setEsError(true);
            setMensaje('El cupo no puede ser 0 o negativo.');
            return;
        }
    const regexHora = /^([01]?[0-9]|2[0-3]):[0-5][0-9]$/;
     
    if (!regexHora.test(Clase.hora)) {
        setMensaje('La hora ingresada no es válida. Use el formato HH:MM (ej. 14:30).');
        return;
    }
    const CargarClase = async () => {
        try {
             await crearClase(Clase);
             setEsError(false);
             setMensaje('clase creada exitosamente');
             setTimeout(() => {
                Navigate("/"); 
            }, 2000);
            }
            catch (error) {
                setEsError(true);
                setMensaje(error.response?.data?.mensaje || 'Error al crear la clase.'); // Muestra el mensaje de error del backend si existe
            }} 
            CargarClase();  
    }
    
   return (
        <div className = "creat-clase-page">
            <article className='sportify'> Sportify </article>
                <div className={`mensaje ${esError ? 'error' : 'exito'}`}>
                    <strong>{mensaje}</strong>
                </div>
            <form onSubmit={handleCrearclase} className ="creat-clase">
                <span className="texto">Actividad: </span>
                <select name="nombreActividad" value={Clase.nombreActividad} onChange={handleinsercion}>
                    <option value="" disabled>Seleccione una actividad...</option>
                    {Actividad?.map(act => (
                        <option key={act} value={act}>
                            {act}
                        </option>
                    ))}
                </select>
                <article className='descripcion'>
                <span className="texto">Descripción: </span>   
                <input type="text" placeholder="Descripción" value={Clase.descripcion} onChange={handleinsercion} name="descripcion" />
                </article> 
                 <article className='precio'>
                <span className="texto">Precio: </span>
                <input type="number" placeholder="Precio" value={Clase.precio} onChange={handleinsercion} name="precio" />
                </article>
                    <article className='cupo'>
                <span className="texto">Cupo: </span>
                <input type="number" placeholder="Cupo" value={Clase.cupo} onChange={handleinsercion} name="cupo" />
                </article>
                {/* opciones de dias */}
                 <span className="texto">Día: </span>
                <select name="dia" value={Clase.dia} onChange={handleinsercion} >
                    <option value="" disabled>Seleccione un día...</option>
                    {Dias?.map(dia => (
                        <option key={dia} value={dia}>
                            {dia}
                        </option>
                    ))}
                </select>
                {/* valida el formato de la hora con type="time" para que el usuario solo pueda ingresar horas válidas */}
               <article className='hora'>
                 <span className="texto">Hora: </span>
              <select name="hora" value={Clase.hora} onChange={handleinsercion}>
               <option value="" disabled>Seleccione un horario...</option>
                {horasDisponibles.map(hora => (
                    <option key={hora} value={hora}>
                 {hora} hs
                 </option>
                   ))}
              </select>
               <span className="texto">Profesores: </span>
                </article>
                {/* seleccionar el profesor actualiza automáticamente Clase.usuarioId */}
                <select name="usuarioId" value={Clase.usuarioId} onChange={handleinsercion} >
                    <option value="" disabled>Seleccione un Profesor</option>
                {Profesores?.length === 0 && (
                        <option value="" disabled>No hay profesores disponibles</option>
                    )}
                    {Profesores.map(Profesor => (
                        <option key={Profesor.id} value={Profesor.id}>
                             {Profesor.nombre} {Profesor.apellido}
                        </option>
                    ))}
                </select>
                
                <button className='boton-crear' type='submit'>Crear Clase</button>
            </form>
            <button className='boton-volver' onClick={() => Navigate("/")}>Volver al Inicio</button>
        </div>
    )
}