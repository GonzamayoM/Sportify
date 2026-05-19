import {useState, useEffect} from 'react';
import { useNavigate } from 'react-router-dom';
import { getProfesores, getClasesCronograma, eliminarClase } from '../services/apiService';
import '../assets/styles/ListarClases.css';
export default function ListarClases() {
    const [clasesCronograma, setClasesCronograma] = useState([]);
    const [mensaje , setMensaje]= useState('');
    const navigate= useNavigate();
    const [Profesores, setProfesores] = useState([]);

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
    const handleEliminar = async (id) => {
        try{
            await eliminarClase(id);
            setMensaje('clase borrada exitosamente');
            CargarClases();
            return;
        }
        catch(error){
            setMensaje('error al eliminar clase')
            return;
        }

    }
    return (
        <div className='main2'>
            <section className='contenedor'>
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
                                <button className='boton-eliminar' onClick={() => handleEliminar(clases.id) }> ELIMINAR CLASE </button>
                            </div>
                        </article>
                    )
                }))}
            </section>
        </div>
    );



}