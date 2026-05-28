import '../assets/styles/PopupComponent.css'
import { createPortal } from 'react-dom'

export default function PopupComponent({open, onClose, monto, onPagoConTarjeta, onPagoConMp}) {
    if (!open) return null
    const portalRoot = document.getElementById('portal')

    if (!portalRoot) return null

    return createPortal(
        <>
            <section className="overlay-style"></section>
            <section className="popup-container">
                <h2>Selecciona un metodo de pago</h2>
                <h3>Total a pagar: ${monto}</h3>
                <article>
                    <button className='boton' onClick={onPagoConMp}>
                        Mercado pago
                    </button>
                    <button className='boton' onClick={onPagoConTarjeta}>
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