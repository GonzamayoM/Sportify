

export default function PerfilPage (){

    const [usuario, setUsuario] = useState(null);

    const [historial, setHistorial] = useState([]);

    const [filtro, setFiltro] = useState("todas");

    const [claseSeleccionada, setClaseSeleccionada] = useState(null);

    const [showModalPerfil, setShowModalPerfil] = useState(false);

    const [showModalPassword, setShowModalPassword] = useState(false);

    useEffect(() => {
        getPerfil();
        getHistorial();
    }, []);

    async function getPerfil() {

        try {

            let res = await getPerfilUsuario();

            setUsuario(res.data);

        }
        catch(e) {
            console.log(e);
        }
    }

    
}