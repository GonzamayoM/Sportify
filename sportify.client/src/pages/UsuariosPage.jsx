import { useEffect, useState } from "react";
import "../assets/styles/UsuariosPage.css";
import { toast } from 'react-toastify';
import { getUsuarios} from "../services/apiService";


export default function UsuariosPage() {

    const [usuarios, setUsuarios] = useState([]);
    const [loading, setLoading] = useState(true);
    const [error, setError] = useState(false);

    let generalError = "";
    const notify = () => toast.error(`${generalError}`, {theme:"colored"});
    
    useEffect(() => {
        getUsers();
    
    }, []);

    const getUsers = async() => {
        try {
            setError(false);
            setLoading(true);
            
            // Request
            let response = await getUsuarios();
            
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

    return(
        <section className="usuarios-container">

            <h2 className="page-title">Usuarios</h2>

            <div className="tabla-container">

                <div className="tabla-overflow-container">
                    <table className="tabla-usuarios">

                        <thead className="tabla-header">
                            <tr className="tabla-fila-header">
                                <th>Nombre</th>
                                <th>Apellido</th>
                                <th>Email</th>
                            </tr>
                        </thead>

                        <tbody className="tabla-body">

                            {usuarios.map((usuario) => (
                                <tr key={usuario.id} className="tabla-fila">

                                    <td>{usuario.nombre}</td>

                                    <td>{usuario.apellido}</td>

                                    <td>{usuario.email}</td>
                                </tr>
                            ))}

                        </tbody>

                    </table>
                </div>

                

            </div>

        </section>
    );
}