import {useState, useEffect} from 'react';
import { useNavigate } from 'react-router-dom';
import { getProfesores, getMembresias, getClasesRealesRenovar, getPrecioMembresiaRenovada } from '../services/apiService';
import '../assets/styles/ListarClases.css';
export default function ListarClases() {
    const [membresias, setMembresias] = useState([]);
    const [Profesores, setProfesores] = useState([]);
    const [mensaje , setMensaje]= useState('');
    const navigate= useNavigate();
    const [mostrarCartel, setMostrarCartel] = useState(false); 

    const [costoRenovar, setCostoRenovar] = useState(0);
    const [idClasesRenovar, setidClasesRenovar] = useState([]);

    const CargarClases = async () => {
        try{
            // obtener membresias del user
            const response= await getMembresias();
            setMembresias(response.data);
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
    
    const handleRenovar = async (claseCronogramaId) => {
        try{
            const params = new URLSearchParams();
            params.append('idClaseCrono',claseCronogramaId);
            const responseClases = getClasesRealesRenovar(params);

            setidClasesRenovar(responseClases.data);

            const params2 = new URLSearchParams();
            responseClases.data.forEach(id => params2.append("idClasesReales", id));
            const responsePrecio = getPrecioMembresiaRenovada(params2);

            setCostoRenovar(responsePrecio.data);
        }
        catch(error){
            toast.error(error.response.data, {
                position: "top-center",
                autoClose: 5000,
                hideProgressBar: false,
                closeOnClick: true,
                pauseOnHover: true,
                draggable: true,
                progress: undefined,
                theme: "colored",
                transition: Zoom,
            });
        }
    };

    return (
        <div className='main2'>
            <section className='contenedor'>
                {clasesCronograma.length == 0 ? (
                    <div className="mensaje-vacio">
                        <h1>No hay membresias en este momento </h1>
                        <p>Vuelva a revisar más tarde.</p>
                    </div>
                ) : ( membresias.map((membresia)=> {
                    const profe = Profesores.find(p => p.id === membresia.claseCronograma.usuarioId);
                    return(
                        <article key={membresia.id} className='contendor-clase'>
                            <div className='claseinfo'>
                                <span className="actividad">actividad: {membresia.claseCronograma.nombreActividad} </span>
                                <span className="profesor">Profe:  {profe ? profe.nombre+" "+profe.apellido : "Sin asignar"}</span>
                                <span className="fecha">fecha: {membresia.claseCronograma.dia + membresia.claseCronograma.hora}</span>
                                <span className="fecha">Vencimiento: {membresia.vencimiento}</span>
                                <button className='boton-editar' onClick={() => handleRenovar(membresia.claseCronogramaId)}>RENOVAR</button>
                            </div>
                        </article>
                    )
                }))}
            </section>
            <PopupComponent
                open={isOpen}
                onClose={() => setIsOpen(false)}
                onPay={}
                monto={costoRenovar}
                operacion={6}
                selectedIds={idClasesRenovar}
                pagoTodo={1}
                semanaInicio={0}
                fechaInicio={null}
            />
        </div>
    );



}