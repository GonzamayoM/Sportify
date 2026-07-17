import '../assets/styles/PopupComponent.css'
import { toast, Zoom} from 'react-toastify';
import { createPortal } from 'react-dom'
import { useLocation, useNavigate } from "react-router-dom";

export default function PopupComponent({open, onClose, onPay,monto, operacion, selectedIds, pagoTodo, semanaInicio, fechaInicio, tieneRecargo}) {
    const location = useLocation();
    const navigate = useNavigate();
    const portalRoot = document.getElementById('portal')

    if (!open || !portalRoot) return null

    const irAPagoConMp = async () => {
        try{
            await onPay();
            sessionStorage.setItem("paymentFrom", location.pathname);
            sessionStorage.setItem("paymentOp", operacion);

            navigate("/PagoConMp", {
                state: {
                    selectedIds,
                    monto,
                    from: location.pathname,
                    operacion,
                    pagoTodo,
                    fechaInicio
                },
            });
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
    };

    async function irAPagoConTarjeta() {
        try{
            console.log("llegue al el onPay");
            await onPay();
            console.log("pase el onPay");
            sessionStorage.setItem("paymentFrom", location.pathname);
            sessionStorage.setItem("paymentOp", operacion);
            navigate("/PagoConTarjeta", {
                state: {
                    selectedIds, // clases reales
                    monto,
                    from: location.pathname,
                    operacion,
                    pagoTodo,
                    fechaInicio,
                    tieneRecargo
                },
            });
        }
        catch(error){
            toast.error((error.response?.data), {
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
                {semanaInicio === 1 && <h2>Compra de membresía desde la semana actual</h2>}
                {semanaInicio === 2 && <h2>Compra de membresía desde la semana sigiente por falta de cupos en la semana actual</h2>}
                <h2>Selecciona un metodo de pago</h2>
                {(tieneRecargo && operacion < 5) && <h3>Tienes un recargo del 25%</h3>}
                {(tieneRecargo && operacion >= 5) && <h3>Se van a tomar en cuenta las clases perdidas</h3>}
                {(tieneRecargo && operacion < 5) && <h3>Total a pagar: ${monto*1.25}</h3>}
                {(tieneRecargo && operacion >= 5) && <h3>Total a pagar: ${monto}</h3>}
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