import { useEffect, useState } from "react";
import { Link } from 'react-router-dom';
import { toast } from 'react-toastify';
import { getPerfilUsuario, putEditarNombreApellido, putEditarContrasenia, putEditarPlanilla, getHistorial, getClasesFaltadasRecargo} from "../services/apiService";
import '../assets/styles/PerfilPage.css';
// Componente a implementar
import ModalEditarPerfil from "../components/ModalEditarPerfil.jsx";
import ModalEditarPassword from "../components/ModalEditarPassword.jsx";
import ModalEditarPlanilla from "../components/ModalEditarPlanilla.jsx";
import HistorialComponent from "../components/HistorialComponent.jsx";
// Porque en varios lugarres tengo que formatear la fecha
import { formatearFecha } from "../utils/FormatearFecha";

export default function PerfilPage() {

    const [error, setError] = useState(false);
    const [loading, setLoading] = useState(true);

    const [usuario, setUsuario] = useState(null);

    const [acreditacionData, setAcreditacionData] = useState(null);

    // Modal de planilla
    const [modalPlanillaAbierto, setModalPlanillaAbierto] = useState(false);

    // Modals de edicion
    const [showModalPerfil, setShowModalPerfil] = useState(false);

    const [showModalPassword, setShowModalPassword] = useState(false);

    const [showModalEditarPlanilla, setShowModalEditarPlanilla] = useState(false);


    // const [deudas, setDeudas] = useState([]); esto deberia de aparecer solo si tiene deudas
    // HAY ACTUALMENTE ALGUN endpoint QUE TRAIGA SI TENES DEUDAS?

    // pongo toast vere despues si la uso
    let generalError = "";
    const notify = () => toast.error(`${generalError}`, {theme:"colored"});

    useEffect(() => {

        getPerfil();
        obtenerAcreditacion();

    }, []); // poner filtro despues entre []

    const getPerfil = async() => {

        try {
            setError(false);
            setLoading(true);

            // Requests
            let responsePerfil = await getPerfilUsuario();

            if( responsePerfil.status === 200) {
                setUsuario(responsePerfil.data);
            } else {
                console.log(responsePerfil);
                generalError = "Ocurrio un error al cargar el perfil";
                notify();
            }
            

        } catch (error) {
            if(error.response && error.response.data && error.response.data.mensaje) {
                generalError = error.response.data.mensaje;
            } else {
                generalError = "Ocurrió un error al cargar el perfil. Intente nuevamente.";
            }
            notify();
            console.log(error);
            setError(true);
        } finally {
            setLoading(false);
        }
    }

    const obtenerAcreditacion = async() => {

        try {

            // Requests
            let responseAcreditacion = await getClasesFaltadasRecargo();

            if( responseAcreditacion.status === 200) {
                setAcreditacionData(responseAcreditacion.data);
            } else {
                console.log(responseAcreditacion);
                generalError = "Ocurrio un error al cargar las penalizaciones y recargo";
                notify();
            }
            

        } catch (error) {
            if(error.response && error.response.data && error.response.data.mensaje) {
                generalError = error.response.data.mensaje;
            } else {
                generalError = "Ocurrió un error al cargar las penalizaciones y recargo";
            }
            notify();
            console.log(error);
        }
    }
    
    if(loading) {
        return (
            <div className="loading-item">
                <div className="spinner-border text-primary" role="status"/>
            </div>
        )
    }

    if(error) {
        return(
            <div className="error-item">
                <p className="error-message">An error ocurred</p>
                <button onClick={getPerfil} className="error-button">Retry</button>
            </div>
        )
    }

    // Saber cual es la extension de la planilla
    const esPdf = usuario.planilla?.endsWith('.pdf');

    const actualizarPerfil = async (nombreNuevo, apellidoNuevo) => {
        try {
            if(nombreNuevo === usuario.nombre && apellidoNuevo === usuario.apellido) {
                setShowModalPerfil(false);
                return;
            }
            console.log("NUEVOS DATOS: ", nombreNuevo, apellidoNuevo);
            // Requests
            let responseEditarNA = await putEditarNombreApellido(nombreNuevo, apellidoNuevo);

            if( responseEditarNA.status === 200) {
                const ok = () => toast.success(`Nombre y apellido actualizados con éxito`, {theme:"colored"});
                ok();
                setUsuario(prevUsuario => ({
                    ...prevUsuario,
                    nombre: nombreNuevo || prevUsuario.nombre,
                    apellido: apellidoNuevo || prevUsuario.apellido
                }));
            } else {
                console.log(responseEditarNA.data);
                generalError = "Ocurrio un error al cargar al actualizar el nombre y el apellido";
                notify();
            }
            console.log(responseEditarNA);
            

        } catch (error) {
            console.log(error);
            if(error.response && error.response.data && error.response.data.mensaje) {
                generalError = error.response.data.mensaje;
            } else {
                generalError = "Ocurrió un error al actualizar el nombre y el apellido. Intente nuevamente.";
            }
            notify();
        } finally {
            setShowModalPerfil(false);
        }
    }

    const actualizarPassword = async (password, passwordConfirm) => {
        try {
            console.log("NUEVOS DATOS: ", password, passwordConfirm);

            let responseEditarContrasenia = await putEditarContrasenia(password, passwordConfirm);

            if( responseEditarContrasenia.status === 200) {
                const ok = () => toast.success(`Contraseña actualizada con éxito`, {theme:"colored"});
                ok();
            } else {
                generalError = "Ocurrio un error al cargar al actualizar la contraseña";
                notify();
            }

        } catch (error) {
            console.log(error.response.data.mensaje);
            if(error.response && error.response.data && error.response.data.mensaje) {
                generalError = error.response.data.mensaje;
            } else {
                generalError = "Ocurrió un error al actualizar la contraseña. Intente nuevamente.";
            }
            notify();
            console.log(error);
        } finally {
            setShowModalPassword(false);
        }
    }

    const actualizarPlanilla = async (planillaInputValue) => {
        try {
            let responseEditarPlanilla = await putEditarPlanilla(planillaInputValue);

            if( responseEditarPlanilla.status === 200) {
                const ok = () => toast.success(`Planilla actualizada con éxito`, {theme:"colored"});
                ok();
                setShowModalEditarPlanilla(false);
                setUsuario(prevUsuario => ({
                    ...prevUsuario,
                    planilla: responseEditarPlanilla.data.planilla
                }));
            } else {
                generalError = "Ocurrio un error al actualizar la planilla";
                notify();
            }
        } catch (error) {
            console.log(error.response.data.mensaje);
            if(error.response && error.response.data && error.response.data.mensaje) {
                generalError = error.response.data.mensaje;
            } else {
                generalError = "Ocurrió un error al actualizar la planilla. Intente nuevamente.";
            }
            notify();
            console.log(error);
        } finally {
            setShowModalEditarPlanilla(false);
        }
    }

    return (
        <>
            <div className="perfil-page">
                <section className="perfil-header-container">

                    <h1 className="perfil-header-title">
                        Mi perfil
                    </h1>
                    <p className="perfil-header-subtitle">
                        Gestiona tu informacion personal y actividades.
                    </p>
                </section>

                {/* muestra datos de perfil */}

                <section className="perfil-container">

                    <article className="perfil-info-container">

                        <div className="perfil-datos-container">
                            <div className="perfil-title-container">
                                <i className="bi bi-person perfil-icon"></i>
                                <h2 className="perfil-title">
                                    Datos personales
                                </h2>
                            </div>
                            

                            <div className="perfil-dato-container">

                                <span className="perfil-label">
                                    Nombre:
                                </span>

                                <span className="perfil-value">
                                    {usuario.nombre}
                                </span>

                            </div>

                            <div className="perfil-dato-container">

                                <span className="perfil-label">
                                    Apellido:
                                </span>

                                <span className="perfil-value">
                                    {usuario.apellido}
                                </span>

                            </div>

                            <div className="perfil-dato-container">

                                <span className="perfil-label">
                                    Email:
                                </span>

                                <span className="perfil-value">
                                    {usuario.email}
                                </span>

                            </div>

                            <div className="perfil-dato-container">

                                <span className="perfil-label">
                                    Género:
                                </span>

                                <span className="perfil-value">
                                    {usuario.genero}
                                </span>

                            </div>

                            <div className="perfil-dato-container">

                                <span className="perfil-label">
                                    F. nacimiento:
                                </span>

                                <span className="perfil-value">
                                    {formatearFecha(usuario.nacimiento)}
                                </span>

                            </div>
                        </div>

                        

                        {/* Planilla */}

                        <div className="perfil-planilla-container">

                            <span className="perfil-label-planilla">
                                Planilla medica
                            </span>

                            <button
                                className="perfil-planilla-button"
                                onClick={() => setModalPlanillaAbierto(true)}
                            >
                                <i class="bi bi-eye eye-icon"></i>
                                Ver planilla
                            </button>

                        </div>
                    </article>
                    <article className="perfil-actualizar-container">
                        {/* Editar */}

                        <div className="perfil-editar-container">

                            <button
                                className="perfil-editar-button"
                                onClick={() => setShowModalPerfil(true)}
                            >
                                <i class="bi bi-pencil-square edit-icon"></i>
                                Actualizar Nombre y Apellido
                            </button>
                        </div>

                        <div className="perfil-editar-container">

                            <button
                                className="perfil-editar-button"
                                onClick={() => setShowModalPassword(true)}
                            >
                                <i class="bi bi-lock"></i>
                                Actualizar Contraseña
                            </button>
                        </div>

                        <div className="perfil-editar-container">
                            <button
                                className="perfil-editar-button"
                                onClick={() => setShowModalEditarPlanilla(true)}
                            >
                                <i class="bi bi-file-earmark-arrow-up"></i>
                                Actualizar Planilla
                            </button>
                        </div>

                        <div className="perfil-editar-container">

                            <button
                                className="perfil-editar-button"
                                onClick={() => {alert("hola aca va el navigate")}}
                            >
                                <i class="bi bi-wallet2"></i>
                                Pagar resto de clases
                            </button>
                        </div>

                    </article>
                </section>

                { acreditacionData && (
                    <section className="acreditacion-data-container">
                        <div className="penalizaciones-container">
                            <p className="p-acreditacion">Cantidad de penalizaciones:</p>
                            <span>{acreditacionData.penalizaciones}</span>
                        </div>
                        <div className="penalizaciones-container">
                            <p className="p-acreditacion">Recargo en la proxima clase pagada:</p>
                            <span>{acreditacionData.recargo ? "Si" : "No"}</span>
                        </div>

                    </section>
                )}

                <HistorialComponent/>
            </div>
            
            {
                modalPlanillaAbierto && (
                <div className="modal-overlay" onClick={() => setModalPlanillaAbierto(false)}>
                    <div className="modal-content" onClick={(e) => e.stopPropagation()}>
                        <button
                            className="modal-close"
                            onClick={() => setModalPlanillaAbierto(false)}
                        >
                            X
                        </button>
                        {
                            esPdf ? (
                                <iframe
                                    src={`http://localhost:8000${usuario.planilla}`}
                                    width="100%"
                                    height="600px"
                                />
                            ) : (
                                <img
                                    src={`http://localhost:8000${usuario.planilla}`}
                                    alt="Planilla médica"
                                    className="planilla-img"
                                />
                            )
                        }
                    </div>
                </div>
                )
            }    

            {
                showModalPerfil && (
                    <ModalEditarPerfil
                        nombre={usuario.nombre}
                        apellido={usuario.apellido}
                        onClose={() => setShowModalPerfil(false)}
                        onUpdate={(nombreNuevo, apellidoNuevo) => actualizarPerfil(nombreNuevo, apellidoNuevo)}
                    />
                )
            }

            {
                showModalPassword && (
                    <ModalEditarPassword
                        onClose={() => setShowModalPassword(false)}
                        onUpdate={(password, passwordConfirm) => actualizarPassword(password, passwordConfirm)}
                    />
                )
            }

            {
                showModalEditarPlanilla && (
                    <ModalEditarPlanilla
                        onClose={() => setShowModalEditarPlanilla(false)}
                        onUpdate={(planillaInputValue) => actualizarPlanilla(planillaInputValue)}
                    />
                )
            }

            
        </>

    )

    
}
