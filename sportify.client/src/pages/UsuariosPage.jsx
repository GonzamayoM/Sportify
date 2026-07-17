import { useEffect, useState } from "react";
import "../assets/styles/UsuariosPage.css";
import { toast } from 'react-toastify';
import { getUsuarios, deleteUsuario} from "../services/apiService";

import { RiDeleteBin6Line } from "react-icons/ri";


export default function UsuariosPage() {

    const [usuarios, setUsuarios] = useState([]);
    //const [loading, setLoading] = useState(true);
    //const [error, setError] = useState(false);

    const [modalConfirmacion, setModalConfirmacion] = useState(false);
    const [userEliminar, setUserEliminar] = useState(null);
    const [filtroUser, setFiltroUser] = useState("activo");

    let generalError = "";
    const notify = () => toast.error(`${generalError}`, {theme:"colored"});
    
    useEffect(() => {
        getUsers();
    
    }, [filtroUser]);

    const getUsers = async() => {
        try {
            
            // Request
            console.log("llego");
            let response = await getUsuarios(filtroUser);
            console.log(response);
            if( response.status === 200) {
                setUsuarios(response.data);
            } else {
                console.log(response);
                generalError = "Ocurrio un error al cargar los usuarios";
                notify();
            }
        } catch (error) {
            if(error.response && error.response.data && error.response.data.mensaje) {
                generalError = error.response.data.mensaje;
            } else {
                generalError = "Ocurrió un error al cargar los usuarios. Intente nuevamente.";
            }
            notify();
            console.log(error);
        }
    }

    const eliminarUsuario = async () => {
        try {
            let response = await deleteUsuario(userEliminar);
            if(response.status === 200) {
                setUsuarios(usuarios.filter(usuario => usuario.id !== userEliminar));
                const ok = () => toast.success(response.data.mensaje, {theme:"colored"});
                ok();
            } else {
                console.log(response);
                generalError = "Ocurrio un error al eliminar el usuario";
                notify();
            }
        } catch (error) {
            if(error.response && error.response.data && error.response.data.mensaje) {
                generalError = error.response.data.mensaje;
            } else {
                generalError = "Ocurrió un error al eliminar el usuario";
            }
            notify();
            console.log(error);
        } finally {
            setUserEliminar(null);
            setModalConfirmacion(false);
        }
    }
    
    /*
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
                <button onClick={getUsers} className="error-button">Retry</button>
            </div>
        )
    } */

    return(
        <>
            <section className="usuarios-container">

                <h2 className="page-title">Usuarios</h2>

                <div className="tabla-container">

                    <select
                        value={filtroUser}
                        className="select-user-button"
                        onChange={(e) => {console.log(e.target.value); setFiltroUser(e.target.value)}}
                    >
                        
                        <option value="activo">Usuarios activos</option>
                        <option value="eliminado">Usuarios eliminados</option>
                    </select>

                    <div className="tabla-overflow-container">
                        {usuarios.length === 0 && (
                            <div className="no-stats-message">
                                <p>No hay usuarios {filtroUser === "activo"?"activos":"eliminados"}</p>
                            </div>
                        )}
                        {usuarios.length > 0 && (
                            <table className="tabla-usuarios">

                                <thead className="tabla-header">
                                    <tr className="tabla-fila-header">
                                        <th>Nombre</th>
                                        <th>Apellido</th>
                                        <th>Email</th>
                                        <th>Rol</th>
                                        { filtroUser === "activo" && (
                                            <th className="ultimo-th">Eliminar</th>
                                        )}
                                    </tr>
                                </thead>

                                <tbody className="tabla-body">

                                    {usuarios.map((usuario) => (
                                        <tr key={usuario.id} className="tabla-fila">

                                            <td>{usuario.nombre}</td>

                                            <td>{usuario.apellido}</td>

                                            <td>{usuario.email}</td>
                                            
                                            <td>{usuario.rol}</td>

                                            { filtroUser === "activo" && (
                                                <td className="td-delete">
                                                    <button className="delete-button" onClick={() => {
                                                        setUserEliminar(usuario.id);
                                                        setModalConfirmacion(true);
                                                        }}>
                                                        <RiDeleteBin6Line />
                                                    </button>
                                                </td>
                                            )}
                                        </tr>
                                    ))}

                                </tbody>

                            </table>
                        )}
                        
                    </div>

                    

                </div>

            </section>

            {modalConfirmacion && (
                <div className="modal-overlay-editar-perfil" onClick={() => setModalConfirmacion(false)}>
                    <div className="modal-content-editar-perfil" onClick={(e) => e.stopPropagation()}>
                        <div className="modal-content-delete">
                            <p className="pregunta-eliminar">¿Estás seguro de que quieres eliminar este usuario?</p>
                            <div className="eliminar-buttons">
                                <button className="confirmar-button" onClick={() => eliminarUsuario()} >
                                    Confirmar
                                </button>
                                <button className="cancelar-button" onClick={() => {
                                    setUserEliminar(null);
                                    setModalConfirmacion(false);
                                    }}>
                                    Cancelar
                                </button>
                            </div>
                            
                        </div>
                    </div>
                </div>

            )}
        </>
    );

}