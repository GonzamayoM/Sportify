
import React, { useState , useEffect } from 'react';

export default function CrearClase() {
    const [Clase, setClase] = useState({
        nombreActividad: "",
        descripcion: "",
        precio: "",
        cupo: "",
        dia: "",
        hora: "",
        usuarioId:""
    });
    // estado para mostrar mensajes
    const [mensaje, setMensaje] = useState('');
    // etado para los usuarios que son profesores, es un vector y permite mostrar un dropdown con los profesores disponibles
    const [Profesores, setProfesores] = useState([]); 
    //estados para los dias y actividade, mas facil ya estan definidos
    const [Dias, setDias] = useState(["lunes", "martes", "miércoles", "jueves", "viernes", "sábado", "domingo"]);
    const [Actividad, setActividad] = useState(["Yoga", "Pilates", "Funcional"]);
    //carga los profesores disponibles al vector
    useEffect(() => {
        const getProfesores = async () => {
            try {
                // se conecta con el backend que devuelve los profesores
                const response = await fetch('http://localhost:50199/Profesor'); 
                if (response.ok) {
                    const data = await response.json(); // se obtienen los datos de la respuesta
                    setProfesores(data); // Guardamos los profesores en el estado
                }
            } catch (error) {
                console.error("Error de conexión al cargar profesores.", error);
            }
        };
        getProfesores(); //se llama a la función para cargar los profesores
    }, []);

    // maneja loccambios en los campos del formulario y actualiza el estado de Clase
   const handlechange = async (e) => {
        const { name, value } = e.target; 
        
        // convierte a num los campos que deben ser numéricos (usuarioId, precio, cupo) y solo si el valor no está vacío
        const parsedValue = (name === "usuarioId" || name === "precio" || name === "cupo") && value !== "" 
            ? Number(value) 
            : value;

        setClase(prevState => ({ ...prevState, [name]: parsedValue }));  // Actualiza el estado de Clase con el nuevo valor
    }
    
    // 
    const handleSubmit = async (e) => {
        e.preventDefault();
    
        if (!Clase.nombreActividad || !Clase.descripcion || !Clase.dia || !Clase.hora || !Clase.usuarioId) {
            setMensaje('Por favor, complete todos los campos.');
            return;
        }
        if (Clase.precio <= 0 ) {
            setMensaje('El precio no puede ser negativo.');
            return;
        }
        if (Clase.cupo <= 0 ) {
            setMensaje('El cupo no puede ser negativo.');
            return;
        }
        // validacion de la hora (Para TimeOnly en C#)
    // Este Regex verifica el formato HH:mm en 24 horas (ej. "09:30" o "14:45")
    const regexHora = /^([01]?[0-9]|2[0-3]):[0-5][0-9]$/;
    
    if (!regexHora.test(Clase.hora)) {
        setMensaje('La hora ingresada no es válida. Use el formato HH:MM (ej. 14:30).');
        return;
    }

        try {
            const response = await fetch('http://localhost:50199/api/clase', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: JSON.stringify(Clase),
            });

            // lee la clase 
            const data = await response.json(); 

            if (response.ok) {
                // Mostrar el mensaje de éxito
                setMensaje(data.mensaje); 
                
                // Limpia el formulario
                setClase({
                    nombreActividad: "", descripcion: "", precio: 0, 
                    cupo: 0, dia: "", hora: "", usuarioId: 1
                });
            } else {
                //Mostrar el mensaje de error
                setMensaje(data.mensaje);
            }
        } catch (error) {
            setMensaje('Error de conexión con el servidor.');
        }
    }
    
   return (
        <div>
            {mensaje && (
                <div style={{ padding: '10px', backgroundColor: '#eeeeee', marginBottom: '15px' }}>
                    <strong>{mensaje}</strong>
                </div>
            )}

            <form onSubmit={handleSubmit} style={{ display: 'flex', flexDirection: 'column', gap: '10px', maxWidth: '300px' }}>
                { /* opciones de actividades */ }
                <select name="nombreActividad" value={Clase.nombreActividad} onChange={handlechange} style={{ padding: '5px' }}>
                    <option value="" disabled>Seleccione una actividad...</option>
                    {Actividad.map(act => (
                        <option key={act} value={act}>
                            {act}
                        </option>
                    ))}
                </select>
                <input type="text" placeholder="Descripción" value={Clase.descripcion} onChange={handlechange} name="descripcion" />
                <input type="number" placeholder="Precio" value={Clase.precio} onChange={handlechange} name="precio" />
                <input type="number" placeholder="Cupo" value={Clase.cupo} onChange={handlechange} name="cupo" />
                {/* opciones de dias */}
                <select name="dia" value={Clase.dia} onChange={handlechange} style={{ padding: '5px' }}>
                    <option value="" disabled>Seleccione un día...</option>
                    {Dias.map(dia => (
                        <option key={dia} value={dia}>
                            {dia}
                        </option>
                    ))}
                </select>
                {/* valida el formato de la hora con type="time" para que el usuario solo pueda ingresar horas válidas */}
                <input 
                    type="time" 
                    placeholder="Hora" 
                    value={Clase.hora} 
                    onChange={handlechange} 
                    name="hora" 
                    style={{ padding: '5px' }}
                />
                {/*Dropdown para seleccionar el usuario. Al cambiar, actualiza automáticamente Clase.usuarioId */}
                <select name="usuarioId" value={Clase.usuarioId} onChange={handlechange} style={{ padding: '5px' }}>
                    <option value="" disabled>Seleccione un Profesor</option>
                    {usuarios.map(usuario => (
                        <option key={usuario.id} value={usuario.id}>
                             {usuario.Nombre} {usuario.Apellido}
                        </option>
                    ))}
                </select>
                
                <button type="submit">Crear Clase</button>
            </form>
        </div>
    )
}