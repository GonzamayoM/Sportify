import { useEffect, useState } from "react";
import { crearResenia } from "../services/apiService";
import { useParams, useNavigate } from "react-router-dom";
import "../assets/styles/CajaReseniaMostrar.css";

function CajaResenia({reseniaCompleta}) {
    const {nombreUsuario, apellidoUsuario, comentario, puntaje, fecha, } = reseniaCompleta;
    
    return (
        <div className="caja-resenia">
            <div className="resenia-header">
                <span className="fecha-resenia">{new Date(fecha).toLocaleDateString()}</span>
                <span className="resenia-usuario">{nombreUsuario} {apellidoUsuario}</span>
            </div>
            <div className="resenia-puntaje">
                {[1,2,3,4,5].map((num) => (
                    <span key={num} className={num <= puntaje ? "estrella llena" : "estrella vacia"}>
                        ★
                    </span>
                ))}
            </div>

            <p className="resenia-comentario">{comentario}</p>
        </div>
    );
}

export default CajaResenia;