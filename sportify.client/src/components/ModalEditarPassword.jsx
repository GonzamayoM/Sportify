
import { useEffect, useState } from "react";
import {toast} from 'react-toastify';
import '../assets/styles/ModalEditarPassword.css';

export default function ModalEditarPassword({onClose, onUpdate}) {

    const [formValue, setFormValue] = useState({ password: "", passwordConfirm: ""});
    
    const [error, setError] = useState({ password: "", passwordConfirm: ""});

    const [isSubmitting, setIsSubmitting] = useState(false);

    const [showPassword, setShowPassword] = useState(false);
    const [showConfirmPassword, setShowConfirmPassword] = useState(false);

    let generalError = "";
    const notify = () => toast.error(`${generalError}`, {theme:"colored"});

    //async??
    const handleChange = (e) => {
        setFormValue({
                ...formValue,
                [e.target.name]: e.target.value
            });
    
        let inputValue = e.target.value;
        let errorMessage = '';

        if (e.target.name == "password" && inputValue.length < 6) {
            errorMessage = "La contraseña debe tener al menos 6 caracteres";
        }

        // fijarse si poner && formValue.password.length > 0
        if (e.target.name == 'passwordConfirm' && inputValue != formValue.password){
            errorMessage = "Las nuevas contraseñas ingresadas no coinciden";
        }

        // configura el estado de los errores según el que corresponda a cada campo del form
        // usando prevError evita errores por a-sincronicidad
        setError((prevError) => ({
            ...prevError,
            [e.target.name]: errorMessage,
        }));
        
    };

     // handleSubmit maneja el envío del forms
    const handleSubmit = async (e) => {

        e.preventDefault();

        const hasErrors = Object.values(error).some((err) => err !== "");

        if (formValue.password.length === 0 || formValue.passwordConfirm.length === 0){
            generalError ="No puede enviar el formulario con campos vacíos";
            notify();
            return;
        }

        if (hasErrors) {
            generalError = "No puede enviar el formulario con errores";
            notify();
            return;
        }

        setIsSubmitting(true);
        onUpdate(formValue.password, formValue.passwordConfirm);
    }

    return (
        <div className="modal-overlay-editar-perfil" onClick={() => onClose()}>
            <div className="modal-content-editar-perfil" onClick={(e) => e.stopPropagation()}>
                <form className="editar-perfil-form" onSubmit={handleSubmit}>
                    <div className="editar-campos-container">
                        <div className="editar-contrasenia-container">
                            <label htmlFor="password" className="password-label">Nueva contraseña:</label>
                            <div className="input-eye-container">
                                <input
                                    type={showPassword ? "text" : "password"}
                                    id="password"
                                    className="password-input"
                                    name="password"
                                    value={formValue.password}
                                    onChange={handleChange}
                                />
                                { formValue.password && 
                                                    <button
                                                        type="button"
                                                        className="eye-button-password"
                                                        onClick={() => setShowPassword(prev => !prev)}
                                                        >
                                                    {showPassword ? (<i class="bi bi-eye-slash"></i>) : (<i class="bi bi-eye"></i>)}
                                                    </button>
                                                    }
                            </div>
                            
                            {error.password && <p className="error-password">{error.password}</p>}

                        </div>

                        <div className="editar-contrasenia-container">
                            <label htmlFor="passwordConfirm" className="password-label">Repetir nueva contraseña:</label>
                            <div className="input-eye-container">
                                <input
                                    type={showConfirmPassword ? "text" : "password"}
                                    id="passwordConfirm"
                                    className="password-input"
                                    name="passwordConfirm"
                                    value={formValue.passwordConfirm}
                                    onChange={handleChange}
                                />
                                { formValue.passwordConfirm && 
                                                    <button
                                                        type="button"
                                                        className="eye-button-password"
                                                        onClick={() => setShowConfirmPassword(prev => !prev)}
                                                        >
                                                    {showConfirmPassword ? (<i class="bi bi-eye-slash"></i>) : (<i class="bi bi-eye"></i>)}
                                                    </button>
                                                    }
                            </div>
                            
                            {error.passwordConfirm && <p className="error-password">{error.passwordConfirm}</p>}

                        </div>

                    </div>
                    <div className="editar-botones-container">
                        <button type="button" className="cancel" onClick={onClose}>Cancelar</button>
                        <button type="submit" className="submit" disabled={isSubmitting}>
                            {isSubmitting ? "Guardando..." : "Guardar"}
                        </button>
                    </div>
                    
                
                </form>
                
                
            </div>
        </div>
    )

}