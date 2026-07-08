import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom"
import { toast } from 'react-toastify';
import { getPerfilProfe, putEditarNombreApellidoProfe, putEditarContraseniaProfe} from "../services/apiService";

import '../assets/styles/PerfilPage.css';
// Componente a implementar
import ModalEditarPerfil from "../components/ModalEditarPerfil.jsx";
import ModalEditarPassword from "../components/ModalEditarPassword.jsx";
// Porque en varios lugarres tengo que formatear la fecha
import { formatearFecha } from "../utils/FormatearFecha";

//icons
import { BsPerson, BsEye, BsPencilSquare, BsLock, BsWallet2, BsFileEarmarkArrowUp } from "react-icons/bs";
import { FaFileMedical } from "react-icons/fa6";

const backendBaseUrl = "http://localhost:8000";

export default function ProfePerfilPage() {

    const navigate = useNavigate();
    const [error, setError] = useState(false);
    const [loading, setLoading] = useState(true);

    const [usuario, setUsuario] = useState(null);

    // Modals de edicion
    const [showModalPerfil, setShowModalPerfil] = useState(false);

    const [showModalPassword, setShowModalPassword] = useState(false);


    // pongo toast vere despues si la uso
    let generalError = "";
    const notify = () => toast.error(`${generalError}`, {theme:"colored"});

    useEffect(() => {

        getPerfil();

    }, []); // poner filtro despues entre []

    const getPerfil = async() => {

        try {
            setError(false);
            setLoading(true);

            // Requests
            let responsePerfil = await getPerfilProfe();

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

    
    const actualizarPerfil = async (nombreNuevo, apellidoNuevo) => {
        try {
            if(nombreNuevo === usuario.nombre && apellidoNuevo === usuario.apellido) {
                setShowModalPerfil(false);
                return;
            }
            console.log("NUEVOS DATOS: ", nombreNuevo, apellidoNuevo);
            // Requests
            let responseEditarNA = await putEditarNombreApellidoProfe(nombreNuevo, apellidoNuevo);

            if( responseEditarNA.status === 200) {
                setUsuario(prevUsuario => ({
                    ...prevUsuario,
                    nombre: nombreNuevo || prevUsuario.nombre,
                    apellido: apellidoNuevo || prevUsuario.apellido
                }));
            } else {
                console.log(responseEditarNA.data);
                generalError = "Ocurrio un error al actualizar el nombre y el apellido";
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

            let responseEditarContrasenia = await putEditarContraseniaProfe(password, passwordConfirm);

            if( responseEditarContrasenia.status === 200) {
                const ok = () => toast.success(`Contraseña actualizada`, {theme:"colored"});
                ok();
            } else {
                generalError = "Ocurrio un error al actualizar la contraseña";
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

    return (
        <>
            <div className="perfil-page">

                {/* muestra datos de perfil */}

                <section className="perfil-container">

                    <article className="perfil-info-container">

                        <div className="perfil-datos-container">
                            <div className="perfil-title-container">
                                <BsPerson className="perfil-icon" />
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

                    </article>
                    <article className="perfil-actualizar-container">
                        {/* Editar */}

                        <div className="perfil-editar-container">

                            <button
                                className="perfil-editar-button"
                                onClick={() => setShowModalPerfil(true)}
                            >
                                <BsPencilSquare className="editar-icon" />
                                Actualizar Nombre y Apellido
                            </button>
                        </div>

                        <div className="perfil-editar-container">

                            <button
                                className="perfil-editar-button"
                                onClick={() => setShowModalPassword(true)}
                            >
                                <BsLock />
                                Actualizar Contraseña
                            </button>
                        </div>

                    </article>
                </section>

            </div>
            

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
            
        </>

    )

    
}
