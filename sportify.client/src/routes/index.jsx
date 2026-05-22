import { Routes, Route } from "react-router-dom";
import FormularioRegistroUsuario from '../pages/FormularioRegistroUsuario';
import FormularioLogin from '../pages/FormularioLogin';
import IndexPuto from '../pages/IndexPuto';
//importar mi index, futuro.

const AppRoutes = () => {
    return (
      <Routes>
        <Route path="/" element={<IndexPuto/>}/>
        <Route path="/registro" element={<FormularioRegistroUsuario/>}/>
        <Route path="/login" element={<FormularioLogin/>}/>
      </Routes>
    );
  };
  
export default AppRoutes;