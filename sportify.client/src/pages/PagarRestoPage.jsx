import { useEffect, useState } from "react";
import { getCantClasesAPagar } from "../services/apiService";
import { getClasesAPagar } from "../services/apiService";
import { getPrecioAPagarResto } from "../services/apiService";
import { useNavigate } from "react-router-dom";
import { useLocation } from "react-router-dom";
import PopupComponent from "../components/PopupComponent";
import '../assets/styles/PagarRestoPage.css'

export default function PagarRestoPage() {
  const [cantClasesAPagar, setCantClasesAPagar] = useState(0);
  const [clasesAPagar, setClasesAPagar] = useState([]);
  const [selectedIds, setSelectedIds] = useState([]);
  const [isOpen, setIsOpen] = useState(false);
  const [monto, setMonto] = useState(0);

  const navigate = useNavigate();
  const location = useLocation();

  useEffect(() => {
    const cargarCantidad = async () => {
      try {
        const idUsuario = 1; // esto es temporal, tendria que obtenerlo con lo 
                            // de juli no? preguntale a gonza
        const response = await getCantClasesAPagar(idUsuario);
        
        setCantClasesAPagar(response.data);
      } catch (error) {
        console.error("Error al cargar la cantidad de clases a pagar:", error);
      }
    };
    const cargarClases = async () => {
      try {
        const idUsuario = 1 // provisional 
        const response = await getClasesAPagar(idUsuario);
        // devuelve una lista de  claseReal
        setClasesAPagar(response.data)
      } catch (error){
        console.error("Error al cargar las clases a pagar:", error);
      }
    }

    cargarCantidad();
    cargarClases();
  }, []);

  // se ejecutara cuando cambie algun campo de la checkbox
  const toggle = (id) => {
    // previous representa el array setSelectedIds, con previous podras ver el contenido pero no mutarlo
    // se chequea si id ya esta en la lista, en caso de que sea true, con filter se crea un nuevo array con todos los valores anteriores menos el que se esta evaluando ahora
    // en caso de false, se crea un nuevo array con id al final 
    setSelectedIds((previous) => previous.includes(id) ? previous.filter((x) => x !== id) : [...previous, id]);
    console.log(selectedIds);
  };

  const selectAll = () => {
    // si el tamaño del array selectedIds es igual al de clasesAPagar, significa que ya esta todo seleccionado y hay que deseleccionarlo
    // si no lo es, copiamos los valores de clasesAPagar en selectedIds, efectivamente seleccionando todo
    setSelectedIds((prev) => prev.length === clasesAPagar.length ? [] : clasesAPagar.map((c) => c.id));
    console.log(selectedIds);
  };

  const getMontoAPagar = async () => {
    try {
      const idUsuario = 1; // temporal

      const url = new URLSearchParams();

      selectedIds.forEach(id => url.append("claseRealIds", id));
      url.append("userId", idUsuario);

      const response = await getPrecioAPagarResto(url);
      return response.data;
    }catch (error){
      console.error("Error al obtener el precio a pagar:", error);
      return 0;
    }
  };

  const onClickPagar = async () => {
        console.log(selectedIds);

    const montoCalculado = await getMontoAPagar();

    if (montoCalculado <= 0) {
      return;
    }

    setMonto(montoCalculado);
    setIsOpen(true);
  };

  const irAPagoConMp = () => {
    const operacion = 1; // 1 representa pago de resto

    var pagoTodo = 0;
    if (selectedIds.length == clasesAPagar.length){
      pagoTodo = 1;
    }

    sessionStorage.setItem("paymentFrom", location.pathname);
    sessionStorage.setItem("paymentOp", operacion);
    // aca tambien tendremos que agregar las id seleccionadas imagino, para lo de gonza
    navigate("/PagoConMp", {
      state: {
        selectedIds,
        monto,
        from: location.pathname,
        operacion,
        pagoTodo,
      },
    });
  };

  const irAPagoConTarjeta = () => {
    const operacion = 1; // 1 representa pago de resto

    var pagoTodo = 0;
    if (selectedIds.length == clasesAPagar.length){
      pagoTodo = 1;
    }
    
    sessionStorage.setItem("paymentFrom", location.pathname);
    sessionStorage.setItem("paymentOp", operacion);
    // aca tambien tendremos que agregar las id seleccionadas imagino, para lo de gonza
    navigate("/PagoConTarjeta", {
      state: {
        selectedIds, // clases reales
        monto,
        from: location.pathname,
        operacion,
        pagoTodo,
      },
    });
  };

  // funcion que se llamara al precionar "pagar"
  const handleSubmit = () => {
    // TODO
  };

  const formatearFecha = (fecha) => {
  if (!fecha) return "-";

  const date = new Date(fecha);

  return new Intl.DateTimeFormat("es-AR", {
    day: "2-digit",
    month: "2-digit",
    year: "numeric",
  }).format(date);
};

  return (
    <div className="pagar-resto-page">
      <section  className="titulo-pagina">
        <strong>GESTION DE DEUDAS: Tienes {cantClasesAPagar} clases por pagar </strong>
      </section>
      <section> 
        <h1 className="subtitle">Selecciona las clases que deseas pagar</h1>
        <button className="boton-secundario" onClick={selectAll}>
          {selectedIds.length === clasesAPagar.length ? "Deseleccionar todo" : "Seleccionar todo"}
        </button>
        <div className="tabla-deudas">
          <div className="tabla-encabezado">
            <span className="col check-header">Sel.</span>
            <span className="col nombreActividad">Actividad</span>
            <span className="col precio">Precio</span>
            <span className="col desc">Descripción</span>
            <span className="col fecha">Fecha</span>
          </div>
          <ul className="lista-background">
            {/* c hace referencia a la clase ClaseReal */}
            {clasesAPagar.map((c) => (
              <li key={c.id} className="clase-row">
                <label className="clase-label">
                  <input
                    type="checkbox"
                    checked={selectedIds.includes(c.id)}
                    onChange={() => toggle(c.id)}
                  />
                  <span className="col nombreActividad">{c.nombreActividad}</span>
                  <span className="col precio">{c.precio}</span>
                  <span className="col desc">{c.descripcion ?? `Clase ${c.id}`}</span>
                  <span className="col fecha">{formatearFecha(c.fecha)}</span>
                </label>
              </li>
            ))}
          </ul>
        </div>
        <div>
          <h2 className="cantidad-seleccionada">Clases seleccionadas: {selectedIds.length}</h2> 
        </div>
          {/*TODO: al presionar pagar salta un pop up que te dice el precio total y te pide elegir tarjeta o mp o cancelar*/}
        <button className="boton-principal" onClick={onClickPagar} disabled={selectedIds.length === 0}>
          Pagar
        </button>
        <div>
          <PopupComponent 
            open={isOpen} 
            onClose={()=>setIsOpen(false)} 
            monto={monto}
            onPagoConTarjeta={irAPagoConTarjeta}
            onPagoConMp={irAPagoConMp} >
          </PopupComponent>
        </div>
      </section>
    </div>
  );
}
