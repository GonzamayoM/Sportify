import {useState, useEffect} from 'react';
import { useNavigate } from 'react-router-dom';
import { getProfesores,getClaseRealesEliminadas} from '../services/apiService';
import '../assets/styles/ListarClases.css';
export default function ListarClasesRealesEliminadas() {
    const [clasesReales, setClasesReal] = useState([]);
    const [mensaje , setMensaje]= useState('');
    const navigate= useNavigate();
    const [Profesores, setProfesores] = useState([]);
    const [mostrarCartel, setMostrarCartel] = useState(false); 
const [claseRecuperar, setClaseRecuperar] = useState(null); 

    const CargarClases = async () => {
        try{
            const data= await getClaseRealesEliminadas();
            setClasesReal(data);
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
    /*const handlerecuperar = async () => {
    try {
        await eliminarClase(claseABorrar); 
        setMensaje('Clase borrada exitosamente');
        
        setClasesCronograma(clasesCronograma.filter(clase => clase.id !== claseABorrar));
        
        setMostrarCartel(false); 
        setClaseABorrar(null);
    } catch(error) {
        setMensaje('Error al eliminar clase');
}}*/

    return (
        <div className='main2'>
            <section className='contenedor'>
                {/*mostrarCartel && (
             <div className="cartel-fondo-oscuro">
                <div className="cartel-modal">
                    <h3>¡Atención!</h3>
                    <p>¿Estás seguro de que deseas recuperar la clase?</p>
            
                 <div className="cartel-botones">
                    <button 
                        className="btn-cancelar" 
                      onClick={() => {
                         setMostrarCartel(false);
                         setClaseRecuperar(null);
                         }}
                         >
                         Cancelar
                     </button>
                      <button 
                           className="btn-confirmar" 
                           onClick={handlerecuperar}
                       >
                           Sí
                       </button>
                      </div>
                 </div>
              </div>)*/}
                {clasesReales.length == 0 ? (
                    <div className="mensaje-vacio">
                        <h1>No hay clases eliminadas  </h1>
                    </div>
                ) : ( clasesReales.map((clases)=> {
                    const profe = Profesores.find(p => p.id === clases.usuarioId);
                    return(
                        <article key={clases.id} className='contendor-clase'>
                            <div className='claseinfo'>
                                <span className="actividad">actividad: {clases.nombreActividad} </span>
                                <span className="profesor">Profe:  {profe ? profe.nombre+" "+profe.apellido : "Sin asignar"}</span>
                               <span className="fecha">fecha: {clases.fecha?.replace('T', ' ')}</span>
                                <span className="cupo">Cupos: {clases.cupo}</span>
                                <span className="precio">precio: {clases.precio}</span>
                              {/* <button className='boton-eliminar' onClick={() => {setClaseRecuperar(clases.id); setMostrarCartel(true);}}>RECUPERAR CLASE </button>*/}
                            </div>
                        </article>
                    )
                }))}
            </section>
        </div>
    );



}