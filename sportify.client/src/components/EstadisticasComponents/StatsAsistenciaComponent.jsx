
import { useEffect, useState } from "react";
import { PieChart, Pie, Cell, Tooltip, ResponsiveContainer } from "recharts";
import { toast } from 'react-toastify';
import { getStatsAsistencia } from "../../services/apiService";
import { formatearFecha } from "../../utils/FormatearFecha";

import "../../assets/styles/StatsAsistenciaComponent.css";

export default function StatsAsistenciaComponent() {
    
    const[asistencias, setAsistencias] = useState([]);
    const [fechaDesde, setFechaDesde] = useState("");
    const [fechaHasta, setFechaHasta] = useState("");
    const [buscado, setBuscado] = useState(false);
    
    // Bloquear fechas futuras
    const hoy = new Date().toISOString().split("T")[0];
    let generalError = "";
    const notify = () => toast.error(`${generalError}`, {theme:"colored"});

    const CustomTooltip = ({ active, payload }) => {

        if (!active || !payload || !payload.length)
            return null;

        const dato = payload[0];

        const total = dato.payload.total;

        const porcentaje = (dato.value * 100 / total).toFixed(1);

        return (
            <div className="tooltip-asistencias">

                <p>{dato.name}</p>

                <p>{dato.value}</p>

                <p>{porcentaje}%</p>

            </div>
        );
    };

    const getAsistencias = async() => {
    
        try {
            // Requests
            let responseAsistencias = await getStatsAsistencia(fechaDesde, fechaHasta);

            if( responseAsistencias.status === 200) {
                setAsistencias(responseAsistencias.data);
                setBuscado(true);
                console.log(responseAsistencias.data);
            } else {
                console.log(responseAsistencias);
                generalError = "Ocurrio un error al cargar las asistencias y cancelaciones.";
                notify();
            }
                
    
        } catch (error) {
            if(error.response && error.response.data && error.response.data.mensaje) {
                generalError = error.response.data.mensaje;
            } else {
                generalError = "Ocurrió un error al cargar las asistencias y cancelaciones.";
            }
            notify();
            console.log(error);
        }
    }

    const mostrarEstadisticasAsistencia = async () => {

        if (!fechaDesde || !fechaHasta) {
            generalError = "Debe seleccionar ambas fechas.";
            notify();
            return;
        }

        if (fechaDesde > fechaHasta) {
            generalError = "La fecha desde no puede ser mayor que la fecha hasta.";
            notify();
            return;
        }
        getAsistencias();
    }

    return (
        <div className="grafico-asistencias">
            <h2 className="titulo-stat">Asistencias y Cancelaciones</h2>
            <p className="p-stat">Estadisticas de Asistencias y Cancelaciones en actividades</p>
            <div className="filtro-container">
                <div className="fecha-container">
                    <label>Fecha de inicio</label>
                    <input
                        type="date"
                        value={fechaDesde}
                        max={fechaHasta || hoy}
                        onKeyDown={(e) => e.preventDefault()}
                        onChange={(e) => setFechaDesde(e.target.value)}
                    />
                </div>

                <div className="fecha-container">
                    <label>Fecha de fin</label>
                    <input
                        type="date"
                        value={fechaHasta}
                        min={fechaDesde}
                        max={hoy}
                        onKeyDown={(e) => e.preventDefault()}
                        onChange={(e) => setFechaHasta(e.target.value)}
                    />
                </div>

                <button className="mostrar-button" disabled={!fechaDesde || !fechaHasta} onClick={mostrarEstadisticasAsistencia}>Mostrar</button>
            </div>
            
            
            {buscado && asistencias.length === 0 && (
                <div className="no-stats-message-asistencias">
                    <p>No hay datos de asistencias y cancelaciones en el rango de fechas seleccionado.</p>
                </div>
            )}
            {buscado && asistencias.length > 0 && (
                <div className="estadisticas-asistencias">

                    {asistencias.map((actividad) => {

                        const total = actividad.asistencias + actividad.cancelaciones;

                        const data = [
                            {
                                name: "Asistencias",
                                value: actividad.asistencias,
                                total
                            },
                            {
                                name: "Cancelaciones",
                                value: actividad.cancelaciones,
                                total
                            }
                        ];

                        return (
                            actividad.asistencias === 0 && actividad.cancelaciones === 0 ? (
                                <div className="no-stats-message-asistencias" key={actividad.actividad}>
                                    <h3>{actividad.actividad}</h3>
                                    <p>No hay datos de asistencias y cancelaciones en el rango de fechas seleccionado.</p>
                                </div>
                            ) : (
                            <div className="actividad-card" key={actividad.actividad}>

                                <ResponsiveContainer className="recharts-responsive-container-asistencias" width="100%" height={250}>
                                    <PieChart>

                                        <Pie
                                            data={data}
                                            dataKey="value"
                                            nameKey="name"
                                            outerRadius={80}
                                            innerRadius={45}
                                            label={false}
                                        >
                                            <Cell fill="#4CAF50" />
                                            <Cell fill="#F44336" />
                                        </Pie>

                                        <Tooltip content={CustomTooltip}/>
                                        
                                    </PieChart>
                                </ResponsiveContainer>

                                <h3 className="asistencia-stat-titulo">{actividad.actividad}</h3>

                                <p className="asistencia-stat-descripcion">{actividad.cantidadClases} clases realizadas</p>

                            </div>
                            )
                        );
                    })}

                </div>
            )}
            
        </div>
    )
}