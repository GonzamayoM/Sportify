const FormularioRegistroUsuario = () => {
    const [formData, setFormData] = useState({
        nombre: '',
        apellido: '',
        correo: '',
        contraseña: '',
        confirmarContraseña: '',
        planilla: '',
        genero: '',
        fechaNacimiento: ''
    });

    const handleChange = (e) => {
        setFormData({
            ...formData,
            [e.target.name]: e.target.value,
        });
    }

    const [error, setError] = useState({})

    const validate = () => {
        let newErrors = {};
        if(!formData.nombre) newErrors.nombre = 'El nombre es requerido';
        if(!formData.apellido) newErrors.apellido = 'El apellido es requerido';
        if(!formData.correo) newErrors.correo = 'El correo es requerido';
        if(!formData.contraseña) newErrors.contraseña = 'La contraseña es requerida';
        if(formData.contraseña !== formData.confirmarContraseña) newErrors.confirmarContraseña = 'Las contraseñas no coinciden';
        if(!formData.planilla) newErrors.planilla = 'La planilla es requerida';
        if(!formData.genero) newErrors.genero = 'El género es requerido';
        if(!formData.fechaNacimiento) newErrors.fechaNacimiento = 'La fecha de nacimiento es requerida';
        if(formData.contraseña && formData.contraseña.length < 6) newErrors.contraseña = 'La contraseña debe tener al menos 6 caracteres';

        setError(newErrors);
        return Object.keys(newErrors).length === 0; // Retorna true si no hay errores, false si hay errores.
    }

    const [success, setSuccess] = useState('')
    const [serverError, setServerError] = useState('')

    const handleSubmit = async (e) => {
        e.preventDefault(); // Evita que la página se recargue al enviar el formulario.

        if(validate()) {
            console.log(formData);
            const response = await fetch('http://localhost:8080/api/usuarios', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify(formData),
            })   

            if(response.ok) {
                setSuccess('Usuario creado con éxito!')
            } else {
                setServerError('Algo salió mal, intentá de nuevo')
            }
        }
    }

    return (
        <div className="container mt-5">
            <h2>Registro de Usuario</h2>
            {success && <div className="alert alert-success">{success}</div>}
            {serverError && <div className="alert alert-danger">{serverError}</div>}
            <form onSubmit={handleSubmit}>
                {/* Campos del formulario */}
                <div className="mb-3">
                    <label htmlFor="nombre" className="form-label">Nombre</label>
                    <input type="text" className={`form-control ${error.nombre ? 'is-invalid' : ''}`} id="nombre" name="nombre" value={formData.nombre} onChange={handleChange} />
                    {error.nombre && <div className="invalid-feedback">{error.nombre}</div>}
                </div>
                {/* Repetir para los demás campos... */}
                <button type="submit" className="btn btn-primary">Registrar</button>
            </form>
        </div>

    )


}
