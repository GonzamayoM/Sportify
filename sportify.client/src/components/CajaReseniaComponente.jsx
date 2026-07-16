import { useEffect, useState } from "react";
import { crearResenia } from "../services/apiService";
import { useParams, useNavigate } from "react-router-dom";
import "../assets/styles/CajaReseniaMostrar.css";

function CajaResenia({reseniaCompleta}) {
    const {puntuacion, comentario, nombre, apellido} = reseniaCompleta;

    return (
        <div className="caja-resenia">
            <div className="resenia-header">
                <span className="resenia-usuario">{nombre} {apellido}</span>
            </div>
            <div className="resenia-puntaje">
                {[1,2,3,4,5].map((num) => (
                    <span key={num} className={n <= puntuacion ? "estrella llena" : "estrella vacia"}>
                        ★
                    </span>
                ))}
            </div>

            <p className="resenia-comentario">{comentario}</p>
        </div>
    );
}

export default CajaResenia;