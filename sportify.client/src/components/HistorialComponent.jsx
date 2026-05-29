import { useEffect, useState } from "react";
import { formatearFecha } from "../utils/FormatearFecha";
import { toast } from 'react-toastify';
import {getHistorial} from "../services/apiService";
import '../assets/styles/HistorialComponent.css';

export default function HistorialClases() {

    const [filtro, setFiltro] = useState("Todas");
    const [clases, setClases] = useState([]);
    const [claseSeleccionada, setClaseSeleccionada] = useState(null);

    let generalError = "";
    const notify = () => toast.error(`${generalError}`, {theme:"colored"});


    useEffect(() => {
        traerHistorial();
    }, [filtro]);

    const traerHistorial = async () => {
        try {
            let responseHistorial = await getHistorial(filtro);
            console.log(responseHistorial);
            if(responseHistorial.status === 200) {
                setClases(responseHistorial.data);
            } else {
                generalError = "Ocurrio un error al cargar el historial";
                notify();
            }
            
        } catch (error) {
            console.log(error.response.data.mensaje);
            if(error.response && error.response.data && error.response.data.mensaje) {
                generalError = error.response.data.mensaje;
            } else {
                generalError = "Ocurrió un error al cargar el historial";
            }
            notify();
            console.log(error);
        }
    };

    return (
        <section className="historial-container">
            <div className="historial-sin-detalle-container">

                <div className="historial-header">
                    <h2>Historial de clases</h2>

                    <select
                        value={filtro}
                        onChange={(e) => setFiltro(e.target.value)}
                        className="historial-select"
                    >
                        <option value="Todas">Todas</option>
                        <option value="Proximas">Próximas</option>
                        <option value="Canceladas">Canceladas</option>
                        <option value="Finalizadas">Finalizadas</option>
                    </select>
                </div>

                    <div className="historial-lista">
                        {
                            clases.length > 0 ? (
                                clases.map(clase => (
                                    <article
                                        key={clase.id}
                                        className="clase-fila"
                                    >
                                        <div className="clase-info">
                                            <h3>{clase.nombreActividad}</h3>

                                            <p>
                                                {formatearFecha(clase.fecha)} - {clase.hora.slice(0,5)}
                                            </p>
                                        </div>

                                        <div className="clase-actions">
                                            <span className="clase-estado">
                                                {clase.estado}
                                            </span>

                                            <button
                                                className="detalle-button"
                                                onClick={() => setClaseSeleccionada(clase)}
                                            >
                                                Ver detalle
                                            </button>
                                        </div>
                                    </article>
                                ))
                            ) : (
                                <p>No hay clases para mostrar</p>
                            )
                        }
                    </div>
            </div>
            
                {
                    claseSeleccionada && (
                        <aside className="detalle-container">
                            <div className="detalle-header">
                                <h4>Detalle de la clase</h4>

                                <button
                                    className="cerrar-button"
                                    onClick={() => setClaseSeleccionada(null)}
                                >
                                    X
                                </button>
                            </div>
                            <div className="detalle-actividad-estado">
                                <h3>{claseSeleccionada.nombreActividad}</h3>
                                <span className="clase-estado">{claseSeleccionada.estado}</span>
                            </div>

                            <div className="detalle-content">

                                <div className="detalle-fila">
                                    <span className="detalle-label">Fecha:</span>
                                    <span className="detalle-value">{formatearFecha(claseSeleccionada.fecha)}</span>
                                </div>

                                <div className="detalle-fila">
                                    <span className="detalle-label">Horario:</span>
                                    <span className="detalle-value">{claseSeleccionada.hora.slice(0,5)} hs</span>
                                </div>

                                <div className="detalle-fila">
                                    <span className="detalle-label">Precio:</span>
                                    <span className="detalle-value">{claseSeleccionada.precio}</span>
                                </div>

                                {
                                    (claseSeleccionada.pagada !== undefined && claseSeleccionada.pagada !== null) &&
                                    <div className="detalle-fila">
                                        <span className="detalle-label">Pagada:</span>
                                        <span className="detalle-value">
                                            {claseSeleccionada.pagada ? "Sí" : "No"}
                                        </span>
                                    </div>
                                }

                                {
                                    (claseSeleccionada.asistio !== undefined && claseSeleccionada.asistio !== null) &&
                                    <div className="detalle-fila">
                                        <span className="detalle-label">Asistió:</span>
                                        <span className="detalle-value">
                                            {claseSeleccionada.Asistio ? "Sí" : "No"}
                                        </span>
                                    </div>
                                }
                                
                                <div className="detalle-fila">
                                    <span className="detalle-label">Descripción</span>
                                    <span className="detalle-value">{claseSeleccionada.descripcion}</span>
                                </div>

                            </div>
                        </aside>
                    )
                }
        </section>
    );
}
