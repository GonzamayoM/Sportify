import '../assets/styles/Header.css'
import sportify from '../assets/img/sportify.png'
import { useNavigate } from 'react-router';
import {useState} from 'react';
import {NavLink} from 'react-router-dom';

function Header(){
	
	const [isLoggued, setIsLoggued] = useState(localStorage.getItem("token"));
	const navigate = useNavigate();
	
	// Esperando a sistema de autentificacion con roles para diferenciar las navbars
	
	return(
		<header>
			<img className={"logo"} src={sportify} alt="Logo del gimnasio"/>
			<h1 className={"header-sportify-h1"} onClick={() => navigate("/")} >
				<span className={"header-sport"}>Sport</span>
				<span className={"header-ify"}>ify</span>
			</h1>
			<nav className={"nav"}>
			{isLoggued ? 
				<>
					<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/register"}>
						Registrarse
					</NavLink>
					<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/login"}>
						Iniciar Sesion
					</NavLink>
				</>
				: 
				<>
					<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/perfil"}>
						Ver Perfil
					</NavLink>
					<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/cronograma"}>
						Ver Cronograma
					</NavLink>
					<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/logout"}>
						Cerrar Sesion
					</NavLink>
				</>
			}
			</nav>
		</header>
		
	)
}

export default Header;
