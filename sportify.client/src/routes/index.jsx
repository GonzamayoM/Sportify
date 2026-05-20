import { Routes, Route } from "react-router-dom";
import IndexPuto from "../pages/IndexPuto";
import PagarDeuda from "../pages/PagarDeuda";



const AppRoutes = () => {
    return (
      <Routes>
        <Route path="/" element={<IndexPuto/>}/>
        <Route path="/PagarDeuda" element={<PagarDeuda/>}/>
      </Routes>
    );
  };
  
export default AppRoutes;