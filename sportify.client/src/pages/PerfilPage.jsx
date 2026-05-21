import { useEffect, useState } from "react";
import { Link } from 'react-router-dom';
// import { toast } from 'react-toastify';
import { getPerfilUsuario, putEditarNombreApellido, putEditarContrasenia} from "../services/apiService";
import '../assets/styles/PerfilPage.css';
// Componente a implementar
// import ModalEditarPerfil from "../components/ModalEditarPerfil.jsx";
// import ModalEditarPassword from "../components/ModalEditarPassword.jsx";

export default function PerfilPage() {

    const [error, setError] = useState(false);
    const [loading, setLoading] = useState(true);

    const [usuario, setUsuario] = useState(null);

    // const [historial, setHistorial] = useState([]);

    // const [filtro, setFiltro] = useState("Proximas");

    // const [deudas, setDeudas] = useState([]); esto deberia de aparecer solo si tiene deudas
    // HAY ACTUALMENTE ALGUN endpoint QUE TRAIGA SI TENES DEUDAS?

    // Modal de planilla
    const [modalPlanillaAbierto, setModalPlanillaAbierto] = useState(false);

    // modals de edicion
    const [showModalPerfil, setShowModalPerfil] = useState(false);

    const [showModalPassword, setShowModalPassword] = useState(false);

    // para el manejo de la clase seleccionada
    // const [claseSeleccionada, setClaseSeleccionada] = useState(null);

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
            let responsePerfil = await getPerfilUsuario();

            if( responsePerfil.status === 200) {
                setUsuario(responsePerfil.data);
            } else {
                console.log(responsePerfil);
                //generalError = "Ocurrio un error al cargar el perfil";
                //notify();
            }
            

        } catch (error) {
            console.log(error);
            //generalError = "Hubo un error al cargar las estadisticas";
            //notify();
            setError(true);
        } finally {
            setLoading(false);
        }
    }

    /*
    const handleOpenEditPerfil = () => {
        setShowModalPerfil(true);
    }

    const handleOpenEditPassword = () => {
        setShowModalPassword(true);
    }
    */
    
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

    // Saber cual la extension de la planilla
    const esPdf = usuario.planilla?.endsWith('.pdf');

    const formatearFecha = (fecha) => {
        return fecha
            ?.split('T')[0]
            .split('-')
            .reverse()
            .join('/');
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
                                Fecha nacimiento:
                            </span>

                            <span className="perfil-value">
                                {formatearFecha(usuario.nacimiento)}
                            </span>

                        </div>

                        {/* Planilla */}

                        <div className="perfil-planilla-container">

                            <span className="perfil-label">
                                Planilla medica
                            </span>

                            <button
                                className="perfil-planilla-button"
                                onClick={() => setModalPlanillaAbierto(true)}
                            >
                                Ver planilla
                            </button>

                        </div>

                    </article>
                </section>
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
        </>

    )

    
}
