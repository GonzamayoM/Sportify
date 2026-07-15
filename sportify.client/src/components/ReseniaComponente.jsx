import { useEffect, useState } from "react";
import { crearResenia } from "../services/apiService";
import { useParams, useNavigate } from "react-router-dom";

import "../assets/styles/CajaResenia.css";

export default function CajaResenia() {
    const [comentario, setComentario] = useState("");
    const [puntaje, setPuntaje] = useState(-1);
    const [hoverPuntaje, setHoverPuntaje] = useState(0);
    const [errorMsg, setErrorMsg] = useState("");
    const [enviando, setEnviando] = useState(false);

    const { claseId } = useParams();
    const idClaseCronograma = Number(claseId);

    const navigate = useNavigate();

    const handleCancelar =() => {
        setComentario("");
        setPuntaje(-1);
        setErrorMsg("");
        navigate(`/cronograma`);
    }

    const handleCerrarExito = () => {
        setEnviando(false);
        navigate(`/cronograma`);
    }

    const handleSubmit = async (e) => {
        e.preventDefault();

        if (puntaje < 0) {
            setErrorMsg("Por favor, selecciona un puntaje.");
            return;
        }

        try {
            await crearResenia({ comentario, puntaje, idClaseCronograma });
            setComentario("");
            setPuntaje(-1);
            setEnviando(true);
        } catch (error) {
            setErrorMsg(error.response?.data || 'Error al reseñar.');
        }
    }

    if (enviando) {
        return (
            <div className="caja-resenia">
                <button className="cerrar" onClick={handleCerrarExito} aria-label="Cerrar">x</button>
                <h3>Reseña enviada con éxito</h3>
                <p>Gracias por compartir tu opinión.</p>
            </div>
        )
    }



    return (
        <div className="caja-resenia">
            <h3>Deja tu reseña</h3>
            <form onSubmit={handleSubmit}>
                <textarea
                    value={comentario}
                    onChange={(e) => setComentario(e.target.value)}
                    placeholder="Escribe tu comentario aquí..."
                />
                <div className="puntaje">
                    {[1, 2, 3, 4, 5].map((star) => (
                        <span
                            key={star}
                            className={`star ${star <= (hoverPuntaje || puntaje) ? 'filled' : ''}`}
                            onClick={() => setPuntaje(star)}
                            onMouseEnter={() => setHoverPuntaje(star)}
                            onMouseLeave={() => setHoverPuntaje(0)}
                        >
                            ★
                        </span>
                    ))}
                </div>
                {errorMsg && <p className="error">{errorMsg}</p>}
                <div className="botones">
                    <button  type="button" onClick={handleCancelar}>Cancelar</button>
                    <button type="submit">Enviar Reseña</button>
                </div>
            </form>
        </div>
    )
}