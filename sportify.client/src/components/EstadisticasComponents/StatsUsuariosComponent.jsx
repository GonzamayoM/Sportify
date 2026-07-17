
import { useEffect, useState } from "react";
import { LineChart, Line, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer } from "recharts";
import { toast } from 'react-toastify';
import { getStatsMembresias } from "../../services/apiService";
import { formatearFecha } from "../../utils/FormatearFecha";

export default function StatsUsuariosComponent() {
    
    const[membresias, setMembresias] = useState([]);
    const [fechaDesde, setFechaDesde] = useState("");
    const [fechaHasta, setFechaHasta] = useState("");
    const [buscado, setBuscado] = useState(false);
    
    // Bloquear fechas futuras
    const hoy = new Date().toISOString().split("T")[0];
    let generalError = "";
    const notify = () => toast.error(`${generalError}`, {theme:"colored"});

    const getMembresias = async() => {
    
        try {
            // Requests
            let responseMembresias = await getStatsMembresias(fechaDesde, fechaHasta);

            if( responseMembresias.status === 200) {
                const datos = responseMembresias.data.map(m => ({
                    ...m,
                    fecha: formatearFecha(m.fecha)
                }));
                setMembresias(datos);
                setBuscado(true);
                console.log(datos);
            } else {
                console.log(responseMembresias);
                generalError = "Ocurrio un error al cargar las membresias.";
                notify();
            }
                
    
        } catch (error) {
            if(error.response && error.response.data && error.response.data.mensaje) {
                generalError = error.response.data.mensaje;
            } else {
                generalError = "Ocurrió un error al cargar las membresias.";
            }
            notify();
            console.log(error);
        }
    }

    const mostrarEstadisticas = async () => {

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
        getMembresias();
    }

    return (
        <div className="grafico">
            <h2 className="titulo-stat">Nuevas Membresías</h2>
            <p className="p-stat">Estadisticas de cantidad de Nuevas Membresias Adquiridas</p>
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

                <button className="mostrar-button" disabled={!fechaDesde || !fechaHasta} onClick={mostrarEstadisticas}>Mostrar</button>
            </div>

            
            
            {buscado && membresias.length === 0 && (
                <div className="no-stats-message">
                    <p>No hay membresias nuevas registradas en el rango de fechas seleccionado.</p>
                </div>
            )}
            {buscado && membresias.length > 0 && (
                <div className="actividades-chart-container"> 
                    <ResponsiveContainer width="100%" height={350}>
                        <LineChart data={membresias}>
                            <CartesianGrid strokeDasharray="3 3" />

                            <XAxis dataKey="fecha" interval="preserveStartEnd"/>

                            <YAxis />

                            <Tooltip />

                            <Line
                                type="monotone"
                                dataKey="cantidad"
                            />
                        </LineChart>
                    </ResponsiveContainer>
                </div>
                
            )}
            
        </div>
    )
}