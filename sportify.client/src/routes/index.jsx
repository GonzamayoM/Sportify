import { Routes, Route } from "react-router-dom";
import IndexPuto from "../pages/IndexPuto";

const AppRoutes = () => {
    return (
      <Routes>
        <Route path="/" element={<IndexPuto />}/>
      </Routes>
    );
  };
  
export default AppRoutes;