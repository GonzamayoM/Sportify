import { useEffect, useState } from "react";
import { LineChart, Line, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer } from "recharts";
import { toast } from 'react-toastify';
import { getStatsGanancias } from "../../services/apiService";
import { formatearFecha } from "../../utils/FormatearFecha";


//poner un boll para que muestre el mensaje si no hay estadisticas en lugar del grafico

export default function StatsGananciasComponent() {

    const[ganancias, setGanancias] = useState([]);
    const [fechaDesde, setFechaDesde] = useState("");
    const [fechaHasta, setFechaHasta] = useState("");
    const [buscado, setBuscado] = useState(false);

    // Bloquear fechas futuras
    const hoy = new Date().toISOString().split("T")[0];

    let generalError = "";
    const notify = () => toast.error(`${generalError}`, {theme:"colored"});
    
    
    const getGanancias = async() => {
    
        try {
            // Requests
            let responseGanancias = await getStatsGanancias(fechaDesde, fechaHasta);

            if( responseGanancias.status === 200) {
                const datos = responseGanancias.data.map(g => ({
                    ...g,
                    fecha: formatearFecha(g.fecha)
                }));
                setGanancias(datos);
                setBuscado(true);
                console.log(datos);
            } else {
                console.log(responseGanancias);
                generalError = "Ocurrio un error al cargar las ganancias.";
                notify();
            }
                
    
        } catch (error) {
            if(error.response && error.response.data && error.response.data.mensaje) {
                generalError = error.response.data.mensaje;
            } else {
                generalError = "Ocurrió un error al cargar las ganancias.";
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
        getGanancias();
    }

    return (
        <div className="grafico">
            <h2 className="titulo-stat">Ganancias</h2>
            <p className="p-stat">Estadisticas de ganancias por dia</p>
            <div className="filtro-container">
                <div className="fecha-container">
                    <label>Desde</label>
                    <input
                        type="date"
                        value={fechaDesde}
                        max={fechaHasta || hoy}
                        onKeyDown={(e) => e.preventDefault()}
                        onChange={(e) => setFechaDesde(e.target.value)}
                    />
                </div>

                <div className="fecha-container">
                    <label>Hasta</label>
                    <input
                        type="date"
                        value={fechaHasta}
                        min={fechaDesde}
                        max={hoy}
                        onKeyDown={(e) => e.preventDefault()}
                        onChange={(e) => setFechaHasta(e.target.value)}
                    />
                </div>

                <button className="mostrar-button" onClick={mostrarEstadisticas}>
                    Mostrar
                </button>
            </div>
            

            {buscado && ganancias.length === 0 && (
                <div className="no-stats-message">
                    <p>No hay ganancias registradas en el rango de fechas seleccionado.</p>
                </div>
            )}
            {buscado && ganancias.length > 0 && (

                <div className="actividades-chart-container">
                    <ResponsiveContainer width="100%" height={350}>
                        <LineChart data={ganancias}>
                            <CartesianGrid strokeDasharray="3 3" />

                            <XAxis dataKey="fecha" interval="preserveStartEnd"/>

                            <YAxis />

                            <Tooltip />

                            <Line
                                type="monotone"
                                dataKey="ganancia"
                            />
                        </LineChart>
                    </ResponsiveContainer>
                </div>
                
            )}
            
        </div>
    )
}