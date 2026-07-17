import React, { useRef, useState, useEffect } from 'react';
import {useNavigate} from 'react-router-dom';
import {getResenias, tieneCupon, hasMembresiaVigente, getClaseReal, getProfesores, agregarEspera, reservarTurno, getClasesReales, reservarTurnoCupon} from "@/services/apiService.jsx";
import {hasCuposMembresia, getPrecioMembresia, iniciarReservaMembresia, getHasRecargo } from "@/services/apiService.jsx";
import "../assets/styles/DetalleComponent.css";
import PopupComponent from "../components/PopupComponent";
import PopUpCuponComponent from "../components/PopUpCuponComponent.jsx";
import CajaReseniaComponente from "@/components/CajaReseniaComponente.jsx";
import { getClasesRealesMesAct } from '../services/apiService.jsx';
import EstasSeguroComponent from "../components/EstasSeguroComponent.jsx";
import {toast, Zoom} from 'react-toastify';

export default function CartelDetalle({ claseId, onClose, onRefresh, isAnotado }) {
    const [clase, setClase] = useState(null);
    const [profe, setProfe] = useState(null);
    const [cargando, setCargando] = useState(true);
    const [mensaje,setMensaje] = useState();
    const [isOpen, setIsOpen] = useState(false);
    const [clasesreales,setClasesReales]=useState([]);
    const [hasCupon, setHasCupon] = useState(false);
    const [hasMembresia, setHasMembresia] = useState(false);
    const [estasSeguro, setEstasSeguro] = useState(false);
    const [showRes, setShowRes] = useState(false);
    const [recargo, setRecargo] = useState(false);
    const [resenias, setResenias] = useState([]);
    const [semanaInicio, setSemanaInicio] = useState(0);

    const precioMembresia = useRef(0);
    const clasesrealesMesAct=useRef([]);
    // lo podria haacer mejor, pero... -gonza ??? -angel
    const operacion = useRef(-1);
    
    const navigate=useNavigate();
    
    const [mostrarmen, setMostrarmen] = useState(false);
    
    // Informacion del cartel y verificacion de si tiene cupon
    useEffect(() => {
        const cargarDatosDelCartel = async () => {
            try {
                setCargando(true);

                let cup = await tieneCupon();
                setHasCupon(cup.data);
                
                const data = await getClaseReal(claseId);
                setClase(data);
                
                let mem = await hasMembresiaVigente(data.claseCronogramaId);
                setHasMembresia(mem.data);
                
            } catch (error) {
                console.error("Error al cargar los detalles del cartel");
            } finally {
                setCargando(false);
            }
        };
        
        cargarDatosDelCartel();
    }, []);
    
    // Profesor
    useEffect(() => {
        async function profesores() {
            try {
                const listaProfes = await getProfesores();
                const profeEncontrado = listaProfes.find(p => p.id === clase?.usuarioId);
                setProfe(profeEncontrado);
            } catch (error) {
                console.error("Error al cargar los detalles del cartel");
            } finally {
                setCargando(false);
            }
        }
        
        profesores();
    }, [clase])
    
    // Funcion cuando se efectua la compra
    const handleReservar = async () =>{
        await reservarTurno(clase.id);
    }
    
    // Funcion cuando se efectua el ingreso a la lista de espera
    const handleLista = async () => {
        try{
            await agregarEspera(clase.id);
            onRefresh();
            setMensaje('Se agrega a la lista de espera');
            setMostrarmen(true);
             setTimeout(() => {
                onClose(); 
            }, 2000);
        }
        catch(error){
            console.log(error.response.data);
            setMensaje("No se pudo entrar en la lista de espera : " + error.response.data);
            setMostrarmen(true);
        }
    }
    
    const cargarClases= async () => {
        try{
            const datos= await getClasesReales(clase.claseCronogramaId);
            setClasesReales(datos);
        }
        catch(error){
            setMensaje("Error al cargar las clases");
            setMostrarmen(true);
            return;
        }
    }
    const cargarClasesMesAct= async () => {
        try{
            const params = new URLSearchParams();
            params.append("idClaseCrono", clase.claseCronogramaId);
            params.append("fechaClaseInicial", clase.fecha);
            params.append("semanaInicial", semanaInicio)
            const response = await getClasesRealesMesAct(params);

            return response.data;
        }
        catch(error){
            setMensaje("Error al cargar las clases");
            setMostrarmen(true);
            return;
        }
    }
    const handleReservaMembresia = async () => {
        console.log("trolaso");
        await iniciarReservaMembresia(clasesrealesMesAct.current);
    } 

    const handleMembresia = async () => {
        try{
            // obtengo la semana de inicio
            const params = new URLSearchParams();
            params.append("nombreActividad", clase.nombreActividad);
            params.append("fechaClaseInicial", clase.fecha);

            const responseWeek = await hasCuposMembresia(params);
            console.log(responseWeek.data);
            setSemanaInicio(responseWeek.data);
            console.log("semanaInicio: " + responseWeek.data);

            // obtengo las clases del mes de la clase de inicio
            clasesrealesMesAct.current = await cargarClasesMesAct();

            // obtengo el precio
            const params2 = new URLSearchParams();
            clasesrealesMesAct.current.forEach(id => params2.append("idClasesReales", id));
            params2.append("fechaClaseInicial", clase.fecha);
            params2.append("semanaInicial", responseWeek.data);

            const responsePrice = await getPrecioMembresia(params2);
            console.log(responsePrice.data);
            precioMembresia.current = responsePrice.data;
        
            setRecargo(await getRecargo());

            operacion.current = 5; // 5 = pago de membresia

            setIsOpen(true);
        }
        catch(error){
            setMensaje(error.response.data.message);
            setMostrarmen(true);
        }
    }

    if (cargando) {
        return (
            <div className="cartel-fondo">
                <div className="cartel-detalle"><span>Cargando detalles...</span></div>
            </div>
        );
    }
    
    // Metodo utilizado cuando se paga una clase completa con el boton "Reservar Turno Con Cupon"  
    async function pagarCupon() {
        try{
            await reservarTurnoCupon(claseId);
            window.document.location.reload();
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
    }

    const getRecargo = async () => {
            try {
                const response = await getHasRecargo();
                return response.data;
            }catch (error){
                console.error("Error al obtener el recargo:", error);
                return 0;
            }
    };
    
    // Funcion que presionamos el boton de reservar
    async function handleBotonReservar(op){
        try{
            
            // Esto se deja como respaldo de que obtenga un cupon cuando ya abrio el menu de detalle 
            let cupon = await tieneCupon();
            setHasCupon(cupon.data);

            setRecargo(await getRecargo());
            
            operacion.current = op;
            setIsOpen(true);
        }
        catch(error){
            console.log(error.response.data);
            setMensaje("Hubo un problema al recuperar tu cupón: " + error.response.data);
            setMostrarmen(true);
        }
    }
    
    // Funcion llamada para cargar las reseñas de la calse
    async function handleResenias(){
        try {
            let res = await getResenias(clase.claseCronogramaId);
            setResenias(res.data);
            setShowRes(true);
        }
        catch (error) {
            console.log(error.response.data);
            setMensaje("Hubo un problema al cargar las reseñas: " + error.response.data);
            setMostrarmen(true);
        }
    }
    
    if (!clase) return null;

    return (
        <div className="cartel-fondo">
            {mostrarmen &&( <div className='mensaje'>
                    <strong>{mensaje}</strong>
                </div>)}
            <div className="cartel-detalle">
                <span>descripcion : {clase.descripcion}</span>
                <span>precio : {clase.precio}</span>
                <span>profesor : {profe ? profe.nombre + " " + profe.apellido : "No asignado"}</span>
                <span>cupo maximo : {clase.cupo} </span>
                <span>cupos libres: {clase.cupo - clase.inscriptos}</span>
                {   !isAnotado &&
                     (clase.cupo === clase.inscriptos? (
                                <button className='boton-espera' onClick={() => 
                                    setEstasSeguro({
                                        advertencia: "¿Estas seguro de entrar a la lista de espera?",
                                        confirmar: "Si, entrar",
                                        onConfirmar: (() => {
                                            handleLista();
                                            setEstasSeguro(false);
                                        })
                                    })
                                }>Ingresar a la Lista de Espera</button>
                            )
                            :
                            (hasCupon ?
                                <button className='boton-reservar' onClick={() => setEstasSeguro({
                                    advertencia: "¿Estas seguro de utilizar el cupon?",
                                    confirmar: "Si, utilizar",
                                    onConfirmar: (() => pagarCupon())
                                })}>Reservar Turno Completo con Cupon</button>
                                :
                            <>
                                <button className='boton-reservar' onClick={() => handleBotonReservar(2)}>Señar Turno</button>
                                <button className='boton-reservar' onClick={() => handleBotonReservar(3)}>Reservar Turno Completo</button>
                            </>)
                    )
                }
                {!hasMembresia && <button className='boton-reservar-membresia' onClick={() => handleMembresia()}>Comprar Membresia</button>}

                <div className="cartel-atras">
                    <button className="atras" onClick={onClose}>
                        Atras
                    </button>
                    <button className="atras" onClick={showRes ? () => setShowRes(false) : () => handleResenias()}>
                        {showRes ? "Cerrar Reseñas" : "Ver Reseñas"}
                    </button>
                </div>
                
            </div>
            {!isOpen && showRes && (
                <div className={"resenia-container"}>
                    {resenias.length === 0 ? (<span className={"resenia-vacias-span"}>¡No hay reseñas para esta clase!</span>) : (
                        
                        <ul className={"resenia-lista"}>
                            {
                                resenias.map((resenia) => (
                                    <li className={"resenia-lista-item"}>
                                        <CajaReseniaComponente key={resenia.id} reseniaCompleta={resenia}/>
                                    </li>
                                ))
                            }
                        </ul>
                        )}
                </div>
            )}
            {isOpen && hasCupon ? (
                <PopUpCuponComponent
                    open={isOpen}
                    onClose={() => setIsOpen(false)}
                    id = {claseId}
                />
            ): (
                <PopupComponent
                    open={isOpen}
                    onClose={() => setIsOpen(false)}
                    onPay={operacion.current === 5 ? ()=>handleReservaMembresia() : () => handleReservar()}
                    monto={operacion.current === 5 ? precioMembresia.current : (operacion.current === 2 ? clase.precio/2 : clase.precio)}
                    operacion={operacion.current}
                    selectedIds={operacion.current === 5 ? clasesrealesMesAct.current : (clasesreales.length > 0 ? clasesreales : [clase.id])}
                    pagoTodo={1}
                    semanaInicio={operacion.current === 5 ? semanaInicio : 0}
                    fechaInicio={operacion.current === 5 ? clase.fecha : 0}
                    tieneRecargo={recargo}
                />
            )}
            {
                estasSeguro && (<EstasSeguroComponent 
                    advertencia={estasSeguro.advertencia} 
                    onCancelar={() =>setEstasSeguro(false)} 
                    confirmar={estasSeguro.confirmar} 
                    onConfirmar={() => estasSeguro.onConfirmar()}
                />)
            }
        </div>
    );
}