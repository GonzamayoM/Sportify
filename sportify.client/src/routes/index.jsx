import { Routes, Route } from "react-router-dom";
//importar mi index, futuro.

const AppRoutes = () => {
    return (
      <Routes>
        <Route path="/" element={<IndexPuto/>}/>
      </Routes>
    );
  };
  
export default AppRoutes;