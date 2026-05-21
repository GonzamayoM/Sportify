import { useState } from 'react';
import { data, useNavigate } from 'react-router-dom';

const FormularioRegistroUsuario = () => {
    const [formData, setFormData] = useState({
        nombre: '',
        apellido: '',
        correo: '',
        contraseña: '',
        confirmarContraseña: '',
        planilla: null,
        genero: '',
        fechaNacimiento: ''
    });

    const navigate = useNavigate();

    // estado para mostrar mensajes
    const [mensaje, setMensaje] = useState('');

    //Para manejar los cambios en los campos del formulario.
    const handleChange = (e) => {
        setFormData({
            ...formData,
            [e.target.name]: e.target.value,
        });
    };
    
    //Para manejar los cmabios del certificado/planilla.
    const handleFileChange = (e) => {
        const selectedFile = e.target.files[0]; // Obtenemos el primer archivo seleccionado.
        if (!selectedFile) return;

        //Validación de la extensión del archivo.
        const allowedExtensions = ['.pdf', '.png', '.jpg'];
        const fileExtension = selectedFile.name.substring(selectedFile.name.lastIndexOf('.')).toLowerCase();
        if (!allowedExtensions.includes(fileExtension)) {
            setMensaje('Archivo no permitido. Solo se permiten PDF, PNG y JPG.');
            return;
        }

        //Si el archivo es válido, lo guardamos en el estado.
        setFormData({...formData, planilla: selectedFile});
    };

    const validate = () => {
        let newErrors = {};

        if(!formData.nombre || !formData.apellido || !formData.correo || !formData.contraseña || !formData.confirmarContraseña || !formData.planilla || !formData.genero || !formData.fechaNacimiento) {
            setMensaje('Todos los campos son obligatorios');
            return false;
        }

        if (formData.contraseña !== formData.confirmarContraseña) {
            setMensaje('Las contraseñas no coinciden');
            return false;
        }

        if (formData.contraseña.length < 6) {
            setMensaje('La contraseña debe tener al menos 6 caracteres');
            return false;
        }

        const allowedExtensions = ['.pdf', '.png', '.jpg'];
        if (formData.planilla) {
            const fileExtension = formData.planilla.name.substring(formData.planilla.name.lastIndexOf('.')).toLowerCase();
            if (!allowedExtensions.includes(fileExtension)) {
                setMensaje('Archivo no permitido. Solo se permiten PDF, PNG y JPG.');
                return false;
            }
        }

        const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        if (!emailRegex.test(formData.correo)) {
            setMensaje('El formato del correo no es válido (ejemplo: usuario@dominio.com)');
            return false;
        }

        setMensaje('');
        return true;
    };

    const handleSubmit = async (e) => {
        e.preventDefault();

        if (validate()) {
            const dataToSend = new FormData(); // Creo el FormData que entiende .NET.

            dataToSend.append('nombre', formData.nombre);
            dataToSend.append('apellido', formData.apellido);
            dataToSend.append('correo', formData.correo);
            dataToSend.append('contraseña', formData.contraseña);
            dataToSend.append('genero', formData.genero);
            dataToSend.append('fechaNacimiento', formData.fechaNacimiento);
            dataToSend.append('planilla', formData.planilla); // Agrego el archivo al FormData.

            try {
                const response = await fetch('http://localhost:8000/Auth/register-user', {
                    method: 'POST',
                    body: dataToSend, // Envío el FormData directamente.
                });

                if (response.ok) {
                    setMensaje('Usuario creado con éxito!');
                    navigate('/login'); // Redirijo al login después de un registro exitoso.
                } else {
                    setMensaje('Algo salió mal, intentá de nuevo');
                }
            }
            catch (error) {
                console.error('Error:', error);
                setMensaje('Error de conexión, intentá de nuevo');
            }
        }
    };

    return (
        <div className="registrar-usuario-form">
            <h2>Registro de Usuario</h2>

            {/* Mostramos el mensaje general si tiene texto */}
            {mensaje && (
                <div style={{ 
                    padding: '10px', 
                    marginBottom: '15px', 
                    color: mensaje.includes('éxito') ? 'green' : 'red',
                    backgroundColor: mensaje.includes('éxito') ? '#e6f4ea' : '#fce8e6',
                    borderRadius: '4px'
                }}>
                    {mensaje}
                </div>
            )}

            <form onSubmit={handleSubmit}>
                {/* Campo: Nombre */}
                <div className="form-group">
                    <label htmlFor="nombre">Nombre</label>
                    <input 
                        type="text" 
                        id="nombre" 
                        name="nombre" 
                        value={formData.nombre} 
                        onChange={handleChange}
                    />
                </div>

                {/* Campo: Apellido */}
                <div className="form-group">
                    <label htmlFor="apellido">Apellido</label>
                    <input 
                        type="text" 
                        id="apellido" 
                        name="apellido" 
                        value={formData.apellido} 
                        onChange={handleChange}
                    />
                </div>

                {/* Campo: Correo */}
                <div className="form-group">
                    <label htmlFor="correo">Correo</label>
                    <input 
                        type="email" 
                        id="correo" 
                        name="correo" 
                        value={formData.correo} 
                        onChange={handleChange}
                    />
                </div>

                {/* Campo: Contraseña */}
                <div className="form-group">
                    <label htmlFor="contraseña">Contraseña</label>
                    <input 
                        type="password" 
                        id="contraseña" 
                        name="contraseña" 
                        value={formData.contraseña} 
                        onChange={handleChange}
                    />
                </div>

                {/* Campo: Confirmar Contraseña */}
                <div className="form-group">
                    <label htmlFor="confirmarContraseña">Confirmar Contraseña</label>
                    <input 
                        type="password" 
                        id="confirmarContraseña" 
                        name="confirmarContraseña" 
                        value={formData.confirmarContraseña} 
                        onChange={handleChange}
                    />
                </div>

                {/* Campo: Planilla (Archivo) */}
                <div className="form-group">
                    <label htmlFor="planilla">Planilla</label>
                    <input 
                        type="file" 
                        id="planilla" 
                        name="planilla" 
                        accept=".pdf,.png,.jpg,.jpeg" 
                        onChange={handleFileChange} 
                    />
                </div>

                {/* Campo: Género */}
                <div className="form-group">
                    <label htmlFor="genero">Género</label>
                    <select 
                        id="genero" 
                        name="genero" 
                        value={formData.genero} 
                        onChange={handleChange}
                    >
                        <option value="">Seleccioná un género</option>
                        <option value="masculino">Masculino</option>
                        <option value="femenino">Femenino</option>
                        <option value="otro">Otro</option>
                    </select>
                </div>

                {/* Campo: Fecha de Nacimiento */}
                <div className="form-group">
                    <label htmlFor="fechaNacimiento">Fecha de Nacimiento</label>
                    <input 
                        type="date" 
                        id="fechaNacimiento" 
                        name="fechaNacimiento" 
                        value={formData.fechaNacimiento} 
                        onChange={handleChange}
                    />
                </div>

                <button type="submit" className="btn-submit">Registrar</button>
            </form>
        </div>
    );
        
};
    
export default FormularioRegistroUsuario;


