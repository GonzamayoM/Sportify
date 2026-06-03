import '../assets/styles/Header.css'
import sportify from '../assets/img/sportify.png'
import {useState, useEffect} from 'react'
import { useNavigate } from 'react-router';
import {useLocalStorage} from '@uidotdev/usehooks';
import {NavLink} from 'react-router-dom';

function Header(){
/*	const [rol, setRol] = useState('');*/
	const [rol, setRol] = useLocalStorage('userRol', "");
	const [nav, setNav] = useState(<></>);
	const navigate = useNavigate();


	useEffect(() => {
		
		if (rol === "usuario")
			setNav(<>
				<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/perfil"}>
					Ver Perfil
				</NavLink>
				<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/cronograma"}>
					Ver Cronograma
				</NavLink>
				<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/logout"}>
					Cerrar Sesion
				</NavLink>
			</>)
		else if (rol === "admin")
			setNav(<>
				<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/CrearClase"}>
					Crear Clases
				</NavLink>
				<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/listar-clases"}>
					Ver Clases
				</NavLink>
				<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"listar-eliminadas"}>
					Clases Eliminadas
				</NavLink>
				<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/usuarios"}>
					Usuarios
				</NavLink>
				<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/logout"}>
					Cerrar Sesion
				</NavLink>
			</>)
		else setNav(<>
				<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/registro"}>
					Registrarse
				</NavLink>
				<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/login"}>
					Iniciar Sesion
				</NavLink>
			</>)
		
	}, [rol]);
	
	// Esperando a sistema de autentificacion con roles para diferenciar las navbars
	
	return(
		<header>
			<div>
				<img className={"logo"} src={sportify} alt="Logo del gimnasio"/>
				<h1 className={"header-sportify-h1"} onClick={() => navigate("/")} >
					<span className={"header-sport"}>Sport</span>
					<span className={"header-ify"}>ify</span>
				</h1>
			</div>
			<nav className={"nav"}>
				{nav}
			</nav>
		</header>
		
	)
}

export default Header;
