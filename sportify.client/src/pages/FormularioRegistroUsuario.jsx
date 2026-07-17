import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { Registrar } from '../services/apiService';
import '../assets/styles/FormularioRegistroUsuario.css';
import logoSportify from '../assets/img/logoSportify.png';

import { FiEye, FiEyeOff } from 'react-icons/fi';

import DatePicker from 'react-datepicker';
import 'react-datepicker/dist/react-datepicker.css';
// Opcional: para poner el calendario en español
import { registerLocale } from 'react-datepicker';
import es from 'date-fns/locale/es';
registerLocale('es', es);

const FormularioRegistroUsuario = () => {
    const [formData, setFormData] = useState({
        nombre: '',
        apellido: '',
        correo: '',
        contraseña: '',
        confirmarContraseña: '',
        planilla: null,
        genero: '',
        fechaNacimiento: '',
        aceptaTerminos: false
    });

    const [archivoInvalido, setArchivoInvalido] = useState(false);

    const [mostrarTerminos, setMostrarTerminos] = useState(false);

    const [mostrarContraseña, setMostrarContraseña] = useState({
        contraseña: false,
        confirmarContraseña: false
    });

    // Función para alternar la visibilidad de las contraseñas.
    const toggleMostrarContraseña = (campo) => {
        setMostrarContraseña(prevState => ({
            ...prevState,
            [campo]: !prevState[campo]
        }))
    };

    const navigate = useNavigate();

    // estado para mostrar mensajes
    const [mensaje, setMensaje] = useState('');

    //Para manejar los cambios en los campos del formulario.
    const handleChange = (e) => {
        const { name, value, type, checked } = e.target;

        setFormData(prevData => ({
            ...prevData,
            // Si el input es un checkbox, se lee 'checked', si es texto, lee 'value'
            [name]: type === 'checkbox' ? checked : value,
        }));
    };
    
    //Para manejar los cmabios del certificado/planilla.
    const handleFileChange = (e) => {
        const selectedFile = e.target.files[0]; // Obtenemos el primer archivo seleccionado.
        if (!selectedFile) return;

        //Validación de la extensión del archivo.
        const allowedExtensions = ['.pdf', '.png', '.jpg'];
        const fileExtension = selectedFile.name.substring(selectedFile.name.lastIndexOf('.')).toLowerCase();
        if (!allowedExtensions.includes(fileExtension)) {
            //setMensaje('Archivo no permitido. Solo se permiten PDF, PNG y JPG.');
            setArchivoInvalido(true);
            return;
        }

        //Si el archivo es válido, lo guardamos en el estado.
        setArchivoInvalido(false);
        setFormData({...formData, planilla: selectedFile});
    };

    const validate = () => {
        let newErrors = {};

        if (archivoInvalido) {
            setMensaje('Archivo no permitido. Solo se permiten PDF, PNG y JPG.');
            return false;
        }

        if(!formData.nombre || !formData.apellido || !formData.correo || !formData.contraseña || !formData.confirmarContraseña || !formData.planilla || !formData.genero || !formData.fechaNacimiento) {
            setMensaje('Todos los campos son obligatorios');
            return false;
        }

        if(!formData.aceptaTerminos) {
            setMensaje('Debes aceptar los términos y condiciones para registrarte')
            return false;
        }

        if (formData.contraseña !== formData.confirmarContraseña) {
            setMensaje('Las contraseñas no coinciden');
            return false;
        }

        if (formData.contraseña.length < 6) {
            setMensaje('La contraseña debe tener al menos 6 caracteres.');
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

        if (formData.fechaNacimiento) {
            // Forzamos parseo en hora local (igual que en el DatePicker) para evitar desfasajes de UTC
            const fechaNacimiento = new Date(formData.fechaNacimiento + 'T00:00:00');
            const hoy = new Date();
        
            // Calculamos la fecha límite exacta de hace 12 años
            const fechaLimite = new Date(hoy.getFullYear() - 12, hoy.getMonth(), hoy.getDate());
        
            // Si la fecha de nacimiento es posterior (mayor) a la fecha límite, es menor de 12
            if (fechaNacimiento > fechaLimite) {
                setMensaje('Debes tener al menos 12 años para registrarte.');
                return false;
            }
        }

        setMensaje('');
        return true;
    };

    const handleSubmit = async (e) => {
        e.preventDefault();

        console.log("Datos al enviar:", formData);

        if (validate()) {
            const dataToSend = new FormData(); // Creo el FormData que entiende .NET.

            dataToSend.append('Nombre', formData.nombre);
            dataToSend.append('Apellido', formData.apellido);
            dataToSend.append('Email', formData.correo);
            dataToSend.append('Contrasenia', formData.contraseña);
            dataToSend.append('ContraseniaConfirmada', formData.confirmarContraseña);
            dataToSend.append('Genero', formData.genero);
            dataToSend.append('Planilla', formData.planilla); // Agrego el archivo al FormData.

            if (formData.fechaNacimiento) {
                // Convierte el "YYYY-MM-DD" en una fecha reconocible universalmente por .NET
                const fechaLimpia = new Date(formData.fechaNacimiento).toISOString().split('T')[0];
                dataToSend.append('Nacimiento', fechaLimpia);
            } else {
                dataToSend.append('Nacimiento', '');
            }

            try {
                const response = await Registrar(dataToSend);
                setMensaje('Usuario creado con éxito!');
                navigate('/login'); // Redirijo al login después de un registro exitoso
            }
            catch (error) {
                console.error('Error en el registro:', error);

                // Si el backend responde con un error controlado (ej: "El email ya está registrado.")
                if (error.response && error.response.data) {
                    setMensaje(error.response.data.message || 'Algo salió mal, intentá de nuevo');
                } else {
                    // Si es un error de red puro o el servidor está caído
                    setMensaje('Error de conexión, intentá de nuevo');
                }
            }
        }
    };

    return (
        <div className="registrar-usuario-form">
            <div className="logo-container">
                <img src={logoSportify} alt="Sportify Logo" className="form-logo" />
            </div>
            <h2>Registro de Usuario</h2>

            {/* Mostramos el mensaje general si tiene texto */}
            {mensaje && (
                <div style={{ 
                    padding: '12px', 
                    marginBottom: '20px', 
                    textAlign: 'center',
                    fontWeight: '600',
                    fontSize: '14px',
                    color: mensaje.includes('éxito') ? '#ffffff' : '#ff4a4a',
                    backgroundColor: mensaje.includes('éxito') ? '#336518' : 'rgba(255, 74, 74, 0.1)',
                    border: mensaje.includes('éxito') ? 'none' : '1px solid #ff4a4a',
                    borderRadius: '6px'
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
                    <div style={{ position: 'relative', display: 'flex', alignItems: 'center' }}>
                        <input 
                            type={mostrarContraseña.contraseña ? "text" : "password"} 
                            id="contraseña" 
                            name="contraseña"
                            placeholder='Debe tener como minimo 6 caracteres' 
                            value={formData.contraseña} 
                            onChange={handleChange}
                            style={{ width: '100%', paddingRight: '40px' }} // Espacio para que el ojo no pise el texto
                        />
                        <button
                            type="button"
                            onClick={() => toggleMostrarContraseña('contraseña')}
                            style={{
                                position: 'absolute',
                                right: '10px',
                                background: 'none',
                                border: 'none',
                                cursor: 'pointer',
                                color: '#666',
                                display: 'flex',
                                alignItems: 'center'
                            }}
                        >
                        {mostrarContraseña.contraseña ? <FiEye size={20} /> : <FiEyeOff size={20} />}                        </button>
                    </div>
                </div>

                {/* Campo: Confirmar Contraseña */}
                <div className="form-group">
                    <label htmlFor="confirmarContraseña">Confirmar Contraseña</label>
                    <div style={{ position: 'relative', display: 'flex', alignItems: 'center' }}>
                        <input 
                            type={mostrarContraseña.confirmarContraseña ? "text" : "password"} 
                            id="confirmarContraseña" 
                            name="confirmarContraseña" 
                            value={formData.confirmarContraseña} 
                            onChange={handleChange}
                            style={{ width: '100%', paddingRight: '40px' }}
                        />
                        <button
                            type="button"
                            onClick={() => toggleMostrarContraseña('confirmarContraseña')}
                            style={{
                                position: 'absolute',
                                right: '10px',
                                background: 'none',
                                border: 'none',
                                cursor: 'pointer',
                                color: '#666',
                                display: 'flex',
                                alignItems: 'center'
                            }}
                        >
                            {mostrarContraseña.confirmarContraseña ? <FiEye size={20} /> : <FiEyeOff size={20} />}
                        </button>
                    </div>
                </div>

                {/* Campo: Planilla (Archivo) */}
                <div className="form-group">
                    <label htmlFor="planilla">Certificado médico</label>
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
                        <option value="1">Masculino</option> {/* Mapea a Genero.masculino */}
                        <option value="0">Femenino</option>  {/* Mapea a Genero.femenino */}
                        <option value="2">Otro</option>      {/* Mapea a Genero.otro */}
                    </select>
                </div>

                {/* Campo: Fecha de Nacimiento */}
                <div className="form-group">
                    <label htmlFor="fechaNacimiento">Fecha de Nacimiento</label>
                    <DatePicker
                        selected={formData.fechaNacimiento ? new Date(formData.fechaNacimiento + 'T00:00:00') : null}
                        onChange={(date) => {
                            if (date) {
                                const formatoFecha = date.toISOString().split('T')[0]; 
                                setFormData({ ...formData, fechaNacimiento: formatoFecha });
                            } else {
                                setFormData({ ...formData, fechaNacimiento: '' });
                            }
                        }}
                        dateFormat="dd/MM/yyyy"
                        locale="es"
                        placeholderText="Seleccioná tu fecha"
                        showMonthDropdown
                        showYearDropdown
                        dropdownMode="select"

                        maxDate={new Date()} // Hoy es el límite absoluto.

                        yearDropdownItemNumber={100} // Mostrar 100 años en el dropdown (ajustable según necesidades)

                        // En lugar de readOnly, bloqueamos el teclado manualmente
                        onKeyDown={(e) => {
                            if (e.key !== 'Tab' && e.key !== 'Backspace') {
                                e.preventDefault();
                            }
                        }}
                    />
                </div>

                {/*Campo: Aceptar términos y condiciones*/}
                <div className="checkbox-group">
                    <label className="checkbox-container" htmlFor="aceptaTerminos">
                        {/* El input real (lo vamos a volver invisible) */}
                        <input 
                            type="checkbox" 
                            id="aceptaTerminos"
                            name="aceptaTerminos" 
                            checked={!!formData.aceptaTerminos} 
                            onChange={handleChange}
                        />
                        {/* El checkbox falso que nosotros dibujamos */}
                        <span className="checkmark"></span>
                        
                        {/* El texto */}
                        <span className="checkbox-text">
                            Acepto los{' '}
                            <span 
                                className="terms-link"
                                onMouseEnter={() => setMostrarTerminos(true)}
                                onMouseLeave={() => setMostrarTerminos(false)}
                            >
                                términos y condiciones
                            </span>
                        </span>
                    </label>

                    {/* El Tooltip que aparece en el hover */}
                    {mostrarTerminos && (
                        <div className="tooltip-terminos">
                            <strong>Términos y Condiciones de Sportify:</strong><br/><br/>
                            Confirmo que mi certificado médico es válido y que estoy en condiciones de salud aptas para entrenar. Asumo la responsabilidad de mi bienestar físico durante las clases.
                        </div>
                    )}
                </div>

                <button type="submit" className="btn-submit">Registrar</button>
            </form>
        </div>
    );
        
};
    
export default FormularioRegistroUsuario;


