import { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { editarClase, getProfesores, getClase, getDias, getActividades,getAnotados } from '../services/apiService';
import '../assets/styles/EditarClase.css';

export default function EditarClase() {
    const [mensaje, setMensaje] = useState('');
    const [Profesores, setProfesores] = useState([]);
    const [Dias, setDias] = useState([]);
    const [Actividad, setActividad] = useState([]);
    const [Clase, setClase] = useState(null); // Iniciamos en null
    const [anotados, setAnotados] = useState([]);
    const [cargando, setCargando] = useState(true); 
    
    const navigate = useNavigate(); 
    const { id } = useParams();
    const horasDisponibles = [
    "08:00", "09:00", "10:00", "11:00", "12:00", 
    "13:00", "14:00", "15:00", "16:00", "17:00", 
    "18:00", "19:00", "20:00"];

    useEffect(() => {
        const cargarTodo = async () => {
            try {
                // 1. Pedimos TODO al mismo tiempo (mucho más rápido)
                const [dataprofesores, datosclase, datosDias, datosActividades] = await Promise.all([
                    getProfesores(),
                    getClase(id),
                    getDias(),
                    getActividades(),
                ]);
                const diasSinDomingo = datosDias.filter(d => d.toLowerCase() !== "domingo");
                    setDias(diasSinDomingo);
                setProfesores(dataprofesores);
                setActividad(datosActividades);

                
                if (datosclase && datosclase.hora && datosclase.hora.length > 5) {
                    datosclase.hora = datosclase.hora.substring(0, 5);
                }

                setClase(datosclase);

            } catch (error) {
                console.error("Error al cargar la API:", error);
                setMensaje('Error al cargar la información.');
            } finally {
                setCargando(false);
            }
        };

        cargarTodo();
    }, [id]);

    const cargarAnotados = async () => {
        try{const datosAnotados= await getAnotados(Clase.id);

            setAnotados(datosAnotados);
            return datosAnotados;
        }
        catch(error){
            setMensaje('Error en cargar anotados');
            return;
        }

    }

    const handleactualizar = (e) => {
        const { name, value } = e.target; 
        const parsedValue = (name === "usuarioId" || name === "precio" || name === "cupo") && value !== "" 
            ? Number(value) 
            : value;
            
        setClase(prevState => ({ ...prevState, [name]: parsedValue }));
    }

    const handleEditarclase = async (e) => {
        e.preventDefault();
        const inscriptosActuales = await cargarAnotados();
    
        if (!Clase.nombreActividad || !Clase.descripcion || !Clase.dia || !Clase.hora || !Clase.usuarioId) {
            setMensaje('Por favor, complete todos los campos.');
            return;
        }
        if (Clase.precio <= 0 ) {
            setMensaje('El precio no puede ser negativo o 0.');
            return;
        }
        if (Clase.cupo <= 0 ) {
            setMensaje('El cupo no puede ser negativo ni cero.');
            return;
        }
        if (Clase.cupo < + inscriptosActuales.length ){
            setMensaje('El cupo no puede ser menor a los anotados : ' + + inscriptosActuales.length);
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
                navigate("/listar-clases");
            }, 1500);

        } catch (error) {
            setMensaje("Error por profesor no disponible en la fecha");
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
                <article name="nombreActividad" value={Clase.nombreActividad} readOnly>
                    <input type="text" value={Clase.nombreActividad} readOnly name="nombreActividad" />
                </article>

                <article className='descripcion'>   
                    <input type="text" placeholder="Descripción" value={Clase.descripcion} onChange={handleactualizar} name="descripcion" />
                </article> 

                <article className='precio'>
                    <input type="number" placeholder="Precio" value={Clase.precio} onChange={handleactualizar} name="precio" />
                </article>

                <article className='cupo'readOnly>
                    <input type="number" placeholder="Cupo" value={Clase.cupo} onChange={handleactualizar} name="cupo" />
                </article>

                <select name="dia" value={Clase.dia} onChange={handleactualizar} >
                    <option value="" disabled>Seleccione un día...</option>
                    {Dias.map(dia => (
                        <option key={dia} value={dia}>{dia}</option>
                    ))}
                </select>

                <article className='hora'>
              <select name="hora" value={Clase.hora} onChange={handleactualizar}>
               <option value="" disabled>Seleccione un horario...</option>
                {horasDisponibles.map(hora => (
                    <option key={hora} value={hora}>
                 {hora} hs
                 </option>
                   ))}
              </select>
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

            <button className='boton-volver' onClick={() => navigate("/listar-clases")}>Volver Atras</button>
        </div>
    );
}