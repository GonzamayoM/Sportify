import {useState, useEffect, useRef} from 'react';
import {toast, Zoom} from 'react-toastify';
import "../assets/styles/ProximasClasesComponent.css"
import "../assets/styles/CronogramaPage.css"
import {cancelarTurno, salirLista, tieneCupon} from "../services/apiService.jsx";
import cancelar from "../assets/img/cancelar.svg";
import confirmar from "../assets/img/confirmar-asistencia.svg";
import EstasSeguroComponent from "@/components/EstasSeguroComponent.jsx";
import PopupComponent from "../components/PopupComponent";
import PopUpCuponComponent from "../components/PopUpCuponComponent.jsx";

export default function ProximasClasesComponent({proximas, setProximas, anotados, setAnotados}) {

    const [estasSeguro, setEstasSeguro] = useState(false);
    const [hasCupon, setHasCupon] = useState(false);
    const [isOpen, setIsOpen] = useState(false);
    const claseId = useRef(-1);
    const precio = useRef(1000000);

    
    async function salirEsperar(idClaseReal){
        try{
            setEstasSeguro(false);
            await salirLista(idClaseReal);
            setTimeout(() => window.document.location.reload(), 500);
        }
        catch(error){
            if (!error.isCancel) {
                console.log(error?.response?.data);
                toast.error(error?.response?.data, {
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
    }
    
    async function handleCancelarBoton(idClaseReal){
        try {
            setEstasSeguro(false);
            await cancelarTurno(idClaseReal);
            setTimeout(() => window.document.location.reload(), 500);
        }
        catch(error){
            if (!error.isCancel) {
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
    }
    
    async function handleConfirmar(idClaseReal, p){
        try {
            claseId.current = idClaseReal;
            precio.current = p;
            let cupon = await tieneCupon();
            setHasCupon(cupon.data)
            setIsOpen(true)
        }
        catch (error) {
            if (!error.isCancel) {
                toast.error(error?.response?.data, {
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
    }
    
    return (
        <div className={"proximas-div-container"}>
            {isOpen && hasCupon ? (
                    <PopUpCuponComponent
                        open={isOpen}
                        onClose={() => setIsOpen(false)}
                        id = {claseId.current}
                    />
                ):
                (
                    <PopupComponent
                        open={isOpen}
                        onClose={() => setIsOpen(false)}
                        onPay={() => {}}
                        monto={precio.current}
                        operacion={4}
                        selectedIds={[claseId.current]}
                        pagoTodo={1}
                    />
                )
            }
            {estasSeguro && (<EstasSeguroComponent
                advertencia={estasSeguro.advertencia}
                onCancelar={() => setEstasSeguro(false)}
                confirmar={estasSeguro.confirmar}
                onConfirmar={() => estasSeguro.onConfirmar()}
            />)}
            <div className={"proximas-header"}>
                <ul className={"proximas-anillos-container"}>
                    <li></li>
                    <li></li>
                    <li></li>
                    <li></li>
                    <li></li>
                    <li></li>
                    <li></li>
                    <li></li>
                    <li></li>
                </ul>
                <ul className={"proximas-anillos-container p2"}>
                    <li></li>
                    <li></li>
                    <li></li>
                    <li></li>
                    <li></li>
                    <li></li>
                    <li></li>
                    <li></li>
                    <li></li>
                </ul>
                
                <h2 className={"proximas-titulo"}>Proximas Clases</h2>
            </div>
            <div className={"proximas-lista-container"}>
                {proximas.length === 0 ? (
                    <div className={"proximas-vacio"}>
                        <div>
                            <span>No hay clases programadas :(</span>
                        </div>
                    </div>
                ) : (
                    <ol className={"proximas-lista"}>
                        {proximas.map((clase) => (
                            <li key={"proximas"+clase.idAnotado} className={"proximas-item"}>
                                <div className={(!clase.seniado && "proximas-item-color-lista") + " proximas-item-color"}></div>
                                <div className={"proximas-item-content"}>
                                    <div className={"proximas-item-info"}>
                                        <h3 className={"cronograma-actividad"}>{clase.nombreActividad}</h3>
                                        <span className={"cronograma-fecha"}>{clase.dia} | {clase.hora}hs</span>
                                    </div>
                                    {
                                        !clase.seniado ? (
                                            <>
                                                <div className={"proximas-enlistado-container"}>
                                                    <h3 className={"proximas-enlistado-titulo"}>EN LISTA</h3>
                                                    <div className={"proximas-posicion-container"}>
                                                        <span className={"cronograma-fecha"}>Posicion: </span>
                                                        <span className={"proximas-posicion"}>{clase.posicion}#</span>
                                                    </div>
                                                </div>
                                                
                                                <div className={"proximas-item-boton-container"}>
                                                    {clase.siguiente && (
                                                        <button className={"proximas-boton"} onClick={() => handleConfirmar(clase.idClaseReal, clase.precio)}>
                                                            <img className={"proximas-boton-img"} src={confirmar} alt="Boton para confirmar la lista de espera"/>
                                                        </button>
                                                    )}
                                                    <button className={"proximas-boton"} onClick={() => 
                                                        setEstasSeguro({
                                                            advertencia:"¿Estás seguro de que deseas salir de la lista de espera?",
                                                            confirmar:"Sí, salir",
                                                            onConfirmar: (() => salirEsperar(clase.idClaseReal))
                                                        })}>
                                                        <img className={"proximas-boton-img"} src={cancelar} alt="Boton para salir de la lista de espera"/>
                                                    </button>
                                                </div>
                                            </>
                                        ): (
                                            <div className={"proximas-item-boton-container"}>
                                               <button className={"proximas-boton"} onClick={() =>
                                                    setEstasSeguro({
                                                        advertencia:"¿Estás seguro de que deseas cancelar el turno?",
                                                        confirmar:"Sí, cancelar",
                                                        onConfirmar: (() => handleCancelarBoton(clase.idClaseReal))
                                                    })}>
                                                    <img className={"proximas-boton-img"} src={cancelar} alt="Boton para cancelar turno"/>
                                                </button>
                                            </div>
                                        )
                                    }
                                </div>
                             
                            </li>
                        ))}
                    </ol>
                )}
            </div>
        </div>
            
    )
}