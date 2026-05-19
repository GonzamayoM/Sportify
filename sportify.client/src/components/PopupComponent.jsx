import '../assets/styles/PopupComponent.css'
import { createPortal } from 'react-dom'
import { useLocation, useNavigate } from "react-router-dom";

export default function PopupComponent({open, onClose, monto, operacion, selectedIds, pagoTodo}) {
    const location = useLocation();
    const navigate = useNavigate();
    const portalRoot = document.getElementById('portal')

    if (!open || !portalRoot) return null

    const irAPagoConMp = () => {
        sessionStorage.setItem("paymentFrom", location.pathname);
        sessionStorage.setItem("paymentOp", operacion);
        // aca tambien tendremos que agregar las id seleccionadas imagino, para lo de gonza
        navigate("/PagoConMp", {
            state: {
                selectedIds,
                monto,
                from: location.pathname,
                operacion,
                pagoTodo,
            },
        });
    };

    const irAPagoConTarjeta = () => {
        sessionStorage.setItem("paymentFrom", location.pathname);
        sessionStorage.setItem("paymentOp", operacion);
        // aca tambien tendremos que agregar las id seleccionadas imagino, para lo de gonza
        navigate("/PagoConTarjeta", {
            state: {
                selectedIds, // clases reales
                monto,
                from: location.pathname,
                operacion,
                pagoTodo,
            },
        });
    };

    return createPortal(
        <>
            <section className="overlay-style"></section>
            <section className="popup-container">
                <h2>Selecciona un metodo de pago</h2>
                <h3>Total a pagar: ${monto}</h3>
                <article>
                    <button className='boton' onClick={irAPagoConMp}>
                        Mercado pago
                    </button>
                    <button className='boton' onClick={irAPagoConTarjeta}>
                        Tarjeta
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