import { Routes, Route } from "react-router-dom";
import IndexPuto from "@/pages/IndexPuto.jsx";
import PerfilPage from "@/pages/PerfilPage.jsx";
import UsuariosPage from "@/pages/UsuariosPage.jsx";

const AppRoutes = () => {
    return (
      <Routes>
        <Route path="/" element={<IndexPuto />}/>
        <Route path={"/perfil"} element={<PerfilPage />}/>
        <Route path={"/usuarios"} element={<UsuariosPage />}/>
      </Routes>
    );
  }; 
  
export default AppRoutes;