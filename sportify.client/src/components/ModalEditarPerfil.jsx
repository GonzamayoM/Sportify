import { toast } from 'react-toastify';
import { useEffect, useState } from "react";
import '../assets/styles/ModalEditarPerfil.css';

export default function ModalEditarPerfil({nombre, apellido, onClose, onUpdate}) {

    const [nombreNuevo, setNombreNuevo] = useState(nombre);
    const [apellidoNuevo, setApellidoNuevo] = useState(apellido);

    
    let generalError = "";
    const notify = () => toast.error(`${generalError}`, {theme:"colored"});

    const handleSubmit = (e) => {
        e.preventDefault();
        if(nombreNuevo.trim() === '' || apellidoNuevo.trim() === '') {
            generalError = "El nombre y el apellido no pueden estar vacíos";
            notify();
            return;
        }
        onUpdate(nombreNuevo, apellidoNuevo);
    };

    return (
        <div className="modal-overlay-editar-perfil" onClick={() => onClose()}>
            <div className="modal-content-editar-perfil" onClick={(e) => e.stopPropagation()}>
                <form className="editar-perfil-form" onSubmit={handleSubmit}>
                    <div className="editar-campos-container">
                        <div className="editar-nombre-container">
                            <label htmlFor="nombre" className="nombre-label">Nombre:</label>
                            <input
                                type="text"
                                id="nombre"
                                className="nombre-input"
                                value={nombreNuevo}
                                onChange={(e) => setNombreNuevo(e.target.value)}
                            />
                        </div>
                        <div className="editar-apellido-container">
                            <label htmlFor="apellido" className="apellido-label">Apellido:</label>
                            <input
                                type="text"
                                id="apellido"
                                className="apellido-input"
                                value={apellidoNuevo}
                                onChange={(e) => setApellidoNuevo(e.target.value)}
                            />
                        </div>
                    </div>
                    <div className="editar-botones-container">
                        <button type="button" className="cancel" onClick={onClose}>Cancelar</button>
                        <button type="submit" className="submit">Guardar</button>
                    </div>
                    
                
                </form>
                
                
            </div>
        </div>
    )

}