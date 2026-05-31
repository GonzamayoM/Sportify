import {useState, useEffect} from 'react';
import { useNavigate } from 'react-router-dom';
import { getProfesores, getClasesCronograma, eliminarClase } from '../services/apiService';
import '../assets/styles/ListarClases.css';
export default function ListarClases() {
    const [clasesCronograma, setClasesCronograma] = useState([]);
    const [mensaje , setMensaje]= useState('');
    const navigate= useNavigate();
    const [Profesores, setProfesores] = useState([]);
    const [mostrarCartel, setMostrarCartel] = useState(false); 
const [claseABorrar, setClaseABorrar] = useState(null); 

    const CargarClases = async () => {
        try{
            const data= await getClasesCronograma();
            setClasesCronograma(data);
        }
        catch(error){
            setMensaje("no se pudo cargar las clases");
            return;
        }
    }

    useEffect(() => {
        CargarClases();
        const cargarProfesores = async () => {
            try {
                const datos = await getProfesores();
                setProfesores(datos);
            } catch(error) {
                setMensaje('Error al cargar los profesores disponibles.');
                return;
            }
        };
        cargarProfesores();
    }, []);
    const handleEliminar = async () => {
    try {
        await eliminarClase(claseABorrar); 
        setMensaje('Clase borrada exitosamente');
        
        setClasesCronograma(clasesCronograma.filter(clase => clase.id !== claseABorrar));
        
        setMostrarCartel(false); 
        setClaseABorrar(null);
    } catch(error) {
        setMensaje('Error al eliminar clase');
    }
};
    return (
        <div className='main2'>
            <section className='contenedor'>
                {mostrarCartel && (
             <div className="cartel-fondo-oscuro">
                <div className="cartel-modal">
                    <h3>¡Atención!</h3>
                    <p>¿Estás seguro de que deseas eliminar esta clase?</p>
            
                 <div className="cartel-botones">
                    <button 
                        className="btn-cancelar" 
                      onClick={() => {
                         setMostrarCartel(false);
                         setClaseABorrar(null);
                         }}
                         >
                         Cancelar
                     </button>
                      <button 
                           className="btn-confirmar" 
                           onClick={handleEliminar}
                       >
                           Sí, eliminar
                       </button>
                      </div>
                 </div>
              </div>)}
                {clasesCronograma.length == 0 ? (
                    <div className="mensaje-vacio">
                        <h1>No hay clases cargadas en este momento </h1>
                        <p>Vuelva a revisar más tarde.</p>
                    </div>
                ) : ( clasesCronograma.map((clases)=> {
                    const profe = Profesores.find(p => p.id === clases.usuarioId);
                    return(
                        <article key={clases.id} className='contendor-clase'>
                            <div className='claseinfo'>
                                <span className="actividad">actividad: {clases.nombreActividad} </span>
                                <span className="profesor">Profe:  {profe ? profe.nombre+" "+profe.apellido : "Sin asignar"}</span>
                                <span className="fecha">fecha: {clases.dia + clases.hora}</span>
                                <span className="cupo">Cupos: {clases.cupo}</span>
                                <span className="precio">precio: {clases.precio}</span>
                                <button className='boton-editar' onClick={() => navigate(`/editar-clase/${clases.id}`)}>EDITAR</button>
                               <button className='boton-eliminar' onClick={() => {setClaseABorrar(clases.id); setMostrarCartel(true);}}>ELIMINAR CLASE </button>
                            </div>
                        </article>
                    )
                }))}
            </section>
        </div>
    );



}