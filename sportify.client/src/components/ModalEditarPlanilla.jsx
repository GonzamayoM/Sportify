
import { useEffect, useState } from "react";
import '../assets/styles/ModalEditarPlanilla.css';
import { toast } from 'react-toastify';

export default function ModalEditarPlanilla({onClose, onUpdate}) {

    const [planillaInputValue, setPlanillaInputValue] = useState(null);

    
    let generalError = "";
    const notify = () => toast.error(`${generalError}`, {theme:"colored"});

    const actualizarPlanilla = (e) => {
    
        const file = e.target.files[0];
        if(!file) return;

        setPlanillaInputValue(file)
    }

    const handleSubmit = (e) => {
        e.preventDefault();
        if(planillaInputValue === null) {
            return;
        }
        const allowedExtensions = ['pdf', 'jpg', 'png'];
        const fileExtension = planillaInputValue.name.split('.').pop().toLowerCase();
        if (!allowedExtensions.includes(fileExtension)) {
            generalError = "Actualizacion de certificado medico negada, se espera una foto o escaneo del certificado médico.";
            notify();
            return;
        }
        onUpdate(planillaInputValue);
    };

    return (
        <div className="modal-overlay-editar-perfil" onClick={() => onClose()}>
            <div className="modal-content-editar-perfil" onClick={(e) => e.stopPropagation()}>
                <form className="editar-perfil-form" onSubmit={handleSubmit}>
                    <div className="editar-campos-container editar-planilla-campos-container">
                        <div className="editar-planilla-container">
                            <label htmlFor="planilla" className="planilla-label">Seleccionar certificado medico</label>
                            <input
                                type="file"
                                id="planilla"
                                required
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