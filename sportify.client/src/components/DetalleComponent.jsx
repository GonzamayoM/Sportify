import React, { useState, useEffect } from 'react';
import {useNavigate} from 'react-router-dom';
import { tieneCupon, getClaseReal, getClaseRealMesAct, getProfesores, agregarEspera, reservarTurno, iniciarReservaMembresia, getClasesReales } from "@/services/apiService.jsx";
import "../assets/styles/DetalleComponent.css";
import PopupComponent from "../components/PopupComponent";
import PopUpCuponComponent from "../components/PopUpCuponComponent.jsx";
import { getClasesRealesMesAct } from '../services/apiService.jsx';

export default function CartelDetalle({ claseId, onClose, onRefresh, isAnotado }) {
    const [clase, setClase] = useState(null);
    const [profe, setProfe] = useState(null);
    const [cargando, setCargando] = useState(true);
    const [mensaje,setMensaje] = useState();
    const [isOpen, setIsOpen] = useState(false);
    const [clasesreales,setClasesReales]=useState([]);
    const [clasesrealesMesAct,setClasesRealesMesAct]=useState([]);
    const [hasCupon, setHasCupon] = useState(false);
    
    const navigate=useNavigate();
    
    const [mostrarmen, setMostrarmen] = useState(false);
    
    useEffect(() => {
        const cargarDatosDelCartel = async () => {
            try {
                setCargando(true);

                const data = await getClaseReal(claseId);
                setClase(data);
                
            } catch (error) {
                console.error("Error al cargar los detalles del cartel");
            } finally {
                setCargando(false);
            }
        };
        
        cargarDatosDelCartel();
    }, []);
    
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
    const handleReservar = async () =>{
        await reservarTurno(clase.id);
    }
    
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
            const response = await getClasesRealesMesAct(params);
            setClasesRealesMesAct(response.data);
        }
        catch(error){
            setMensaje("Error al cargar las clases");
            setMostrarmen(true);
            return;
        }
    }
    const handleMembresia = async () => {
        cargarClasesMesAct();
        try{
            await iniciarReservaMembresiaMembresia(clasesrealesMesAct, clase.fecha);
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
    
    async function handleBoton(){
        try{
            let cupon = await tieneCupon();
            setHasCupon(cupon.data)
            setIsOpen(true)
        }
        catch(error){
            console.log(error.response.data);
            setMensaje("Hubo un problema al recuperar tu cupón: " + error.response.data);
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
                <div className="cartel-atras">
                    <button className="atras" onClick={onClose}>
                        ATRAS
                    </button>
                </div>
                {   !isAnotado &&
                     (clase.cupo === clase.inscriptos? (
                                <button className='boton-espera' onClick={() => handleLista()}>Entrar Lista De Espera</button>
                            )
                            :
                            ( <>
                                <button className='boton-reservar' onClick={() => handleBoton()}>Reservar Turno</button>
                                <button className='boton-reservar-membresia' onClick={() => handleMembresia()}>Reservar Membresia</button>
                            </>)
                    )
                }
            </div>
            {isOpen && hasCupon ? (
                <PopUpCuponComponent
                    open={isOpen}
                    onClose={() => setIsOpen(false)}
                    id = {claseId}
                />
            ):
            (
                <PopupComponent
                    open={isOpen}
                    onClose={() => setIsOpen(false)}
                    onPay={() => handleReservar()}
                    monto={clase.precio/2}
                    operacion={2}
                    selectedIds={clasesreales.length > 0 ? clasesreales : [clase.id]}
                    pagoTodo={1}
                />
            )
            }
        </div>
    );
}