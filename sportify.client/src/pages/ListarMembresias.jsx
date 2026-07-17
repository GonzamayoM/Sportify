import {useState, useEffect} from 'react';
import { useNavigate } from 'react-router-dom';
import { getProfesores, getMembresias, getClasesRealesRenovar, getPrecioMembresiaRenovada } from '../services/apiService';
import { getClasesRealesConListaDeIds } from '../services/apiService';
import '../assets/styles/ListarClases.css';
import '../assets/styles/PagarConTarjetaPage.css'
import '../assets/styles/PagarRestoPage.css'
import PopupComponent from "../components/PopupComponent";
import PopUpMostrarReservadasComponent from "../components/PopUpMostrarReservadasComponent";
import {toast, Zoom} from 'react-toastify';



export default function ListarClases() {
    const [membresias, setMembresias] = useState([]);
    const [Profesores, setProfesores] = useState([]);
    const [mensaje , setMensaje]= useState('');
    const navigate= useNavigate();
    const [isOpen, setIsOpen] = useState(false);
    const [isOpenReservadas, setIsOpenReservadas] = useState(false);
    const [mostrarCartel, setMostrarCartel] = useState(false); 

    const [costoRenovar, setCostoRenovar] = useState(0);
    const [idClasesRenovar, setidClasesRenovar] = useState([]);
    const [reservadas, setReservadas] = useState([]);

    const formatearVencimiento = (vencimiento) => {
        if (!vencimiento) return 'Sin fecha';
        const fecha = new Date(vencimiento);
        if (Number.isNaN(fecha.getTime())) return 'Fecha invalida';
        return fecha.toLocaleDateString('es-AR');
    };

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
            console.log("entre a handle");
            const params = new URLSearchParams();
            params.append('idClaseCrono',claseCronogramaId);
            const responseClases = await getClasesRealesRenovar(params);
            console.log("pase get clases renovar");
            setidClasesRenovar(responseClases.data);

            const params2 = new URLSearchParams();
            responseClases.data.forEach(id => params2.append("idClasesReales", id));
            const responsePrecio = await getPrecioMembresiaRenovada(params2);
            console.log("pase get precio");
            setCostoRenovar(responsePrecio.data);

            setIsOpen(true);
        }
        catch(error){
            toast.error(error.response?.data, {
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

    const handleVerReservadas = async (claseCronogramaId) => {
        try{
            console.log("entre");
            const params = new URLSearchParams();
            params.append('idClaseCrono',claseCronogramaId);
            const responseClases = await getClasesRealesRenovar(params);
            console.log("pase el primer metodo");
            const params2 = new URLSearchParams();
            responseClases.data.forEach(id=>params2.append('ids',id));
            const responseClasesReales = await getClasesRealesConListaDeIds(params2);
            console.log("pase segundo metodo");
            setReservadas(responseClasesReales.data);

            setIsOpenReservadas(true);
            console.log("abri el pop up");
        }
        catch(error){
            toast.error(error.response?.data, {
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

    const checkVencimiento = (membresia) => {
        if (!membresia?.vencimiento) return false;

        const fechaVencimiento = new Date(membresia.vencimiento);
        if (Number.isNaN(fechaVencimiento.getTime())) return false;

        const hoy = new Date();
        const anioMesSiguiente = hoy.getMonth() === 11 ? hoy.getFullYear() + 1 : hoy.getFullYear();
        const mesSiguiente = (hoy.getMonth() + 1) % 12;

        return (
            fechaVencimiento.getFullYear() > anioMesSiguiente ||
            (fechaVencimiento.getFullYear() === anioMesSiguiente && fechaVencimiento.getMonth() > mesSiguiente)
        );
    };

    const onClickVolver = async () => {
        navigate("../", {replace: true});
    };

    return (
        <div className='main2'>
            <section className='contenedor'>
                {membresias.length == 0 ? (
                    <div className="mensaje-vacio">
                        <h1>No hay membresias en este momento </h1>
                        <p>Vuelva a revisar más tarde.</p>
                    </div>
                ) : ( membresias.map((membresia)=> {
                    const profe = Profesores.find(p => p.id === membresia.claseCronograma.usuarioId);
                    return(
                        <article key={membresia.id} className='contendor-clase'>
                            <div className='claseinfo'>
                                <span className="actividad">Membresia: {membresia.claseCronograma.nombreActividad} </span>
                                <span className="profesor">Profe:  {profe ? profe.nombre+" "+profe.apellido : "Sin asignar"}</span>
                                <span className="fecha">fecha de clases: Los dias {membresia.claseCronograma.dia} - a las {membresia.claseCronograma.hora}</span>
                                <span className="fecha">Fecha de inicio de membresia: {formatearVencimiento(membresia.fechaInicio)}</span>
                                <span className="fecha">Vencimiento de membresia: {formatearVencimiento(membresia.vencimiento)}</span>
                                {checkVencimiento(membresia) == false && <button className='boton-editar' onClick={() => handleVerReservadas(membresia.claseCronogramaId)}>Ver clases reservadas</button>}
                                {checkVencimiento(membresia) == false && <button className='boton-editar' onClick={() => handleRenovar(membresia.claseCronogramaId)}>RENOVAR</button>}
                            </div>
                        </article>
                    )
                }))}
            </section>
            <button className='boton-secundario' onClick={onClickVolver}>Volver</button>
            <PopupComponent
                open={isOpen}
                onClose={() => setIsOpen(false)}
                onPay={()=>{}}
                monto={costoRenovar}
                operacion={6}
                selectedIds={idClasesRenovar}
                pagoTodo={0}
                semanaInicio={0}
                fechaInicio={null}
                tieneRecargo={false}
            />
            <PopUpMostrarReservadasComponent
                open={isOpenReservadas}
                onClose={() => setIsOpenReservadas(false)}
                clases={reservadas}
            />
        </div>
    );



}