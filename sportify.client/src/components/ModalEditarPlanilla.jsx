
import { useEffect, useState } from "react";
import '../assets/styles/ModalEditarPlanilla.css';

export default function ModalEditarPlanilla({onClose, onUpdate}) {

    const [planillaInputValue, setPlanillaInputValue] = useState(null);

    
    let generalError = "";
    const notify = () => toast.error(`${generalError}`, {theme:"colored"});

    const actualizarPlanilla = (e) => {
    
        const file = e.target.files[0];
        if(!file) return;

        const allowedExtensions = ['pdf', 'jpg', 'png'];
        const fileExtension = file.name.split('.').pop().toLowerCase();
        if (!allowedExtensions.includes(fileExtension)) {
            generalError = "Archivo no permitido. Solo se permiten archivos PDF, PNG y JPG.";
            notify();
            return;
        }

        setPlanillaInputValue(file)
    }

    const handleSubmit = (e) => {
        e.preventDefault();
        if(planillaInputValue === null) {
            generalError = "No se ha seleccionado ningún archivo. Por favor, elija un archivo para subir.";
            notify();
            return;
        }
        const allowedExtensions = ['pdf', 'jpg', 'png'];
        const fileExtension = planillaInputValue.name.split('.').pop().toLowerCase();
        if (!allowedExtensions.includes(fileExtension)) {
            generalError = "Archivo no permitido. Solo se permiten archivos PDF, PNG y JPG.";
            notify();
            return;
        }
        onUpdate(planillaInputValue);
    };

    return (
        <div className="modal-overlay-editar-perfil" onClick={() => onClose()}>
            <div className="modal-content-editar-perfil" onClick={(e) => e.stopPropagation()}>
                <form className="editar-perfil-form" onSubmit={handleSubmit}>
                    <div className="editar-campos-container">
                        <div className="editar-planilla-container">
                            <label htmlFor="planilla" className="planilla-label">Seleccionar certificado medico</label>
                            <input
                                type="file"
                                id="planilla"
                                className="planilla-input"
                                accept=".pdf, .jpg, .png"
                                onChange={(e) => actualizarPlanilla(e)}
                            />
                        </div>
                    </div>
                    <div className="editar-botones-container">
                        <button type="button" className="cancel" onClick={() => {setPlanillaInputValue(null); onClose()}}>Cancelar</button>
                        <button type="submit" className="submit">Guardar</button>
                    </div>
                    
                
                </form>
                
            </div>
        </div>
    )

}