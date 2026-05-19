import { useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { LogoutUser } from '../services/apiService';
import { useState } from 'react';

const Logout = () => {
    const navigate = useNavigate();
    const [mensajeError, setMensajeError] = useState("");

    //useEffect es un hook de React que se utiliza para realizar efectos secundarios en componentes funcionales. En este caso, se utiliza para eliminar el token de autenticación del localStorage y redirigir al usuario al home después de cerrar sesión.
    useEffect(() => {
        const ejecutarLogout = async () => {
            const token = localStorage.getItem('token'); // Obtener el token del localStorage
            const refreshToken = localStorage.getItem('refreshToken'); // Obtener el refresh token del localStorage

            if (refreshToken) {
                try{
                    await LogoutUser(refreshToken); // Llamar a la función de logout en el servicio API
                    localStorage.removeItem('token'); // Eliminar el token del localStorage
                    localStorage.removeItem('refreshToken'); // Eliminar el refresh token del localStorage
                    localStorage.removeItem('userRol');
                    navigate('/'); // Redirigir al usuario al home después de cerrar sesión
                } catch(error) {
                    console.error('Error al cerrar sesión:', error);
                    setMensajeError("Error al cerrar sesión. Por favor, inténtalo de nuevo.");
                }
            } else {
                localStorage.removeItem('token'); // Eliminar el token del localStorage
                navigate('/'); // Redirigir al usuario al home después de cerrar sesión
            }
        };     
        ejecutarLogout();
    }, [navigate]);
    
    return (
        <div>
            {mensajeError ? (
                <p>{mensajeError}</p>
            ) : (
                <p>Cerrando sesión...</p>
            )}
        </div>
    );
};
export default Logout;
