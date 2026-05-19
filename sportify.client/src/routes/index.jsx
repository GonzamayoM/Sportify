import { Routes, Route } from "react-router-dom";
import IndexPuto from "@/pages/IndexPuto.jsx";
import CronogramaPage from "@/pages/CronogramaPage.jsx";

const AppRoutes = () => {
    return (
      <Routes>
          <Route path="/" element={<IndexPuto/>}/>
          <Route path={"/cronograma"} element={<CronogramaPage/>}/>
      </Routes>
    );
  };
  
export default AppRoutes;