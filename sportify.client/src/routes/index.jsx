import { Routes, Route } from "react-router-dom";
import FormularioRegistroUsuario from '../pages/FormularioRegistroUsuario';
import FormularioLogin from '../pages/FormularioLogin';
import Home from '../pages/Home';

const AppRoutes = () => {
    return (
      <Routes>
        <Route path="/" element={<Home/>}/>
        <Route path="/registro" element={<FormularioRegistroUsuario/>}/>
        <Route path="/login" element={<FormularioLogin/>}/>
      </Routes>
    );
  };
  
export default AppRoutes;