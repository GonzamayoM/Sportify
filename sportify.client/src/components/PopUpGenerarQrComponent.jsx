import '../assets/styles/PopupComponent.css'
import { createPortal } from 'react-dom'
import { useEffect, useState } from 'react';
import { validateQrGeneration, getQrImage } from "../services/apiService";

export default function PopUpGenerarQrComponent({open, onClose, claseId}) {
    const portalRoot = document.getElementById('portal')
    const [qrSrc, setQrSrc] = useState("");
    const [error, setError] = useState("");

    useEffect(()=>{
        const obtenerQr = async () => {
            if (!open) return;

            try{
                
                const params = new URLSearchParams();
                params.append("idClase", claseId);
                await validateQrGeneration(params);
                
                const qrUrl = `https://handcart-mushroom-drainer.ngrok-free.dev/pasarAsistencia?idClase=${encodeURIComponent(claseId)}`;
                const response = await getQrImage(qrUrl);
                const imageUrl = URL.createObjectURL(response.data);
                setQrSrc(imageUrl);
            }catch(error){
                console.error("Error al validar qr:", error.response.data.message);
                setError(error.response?.data?.message || "Error al generar el QR");
                return;
            }
        };
         console.error("Empece: ", open);
        obtenerQr();
    },[open])

    /*useEffect(() => {
        return () => {
            if (qrSrc) {
                URL.revokeObjectURL(qrSrc);
            }
        };
    }, [qrSrc]);*/

    if (!open || !portalRoot) return null
    
    if (error) {
        return <>
        <section className="overlay-style"></section>
            <section className="popup-container">
                <h2>{error}</h2>
                <article>
                    <button className='boton' onClick={onClose}>
                        Cerrar
                    </button>
                </article>
        </section>
        </>
    }

    return createPortal(
        <>
            <section className="overlay-style"></section>
            <section className="popup-container">
                <h2>ESCANEA EL CODIGO QR PARA MARCAR ASISTENCIA</h2>
                <img className="qr-image" src={qrSrc} alt="QR" /> 
                <article>
                    <button className='boton' onClick={onClose}>
                        Cerrar
                    </button>
                </article>
            </section>
        </>,
        portalRoot
    )
};