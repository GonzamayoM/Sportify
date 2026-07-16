import CrearClase from "../pages/CrearClase";
import EditarClase from "../pages/EditarClase";
import ListarClases from "../pages/ListarClases";
import { Routes, Route } from "react-router-dom";
import PagarRestoPage from "../pages/PagarRestoPage.jsx";
import PagoConTarjetaPage from "../pages/PagoConTarjetaPage.jsx";
import PagoConMpPage from "../pages/PagoConMp.jsx";
import ListarEliminadas from "../pages/ListarEliminadas.jsx";
import ListarClasesReales from "../pages/ListarClasesReales.jsx";
import FormularioRegistroUsuario from '../pages/FormularioRegistroUsuario';
import FormularioLogin from '../pages/FormularioLogin';
import Logout from '../pages/Logout';
import Home from '../pages/Home';
import CronogramaPage from "@/pages/CronogramaPage.jsx";
import PerfilPage from "@/pages/PerfilPage.jsx";
import ProfePerfilPage from "@/pages/ProfePerfilPage.jsx";
import UsuariosPage from "@/pages/UsuariosPage.jsx";
import EditarClaseReal from "@/pages/EditarClaseReal.jsx";
import PasarAsistencia from "@/pages/PasarAsistencia.jsx";
import FormularioCrearProfesor from "../pages/FormularioCrearProfesor.jsx";
import ClasesProfesor from "../pages/ClasesProfesor.jsx";
import ReseniaComponente from "@/components/ReseniaComponente.jsx";
import ListarClasesRealesEliminadas from "../pages/ListarClasesRealesEliminadas.jsx";
<<<<<<< Updated upstream
import UsuariosXClase from "@/components/UsuariosXClaseComponent.jsx";
import CajaResenia from "@/components/CajaReseniaComponente.jsx";
=======
import EstadisticasPage from "../pages/EstadisticasPage.jsx";
>>>>>>> Stashed changes


const AppRoutes = () => {
    return (
      <Routes>
          <Route path="/" element={<Home/>}/>
          <Route path="/registro" element={<FormularioRegistroUsuario/>}/>
          <Route path="/login" element={<FormularioLogin/>}/>
          <Route path="/logout" element={<Logout/>}/>
          <Route path={"/cronograma"} element={<CronogramaPage/>}/>
          <Route path="/CrearClase" element={<CrearClase/>}/>
          <Route path="/editar-clase/:id" element={<EditarClase />} />
          <Route path="/listar-clases" element={<ListarClases />} />
          <Route path={"/perfil"} element={<PerfilPage />}/>
          <Route path={"/perfil-profe"} element={<ProfePerfilPage />}/>
          <Route path="/PagarResto" element={<PagarRestoPage/>}/>
          <Route path="/PagoConTarjeta" element={<PagoConTarjetaPage/>}/>
          <Route path="/PagoConMp" element={<PagoConMpPage/>}/>
          <Route path="/listar-eliminadas" element={<ListarEliminadas/>}/>
          <Route path={"/usuarios"} element={<UsuariosPage />}/>
          <Route path="/listar-clasesReales" element={<ListarClasesReales />} />
          <Route path="/editar-claseReal/:id" element={<EditarClaseReal />} />
          <Route path="/pasarAsistencia" element={<PasarAsistencia/>}></Route>
          <Route path="/registro-profe" element={<FormularioCrearProfesor/>}/>
          <Route path="/clases-profesor" element={<ClasesProfesor/>}/>
          <Route path="/resenias/nueva/:claseId" element={<ReseniaComponente />} />  
          <Route path="/listar-clasesRealesEliminadas" element={<ListarClasesRealesEliminadas />} />
<<<<<<< Updated upstream
          <Route path="/listar-datos-usuarios-x-clase/:idClase" element={<UsuariosXClase />} />
=======
          <Route path="/estadisticas" element={<EstadisticasPage/>}/>
>>>>>>> Stashed changes
      </Routes>
    );
  }; 
  
export default AppRoutes;