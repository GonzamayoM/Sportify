import '../assets/styles/PopupComponent.css'
import { createPortal } from 'react-dom'
import '../assets/styles/ListarClases.css';

export default function PopUpMostrarReservadasComponent({open, onClose, clases}) {
    const portalRoot = document.getElementById('portal')

    if (!open || !portalRoot) return null


    const formatearVencimiento = (vencimiento) => {
        if (!vencimiento) return 'Sin fecha';
        const fecha = new Date(vencimiento);
        if (Number.isNaN(fecha.getTime())) return 'Fecha invalida';
        return fecha.toLocaleDateString('es-AR');
    };

    return createPortal(
        <>
            <section className="overlay-style"></section>
            <section className="popup-container">
                <h1>Clases reservadas para la membresia: </h1>
                <article>
                    {clases.map((clase)=> {
                        return(
                            <article key={clase.id} className='contendor-clase'>
                                <div className='claseinfo'>
                                    <span className="actividad">actividad: {clases.nombreActividad} </span>
                                    <span className="fecha">fecha de clases: {formatearVencimiento(clase.fecha)}</span>
                                </div>
                            </article>
                        )
                    })}
                </article>
                <button className='boton-editar' onClick={onClose}>Cerrar</button>
            </section>
        </>,
        portalRoot
    )
};