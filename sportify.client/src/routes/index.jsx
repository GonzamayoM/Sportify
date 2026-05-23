import IndexPuto from "../pages/IndexPuto";
import CrearClase from "../pages/CrearClase";
import EditarClase from "../pages/EditarClase";
import ListarClases from "../pages/ListarClases";
import { Routes, Route } from "react-router-dom";
import Footer from "../components/FooterComponent";
import "../Style/index.css"

const AppRoutes = () => {
    return (
      <div className="indice">
        <main className="rutas">
      <Routes>
        <Route path="/" element={<IndexPuto/>}/>
        <Route path="/CrearClase" element={<CrearClase/>}/>
        <Route path="/editar-clase/:id" element={<EditarClase />} />
        <Route path="/listar-clases" element={<ListarClases />} />
      </Routes>
      </main>
      <footer />
      </div>
    );
  };
  
export default AppRoutes;