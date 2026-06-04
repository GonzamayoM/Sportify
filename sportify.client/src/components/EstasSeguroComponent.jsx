export default function EstasSeguroComponent({advertencia, onCancelar, onConfirmar, confirmar}){
    
    
    return(
        <div className="cartel-fondo-oscuro">
            <div className="cartel-modal">
                <h3>¡Atención!</h3>
                <p>{advertencia}</p>

                <div className="cartel-botones">
                    <button
                        className="btn-cancelar"
                        onClick={onCancelar}
                    >
                        Cancelar
                    </button>
                    <button
                        className="btn-confirmar"
                        onClick={onConfirmar}
                    >
                        {confirmar}
                    </button>
                </div>
            </div>
        </div>
    )
}