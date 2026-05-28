import React, { useState, useEffect } from 'react';
import { getClaseReal, getProfesores } from "@/services/apiService.jsx";

export default function CartelDetalle({ claseId, onClose }) {
    const [clase, setClase] = useState(null);
    const [profe, setProfe] = useState(null);
    const [cargando, setCargando] = useState(true);

    useEffect(() => {
        const cargarDatosDelCartel = async () => {
            try {
                setCargando(true);
                
                const data = await getClaseReal(claseId);
                setClase(data);

                if (clase) {
                    const listaProfes = await getProfesores();
                    const profeEncontrado = listaProfes.find(p => p.id === claseEncontrada.usuarioId);
                    setProfe(profeEncontrado);
                }
            } catch (error) {
                console.error("Error al cargar los detalles del cartel");
            } finally {
                setCargando(false);
            }
        };

        if (claseId) {
            cargarDatosDelCartel();
        }
    }, [claseId]);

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
            <div className="cartel-detalle">
                <span>descripcion : {clase.descripcion}</span>
                <span>precio : {clase.precio}</span>
                <span>profesor : {profe ? profe.nombre + " " + profe.apellido : "No asignado"}</span>
                <span>cupo maximo : {clase.cupos} </span>
                <span>cupos libres: {clase.cupos - clase.inscritos}</span>
                <div className="cartel-atras">
                    <button className="atras" onClick={onClose}>
                        ATRAS
                    </button>
                </div>
            </div>
        </div>
    );
}