import { useEffect, useState, localStorage } from "react";
import { crearResenia } from "../services/apiService";
import { useParams, useNavigate, data } from "react-router-dom";
import { getUsuariosXClase } from "../services/apiService";
import "../assets/styles/UsuariosXClase.css";

function UsuariosXClase() {
    // Leer el id de la clase desde la URL.
    const { idClase } = useParams();
    
    const navigate = useNavigate();

    // Estados para guardar los datos, loading y errores.
    const [usuarios, setUsuarios] = useState([]);
    const [loading, setLoading] = useState(true);
    const [errorMsg, setErrorMsg] = useState(""); 

    useEffect(() => { 
        setLoading(true); // Para mostrar el Cargando... hasta que llegue la respuesta del backend.
        setErrorMsg(""); // Resetear el mensaje de error antes de hacer la petición.
        getUsuariosXClase(idClase) // Llamo a la fn que armé en el service, pasándole el id de la clase actual.
            .then((data) => {
                console.log("Datos recibidos de la API:", data);
                setUsuarios(data); // Si todo funcionó bien (si la promesa se resuelve con éxito), guardo los datos en el estado.
            })
            .catch((error) => setErrorMsg("Error al cargar los usuarios."))
            .finally(() => setLoading(false)); // Salga bien o mal dejamos de estar cargando.
    }, [idClase]);

    if (loading) return (
        <div className="usuarios-clase-container">
            <p className="estado-mensaje">Cargando usuarios...</p>
        </div>
    );
    
    if (errorMsg) return (
        <div className="usuarios-clase-container">
            <p className="estado-mensaje error">{errorMsg}</p>
            <button className='boton-volver' onClick={() => navigate("/listar-clasesReales")}>Volver Atrás</button>
        </div>
    );
    
    if (usuarios.length === 0) return (
        <div className="usuarios-clase-container">
            <p className="estado-mensaje">No hay usuarios anotados en esta clase.</p>
        <button 
                className='boton-volver' 
                onClick={() => {
                  
                 const rawRol = window.localStorage.getItem('userRol');
                    
                const rolLimpio = rawRol ? rawRol.replace(/['"]/g, '') : null;
                     console.log("Rol limpio:", rolLimpio); // Agregado para depuración
                    if (rolLimpio === 'admin') {
                        navigate('/listar-clasesReales');
                    } else {
                        navigate('/clases-profesor');
                    }
                }}
            >
                Volver Atrás
            </button>
        </div>
    );

    return (
        <div className="usuarios-clase-container">
            <h2>Usuarios anotados</h2>
            <table>
                <thead>
                    <tr>
                        <th>Usuario</th>
                        <th>Asistió</th>
                    </tr>
                </thead>
                <tbody>
                    {usuarios.map((usuario) => (
                        <tr key={usuario.usuarioId}>
                            {/* El nombre ahora tiene más espacio porque la columna de Asistió es más estrecha */}
                            <td className="nombre-completo">{usuario.nombre} {usuario.apellido}</td> 
                            <td className="asistencia-celda">{usuario.asistio ? "✅" : "❌"}</td>
                        </tr>
                    ))}
                </tbody>
            </table>
           <button 
                className='boton-volver' 
                onClick={() => {
                  
                 const rawRol = window.localStorage.getItem('userRol');
                    
                const rolLimpio = rawRol ? rawRol.replace(/['"]/g, '') : null;
                console.log("Rol limpio:", rolLimpio); // Agregado para depuración
                    
                    if (rolLimpio === 'admin') {
                        navigate('/listar-clasesReales');
                    } else {
                        navigate('/clases-profesor');
                    }
                }}
            >
                Volver Atrás
            </button>
        </div>
    );
}

export default UsuariosXClase;