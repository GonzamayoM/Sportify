import { Routes, Route } from "react-router-dom";
import FormularioRegistroUsuario from '../pages/FormularioRegistroUsuario';
import FormularioLogin from '../pages/FormularioLogin';
import Logout from '../pages/Logout';
import Home from '../pages/Home';

const AppRoutes = () => {
    return (
      <Routes>
        <Route path="/" element={<Home/>}/>
        <Route path="/registro" element={<FormularioRegistroUsuario/>}/>
        <Route path="/login" element={<FormularioLogin/>}/>
        <Route path="/logout" element={<Logout/>}/>
      </Routes>
    );
  };
  
export default AppRoutes;