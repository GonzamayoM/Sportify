import { Routes, Route } from "react-router-dom";
import IndexPuto from "../pages/IndexPuto.jsx";
import PagarRestoPage from "../pages/PagarRestoPage.jsx";
import PagoConTarjetaPage from "../pages/PagoConTarjetaPage.jsx";
import PagoConMpPage from "../pages/PagoConMp.jsx";


const AppRoutes = () => {
    return (
      <Routes>
        <Route path="/" element={<IndexPuto/>}/>
        <Route path="/PagarResto" element={<PagarRestoPage/>}/>
        <Route path="/PagoConTarjeta" element={<PagoConTarjetaPage/>}/>
        <Route path="/PagoConMp" element={<PagoConMpPage/>}/>
      </Routes>
    );
  };
  
export default AppRoutes;