const FormularioRegistroUsuario = () => {
    const [formData, setFormData] = useState({
        nombre: '',
        apellido: '',
        correo: '',
        contraseña: '',
        confirmarContraseña: '',
        planilla: '',
        genero: '', //Quiero que sea seleccionable
        fechaNacimiento: '' // Idem.
    });

    const [Mensaje, setMensaje] = useState('') // Lo voy a usar para comunicarme con el usuario.

    const handleChange = (e) => {
        setFormData({
            ...formData,
            [e.target.name]: e.target.value,
        });
    }

    // const [error, setError] = useState({})

    const validate = () => {
        // Validaciones básicas.
        if(!formData.nombre) setMensaje= 'El nombre es requerido';
        //seguir con lo de setMensaje
        if(!formData.apellido) newErrors.apellido = 'El apellido es requerido';
        if(!formData.correo) newErrors.correo = 'El correo es requerido';
        if(!formData.contraseña) newErrors.contraseña = 'La contraseña es requerida';
        if(formData.contraseña !== formData.confirmarContraseña) newErrors.confirmarContraseña = 'Las contraseñas no coinciden';
        if(!formData.planilla) newErrors.planilla = 'La planilla es requerida';
        if(!formData.genero) newErrors.genero = 'El género es requerido';
        if(!formData.fechaNacimiento) newErrors.fechaNacimiento = 'La fecha de nacimiento es requerida';

        //Otras validaciones (nro caracteres contra, extensión planilla)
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
            const response = await fetch('http://localhost:8080/usuarios', {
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


    //acá muestro los errores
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

                    <label htmlFor="apellido" className="form-label">Apellido</label>
                    <input type="text" className={`form-control ${error.apellido ? 'is-invalid' : ''}`} id="apellido" name="apellido" value={formData.apellido} onChange={handleChange} />
                    {error.apellido && <div className="invalid-feedback">{error.apellido}</div>}

                    <label htmlFor="email" className="form-label">Email</label>
                    <input type="text" className={`form-control ${error.email ? 'is-invalid' : ''}`} id="email" name="email" value={formData.email} onChange={handleChange} />
                    {error.email && <div className="invalid-feedback">{error.email}</div>}

                    <label htmlFor="contraseña" className="form-label">Contraseña</label>
                    <input type="text" className={`form-control ${error.contrasenia ? 'is-invalid' : ''}`} id="contraseña" name="contraseña" value={formData.contraseña} onChange={handleChange} />
                    {error.contraseña && <div className="invalid-feedback">{error.contraseña}</div>}

                    <label htmlFor="confirmarContraseña" className="form-label">ConfirmarContraseña</label>
                    <input type="text" className={`form-control ${error.confirmarContraseña ? 'is-invalid' : ''}`} id="confirmarContraseña" name="confirmarContraseña" value={formData.confirmarContraseña} onChange={handleChange} />
                    {error.confirmarContraseña && <div className="invalid-feedback">{error.email}</div>}

                    <label htmlFor="planilla" className="form-label">Planilla</label>
                    <input type="text" className={`form-control ${error.planilla ? 'is-invalid' : ''}`} id="planilla" name="planilla" value={formData.planilla} onChange={handleChange} />
                    {error.planilla && <div className="invalid-feedback">{error.planilla}</div>}

                    <label htmlFor="genero" className="form-label">Genero</label>
                    <input type="text" className={`form-control ${error.genero ? 'is-invalid' : ''}`} id="genero" name="genero" value={formData.genero} onChange={handleChange} />
                    {error.genero && <div className="invalid-feedback">{error.genero}</div>}
                </div>
                {/* Repetir para los demás campos... */}
                <button type="submit" className="btn btn-primary">Registrar</button>
            </form>
        </div>

    )


}
