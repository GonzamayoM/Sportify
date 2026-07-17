
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer, Legend } from "recharts";
import { useEffect, useState } from "react";
import { toast } from 'react-toastify';
import { getStatsActividades } from "../../services/apiService";
import "../../assets/styles/StatsActividadesComponent.css";

export default function StatsActividadesComponent() {

    const [actividades, setActividades] = useState([]);
    const [filtroActividades, setFiltroActividades] = useState("Yoga");
    const [fechaDesde, setFechaDesde] = useState("");
    const [fechaHasta, setFechaHasta] = useState("");
    const [buscado, setBuscado] = useState(false);

    // Bloquear fechas futuras
    const hoy = new Date().toISOString().split("T")[0];
    let generalError = "";
    const notify = () => toast.error(`${generalError}`, {theme:"colored"});

    const getActividades = async () => {
        if (!fechaDesde || !fechaHasta) {
            generalError = "Debe seleccionar ambas fechas.";
            notify();
            return;
        }

        try {
            const response = await getStatsActividades(fechaDesde, fechaHasta, filtroActividades);
            
            if (response.status === 200) {
                setActividades(response.data);
                setBuscado(true);
                console.log(response);
            } else {
                console.log(response);
                generalError = "Ocurrio un error al cargar las estadisticas de la actividad.";
                notify();
            }
        } catch (error) {
            if(error.response && error.response.data && error.response.data.mensaje) {
                generalError = error.response.data.mensaje;
            } else {
                generalError = "Ocurrió un error al cargar las estadisticas de la actividad";
            }
            notify();
            console.log(error);
        }
    }

    return(

        <div className="grafico">
            <h2 className="titulo-stat">Usuarios en Actividades</h2>
            <p className="p-stat">Estadisticas de edades y generos de usuarios</p>
            <div className="filtro-container">
                <select
                    value={filtroActividades}
                    onChange={(e) => setFiltroActividades(e.target.value)}
                    className="actividades-select"
                >
                    <option value="Yoga">Yoga</option>
                    <option value="Pilates">Pilates</option>
                    <option value="Funcional">Funcional</option>
                </select>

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

                <button className="mostrar-button" disabled={!fechaDesde || !fechaHasta} onClick={getActividades}>Mostrar</button>
            </div>
            
            {buscado && actividades.every(
                a => a.hombres === 0 && a.mujeres === 0 && a.otros === 0
            ) && (
                <div className="no-stats-message">
                    <p>No hay datos de actividades en el rango de fechas seleccionado.</p>
                </div>
            )}

            {buscado && !actividades.every(
                a => a.hombres === 0 && a.mujeres === 0 && a.otros === 0
            ) && (
                <div className="actividades-chart-container">
                    <ResponsiveContainer width="100%" height="100%">
                        <BarChart data={actividades}>

                            <CartesianGrid strokeDasharray="3 3" />

                            <XAxis dataKey="rangoEdad" />

                            <YAxis />

                            <Tooltip />

                            <Legend />

                            <Bar dataKey="hombres" stackId="a" fill="#4CAF50" />

                            <Bar dataKey="mujeres" stackId="a" fill="#2196F3" />

                            <Bar dataKey="otros" stackId="a" fill="#FF9800" />

                        </BarChart>
                    </ResponsiveContainer>
                </div>
                



            )}
            
        </div>
        
    )
}