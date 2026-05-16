import IndexPuto from "../pages/IndexPuto";
import CrearClase from "../pages/CrearClase";
import { Routes, Route } from "react-router-dom";

const AppRoutes = () => {
    return (
      <Routes>
        <Route path="/" element={<IndexPuto/>}/>
        <Route path="/CrearClase" element={<CrearClase/>}/>
      </Routes>
    );
  };
  
export default AppRoutes;