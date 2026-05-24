import { Routes, Route } from "react-router-dom";
import FormularioRegistroUsuario from '../pages/FormularioRegistroUsuario';
import FormularioLogin from '../pages/FormularioLogin';
import Logout from '../pages/Logout';
import Home from '../pages/Home';
import CronogramaPage from "@/pages/CronogramaPage.jsx";

const AppRoutes = () => {
    return (
      <Routes>
        <Route path="/" element={<Home/>}/>
        <Route path="/registro" element={<FormularioRegistroUsuario/>}/>
        <Route path="/login" element={<FormularioLogin/>}/>
        <Route path="/logout" element={<Logout/>}/>
          <Route path={"/cronograma"} element={<CronogramaPage/>}/>
      </Routes>
    );
  };
  
export default AppRoutes;