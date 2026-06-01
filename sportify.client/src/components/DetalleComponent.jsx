import React, { useState, useEffect } from 'react';
import {useNavigate} from 'react-router-dom';
import { getClaseReal, getProfesores, agregarEspera, reservarTurno, reservarMembresia, getClasesReales } from "@/services/apiService.jsx";
import "../assets/styles/DetalleComponent.css";
import PopupComponent from "../components/PopupComponent";
export default function CartelDetalle({ claseId, onClose }) {
    const [clase, setClase] = useState(null);
    const [profe, setProfe] = useState(null);
    const [cargando, setCargando] = useState(true);
    const [mensaje,setMensaje] = useState();
    const [isOpen, setIsOpen] = useState(false);
    const [clasesreales,setClasesReales]=useState([]);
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
                const profeEncontrado = listaProfes.find(p => p.id === clase.usuarioId);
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
        try{
            await reservarTurno(clase.id);
            setIsOpen(true);
            <PopupComponent 
            open={isOpen} 
            onClose={()=>setIsOpen(false)} 
            monto={clase.precio}
            operacion={2}
            selectedIds={clase.id} // la id o las ids de las clases que se van a reservar (id de clase real)
            pagoTodo={1}>
          </PopupComponent>
        }
        catch(error){
            setMensaje("No se pudo reservar la clase : ",error.message);
            setMostrarmen(true);
            return;
        }
    }
    const handleLista = async () => {
        try{
            await agregarEspera(clase.id);
            setMensaje('Se agrega a la lista de espera');
            setMostrarmen(true);
             setTimeout(() => {
                onClose; 
            }, 2000);
        }
        catch(error){
            setMensaje("No se pudo entrar en la lista de espera : ",error.message);
            setMostrarmen(true);
            return;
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
    const handleMembresia = async () => {
        cargarClases();
        try{
            await reservarMembresia();
             setIsOpen(true);
            <PopupComponent 
            open={isOpen} 
            onClose={()=>setIsOpen(false)} 
            monto={clase.precio}
            operacion={2}
            selectedIds={clasesreales} // la id o las ids de las clases que se van a reservar (id de clase real)
            pagoTodo={1}>
          </PopupComponent>
        }
        catch(error){
            setMensaje("Error al cargar la membresia");
            setMostrarmen(true);
            return;
        }
    }

    if (cargando) {
        return (
            <div className="cartel-fondo">
                <div className="cartel-detalle"><span>Cargando detalles...</span></div>
            </div>
        );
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
                { clase.cupo === clase.inscriptos? (
                   <button className='boton-espera' onClick={() => handleLista()}>Entrar Lista De Espera</button>
                )
                :
                ( <button className='boton-reservar' onClick={() => handleReservar()}>Reservar Turno</button>)
                }
                <button className='boton-reservar-membresia' onClick={() =>handleMembresia()}>Reservar Membresia</button>
            </div>
            {isOpen && (
                <PopupComponent 
                    open={isOpen} 
                    onClose={() => setIsOpen(false)} 
                    monto={clase.precio}
                    operacion={2}
                    selectedIds={clasesreales.length > 0 ? clasesreales : clase.id} 
                    pagoTodo={1} 
                />
            )}
        </div>
    );
}