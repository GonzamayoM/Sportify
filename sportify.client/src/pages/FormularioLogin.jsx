import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { LoginUser } from '../services/apiService';
import { jwtDecode } from 'jwt-decode'; // Importamos el decodificador
import '../assets/styles/FormularioLogin.css';
import logoSportify from '../assets/img/logoSportify.png';


const FormularioLogin = () => {
    const[formData, setFormData] = useState({
        email: '',
        contrasenia: ''
    });

    const navigate = useNavigate();
    const [mensaje, setMensaje] = useState('');

    const handleChange = (e) => {
        setFormData({
            ...formData,
            [e.target.name]: e.target.value,
        });
    };

    const handleSubmit = async (e) => {
        e.preventDefault();

        if (!formData.email || !formData.contrasenia) {
            setMensaje('Todos los campos son obligatorios');
            return;
        }

        try {
            const response = await LoginUser({
                // Le mando los datos como los espera el LoginVM.
                Email: formData.email,
                Contrasenia: formData.contrasenia
            })

            // Si el login es exitoso, la respuesta debería contener el token JWT.
            const { token, refreshToken } = response.data;

            // Guardo el token completo.
            localStorage.setItem('token', JSON.stringify(token));
            localStorage.setItem('refreshToken', refreshToken);

            // Decodifico el token para obtener la información del usuario (id y rol).
            const decodedToken = jwtDecode(token);

            //Busca el token en el claim "nameidentifier" o en "sub" (dependiendo de cómo lo hayas configurado en el backend). Same para rol.
            const userId = decodedToken["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"] || decodedToken.sub;
            const userRol = decodedToken["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] || decodedToken.role;

            // Guardo el id y el rol en localStorage para usarlos en otras partes de la aplicación.
            localStorage.setItem('userId', userId);
            console.log(userRol)
            localStorage.setItem('userRol', JSON.stringify(userRol));

            setMensaje('Login exitoso');

            navigate('/'); // Redirige al usuario a la página principal después del login exitoso. FUTURO: Al HOME/INDEX.
        }
        catch(error) {
            console.error('Error en el login', error);
            if (error.response && error.response.data) {
                setMensaje(error.response.data.message || 'Error en el login');
            } else {
                setMensaje('Error en la conexión, intentá de nuevo');
            }
        }
    };

    return (
        <div className="login-form-container">
            <div className="logo-container">
                <img src={logoSportify} alt="Sportify Logo" className="form-logo" />
            </div>
            <h2>Iniciar Sesión</h2>

            {mensaje && (
                <div style={{ 
                    padding: '12px', 
                    marginBottom: '20px', 
                    textAlign: 'center',
                    fontWeight: '600',
                    fontSize: '14px',
                    color: mensaje.includes('exitoso') ? '#ffffff' : '#ff4a4a',
                    backgroundColor: mensaje.includes('exitoso') ? '#336518' : 'rgba(255, 74, 74, 0.1)',
                    border: mensaje.includes('exitoso') ? 'none' : '1px solid #ff4a4a',
                    borderRadius: '6px'
                }}>
                    {mensaje}
                </div>
            )}

            <form onSubmit={handleSubmit}>
                <div className="form-group">
                    <label htmlFor="email">Correo Electrónico</label>
                    <input 
                        type="email" 
                        id="email" 
                        name="email" 
                        value={formData.email} 
                        onChange={handleChange}
                        placeholder="ejemplo@sportify.com"
                    />
                </div>

                <div className="form-group">
                    <label htmlFor="contrasenia">Contraseña</label>
                    <input 
                        type="password" 
                        id="contrasenia" 
                        name="contrasenia" 
                        value={formData.contrasenia} 
                        onChange={handleChange}
                        placeholder="••••••••"
                    />
                </div>

                <button type="submit" className="btn-submit">Ingresar</button>
            </form>
            
            <p className="switch-auth">
                ¿No tenés cuenta? <span onClick={() => navigate('/registro')}>Registrate acá</span>
            </p>
        </div>
    );
};

export default FormularioLogin;