import { Routes, Route } from "react-router-dom";
import IndexPuto from "@/pages/IndexPuto.jsx";
import PerfilPage from "@/pages/PerfilPage.jsx";

const AppRoutes = () => {
    return (
      <Routes>
        <Route path="/" element={<IndexPuto />}/>
        <Route path={"/perfil"} element={<PerfilPage />}/>
      </Routes>
    );
  }; 
  
export default AppRoutes;