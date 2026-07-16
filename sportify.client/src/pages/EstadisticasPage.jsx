import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom"
import { toast } from 'react-toastify';
import StatsUsuariosComponent from "../components/EstadisticasComponents/StatsUsuariosComponent";
import StatsGananciasComponent from "../components/EstadisticasComponents/StatsGananciasComponent";
import StatsActividadesComponent from "../components/EstadisticasComponents/StatsActividadesComponent";
import StatsAsistenciaComponent from "../components/EstadisticasComponents/StatsAsistenciaComponent";
import "../assets/styles/EstadisticasPage.css";
export default function EstadisticasPage() {

    const [sec, setSec] = useState("Ganancias");

    return (
        <div className="estadisticas-page">
            <h1 className="estadisticas-titulo">Estadisticas</h1>
            <div className="estadisticas-header">
                <button
                    className={sec === "Ganancias" ? "active" : ""}
                    onClick={() => setSec("Ganancias")}
                >
                    Ganancias
                </button>
                <button
                    className={sec === "Nuevas Membresias" ? "active" : ""}
                    onClick={() => setSec("Nuevas Membresias")}
                >
                    Nuevas Membresias
                </button>
                <button
                    className={sec === "Usuarios en Actividades" ? "active" : ""}
                    onClick={() => setSec("Usuarios en Actividades")}
                >
                    Usuarios en Actividades
                </button>
                <button
                    className={sec === "Asistencias en Actividades" ? "active" : ""}
                    onClick={() => setSec("Asistencias en Actividades")}
                >
                    Asistencia en Actividades
                </button>
            </div>
            {sec === "Ganancias" && (
                <div className="estadisticas-container">
                    <StatsGananciasComponent/>
                </div>
            )}
            {sec === "Nuevas Membresias" && (
                <div className="estadisticas-container">
                    <StatsUsuariosComponent/>
                </div>
            )}
            {sec === "Usuarios en Actividades" && (
                <div className="estadisticas-container">
                    <StatsActividadesComponent/>
                </div>
            )}
            {sec === "Asistencias en Actividades" && (
                <div className="estadisticas-container">
                    <StatsAsistenciaComponent/>
                </div>
            )}
        </div>
    );
}