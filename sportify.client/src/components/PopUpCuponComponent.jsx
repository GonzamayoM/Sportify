import '../assets/styles/PopupComponent.css'
import { createPortal } from 'react-dom'
import { useLocation, useNavigate } from "react-router-dom";
import {toast, Zoom} from 'react-toastify';
import {reservarTurnoCupon} from "../services/apiService.jsx";

export default function PopUpCuponComponent({open, onClose, id}) {
    const location = useLocation();
    const navigate = useNavigate();
    const portalRoot = document.getElementById('portal')

    if (!open || !portalRoot) return null

    async function pagarCupon() {
        try{
            await reservarTurnoCupon(id);
            
            setTimeout(() => {
                navigate("cronograma", {replace: true});
            }, 2000)
        }
        catch(error){
            toast.error(error.response.data, {
                position: "top-center",
                autoClose: 5000,
                hideProgressBar: false,
                closeOnClick: true,
                pauseOnHover: true,
                draggable: true,
                progress: undefined,
                theme: "colored",
                transition: Zoom,
            });
        }
    }
    
    return createPortal(
        <>
            <section className="overlay-style"></section>
            <section className="popup-container">
                <h2>¡Tienes un cupon de clase gratis!</h2>
                <h3>Total a pagar: $0</h3>
                <article>
                    <button className='boton' onClick={pagarCupon}>
                        Utilizar cupon
                    </button>
                </article>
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