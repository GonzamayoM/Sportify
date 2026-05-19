import { useState } from "react";
import {createClass, getCronograma} from "@/services/apiService.jsx";

export default function IndexPuto() {

  const [clases, setClases] = useState([])
    console.log(clases)

  async function loadClases() {
    try {
      let clases = await getCronograma();
      setClases(clases.data);
    }
    catch (error) {
      console.log(error);
    }
  }

  async function postUsuario() {
    try {
      await createClass();
    }
    catch (error) {
      console.log(error);
    }
  }
  
  return (
      <div>
        <button onClick={() => loadClases()}>
          <span>WACHOOOOOO</span>
        </button>
        <button onClick={() => postUsuario()}>
          <span>POST</span>
        </button>
      </div>
  );
}
