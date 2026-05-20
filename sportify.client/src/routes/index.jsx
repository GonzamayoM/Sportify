import { Routes, Route } from "react-router-dom";
import FormularioRegistroUsuario from '../pages/FormularioRegistroUsuario';
import IndexPuto from '../pages/IndexPuto';
//importar mi index, futuro.

const AppRoutes = () => {
    return (
      <Routes>
        <Route path="/" element={<IndexPuto/>}/>
        <Route path="/registro" element={<FormularioRegistroUsuario/>}/>
      </Routes>
    );
  };
  
export default AppRoutes;