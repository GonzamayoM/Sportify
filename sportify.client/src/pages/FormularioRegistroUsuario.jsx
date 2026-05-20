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

    const Navigate = useNavigate();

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
            const response = await fetch('http://localhost:8080/usuarios', {
                method: 'POST',
                body: dataToSend, // Envío el FormData directamente.
            });

            if (response.ok) {
                setMensaje('Usuario creado con éxito!');
                Navigate('/login'); // Redirijo al login después de un registro exitoso.
            } else {
                setMensaje('Algo salió mal, intentá de nuevo');
            }
        }
        catch (error) {
            console.error('Error:', error);
            setMensaje('Error de conexión, intentá de nuevo');
        }
    };

    return (
        <div className="registrar-usuario-form">
            <h2>Registro de Usuario</h2>

            {success && <div className="alert alert-success">{success}</div>}
            {serverError && <div className="alert alert-danger">{serverError}</div>}

            <form onSubmit={handleSubmit}>
                <div className="mb-3">
                    <label htmlFor="nombre" className="form-label">Nombre</label>
                    <input type="text" className={`form-control ${errors.nombre ? 'is-invalid' : ''}`} id="nombre" name="nombre" value={formData.nombre} onChange={handleChange} />
                    {errors.nombre && <div className="invalid-feedback">{errors.nombre}</div>}
                </div>

                <div className="mb-3">
                    <label htmlFor="apellido" className="form-label">Apellido</label>
                    <input type="text" className={`form-control ${errors.apellido ? 'is-invalid' : ''}`} id="apellido" name="apellido" value={formData.apellido} onChange={handleChange} />
                    {errors.apellido && <div className="invalid-feedback">{errors.apellido}</div>}
                </div>

                <div className="mb-3">
                    <label htmlFor="correo" className="form-label">Correo</label>
                    <input type="email" className={`form-control ${errors.correo ? 'is-invalid' : ''}`} id="correo" name="correo" value={formData.correo} onChange={handleChange} />
                    {errors.correo && <div className="invalid-feedback">{errors.correo}</div>}
                </div>

                <div className="mb-3">
                    <label htmlFor="contraseña" className="form-label">Contraseña</label>
                    <input type="password" className={`form-control ${errors.contraseña ? 'is-invalid' : ''}`} id="contraseña" name="contraseña" value={formData.contraseña} onChange={handleChange} />
                    {errors.contraseña && <div className="invalid-feedback">{errors.contraseña}</div>}
                </div>

                <div className="mb-3">
                    <label htmlFor="confirmarContraseña" className="form-label">Confirmar Contraseña</label>
                    <input type="password" className={`form-control ${errors.confirmarContraseña ? 'is-invalid' : ''}`} id="confirmarContraseña" name="confirmarContraseña" value={formData.confirmarContraseña} onChange={handleChange} />
                    {errors.confirmarContraseña && <div className="invalid-feedback">{errors.confirmarContraseña}</div>}
                </div>

                <div className="mb-3">
                    <label htmlFor="planilla" className="form-label">Planilla</label>
                    <input type="text" className={`form-control ${errors.planilla ? 'is-invalid' : ''}`} id="planilla" name="planilla" value={formData.planilla} onChange={handleChange} />
                    {errors.planilla && <div className="invalid-feedback">{errors.planilla}</div>}
                </div>

                <div className="mb-3">
                    <label htmlFor="genero" className="form-label">Género</label>
                    <select className={`form-control ${errors.genero ? 'is-invalid' : ''}`} id="genero" name="genero" value={formData.genero} onChange={handleChange}>
                        <option value="">Seleccioná un género</option>
                        <option value="masculino">Masculino</option>
                        <option value="femenino">Femenino</option>
                        <option value="otro">Otro</option>
                    </select>
                    {errors.genero && <div className="invalid-feedback">{errors.genero}</div>}
                </div>

                <div className="mb-3">
                    <label htmlFor="fechaNacimiento" className="form-label">Fecha de Nacimiento</label>
                    <input type="date" className={`form-control ${errors.fechaNacimiento ? 'is-invalid' : ''}`} id="fechaNacimiento" name="fechaNacimiento" value={formData.fechaNacimiento} onChange={handleChange} />
                    {errors.fechaNacimiento && <div className="invalid-feedback">{errors.fechaNacimiento}</div>}
                </div>

                <button type="submit" className="btn btn-primary">Registrar</button>
            </form>
        </div>
    );
};

export default FormularioRegistroUsuario;