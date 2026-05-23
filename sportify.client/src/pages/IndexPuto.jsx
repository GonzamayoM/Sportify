import React from 'react';
import { useNavigate } from 'react-router-dom';

export default function IndexPuto() {
  const navigate = useNavigate();

  return (
    // Envolvemos todo en un solo div principal
    <div className="IndexPuto" style={{ textAlign: "center", marginTop: "50px" }}>
      <h1>¡Hello world!</h1>
      <p>Bienvenido al índice básico</p>
      
      {/* Botón que navega a la clase hardcodeada con ID 1 */}
      <button 
        onClick={() => navigate("/editar-Clase/2")}
        style={{ padding: "10px 20px", cursor: "pointer" }}
      >
        Ir a Editar Clase 2
      </button>
      <button onClick={() => navigate("/CrearClase")}
      style={{ padding: "10px 20px", cursor: "pointer" }}
      >
        Crear Clase
      </button>
    </div>
  );
}
