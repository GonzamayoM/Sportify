import '../assets/styles/Header.css'
import sportify from '../assets/img/sportify.png'
import {useState, useEffect} from 'react'
import {getNombre} from "../services/apiService.jsx"
import {useLocalStorage} from '@uidotdev/usehooks';
import {NavLink} from 'react-router-dom';
import { useNavigate } from 'react-router';
import { TiArrowSortedDown } from "react-icons/ti";

function Header(){
	const [nombre, setNombre] = useState({nombre:"", apellido:""});
	const [rol, setRol] = useLocalStorage('userRol', "");
	const [active, setActive] = useState(false);
	const navigate = useNavigate();


	useEffect(() =>{
		async function fetchNombre(){
			try {
				let nom = await getNombre();
				setNombre(nom.data);
			}
			catch (error){
				console.log(error);
			}
		}
		if (rol)
			fetchNombre();

	}, [rol])
	
	function navbar(){
		if (rol === "usuario")
			return(<>
				<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/cronograma"}>
					Turnos
				</NavLink>
				<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/membresias"}>
					Membresias
				</NavLink>
				<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/perfil"}>
					{nombre.nombre + " " + nombre.apellido}
				</NavLink>
				<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/logout"}>
					Cerrar Sesion
				</NavLink>
			</>)
		else if (rol === "admin")
			return(<>
				<div className={"div-relativo"}>
					<button 
						onBlur={()=> setActive(false)} className={"header-sportify-button"}
						onClick={() => setActive(!active)}>
						Clases <TiArrowSortedDown />
					</button>

					<div onFocus={()=> setActive(true)} className={"header-sportify-clases-container" + (active ? " enabled" : "")}>

						<NavLink
							className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"}
							to={"/CrearClase"}
							onClick={()=>setActive(false)}
						>
							Crear Clases
						</NavLink>
						<NavLink
							className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"}
							to={"/listar-clases"}
							onClick={()=>setActive(false)}
						>
							Clases Cronogramas
						</NavLink>

						<NavLink
							className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"}
							to={"/listar-clasesReales"}
							onClick={()=>setActive(false)}
						>
							Clases Individuales
						</NavLink>

						<NavLink
							className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"}
							to={"listar-eliminadas"}
							onClick={()=>setActive(false)}
						>
							Clases Cronogramas Eliminadas
						</NavLink>
						<NavLink
							className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"}
							to={"listar-clasesRealesEliminadas"}
							onClick={()=>setActive(false)}
						>
							Clases Individuales Eliminadas
						</NavLink>
					</div>
				</div>

				<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/registro-profe"}>
					Crear Profesor
				</NavLink>
				<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/usuarios"}>
					Usuarios
				</NavLink>
				<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/estadisticas"}>
					Estadisticas
				</NavLink>
				<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/logout"}>
					Cerrar Sesion
				</NavLink>
			</>)
		else if (rol === "profe")
			return(<>
				<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/clases-profesor"}>
					Clases asignadas
				</NavLink>
				<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/perfil-profe"}>
					{nombre.nombre + " " + nombre.apellido}
				</NavLink>
				<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/logout"}>
					Cerrar Sesion
				</NavLink>
			</>)
		
		return(<>
				<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/registro"}>
					Registrarse
				</NavLink>
				<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/login"}>
					Iniciar Sesion
				</NavLink>
			</>)
	}
	
	// Esperando a sistema de autentificacion con roles para diferenciar las navbars
	
	return(
		<header>
			<div>
				<img className={"logo"} src={sportify} alt="Logo del gimnasio"/>
				<NavLink className={"header-sportify-boton"} to={"/"} >
					<h1 className={"header-sportify-h1"}>
						<span className={"header-sport"}>Sport</span>
						<span className={"header-ify"}>ify</span>
					</h1>
				</NavLink>
			</div>
			<nav className={"nav"}>
				{navbar()}
			</nav>
		</header>
		
	)
}

export default Header;
