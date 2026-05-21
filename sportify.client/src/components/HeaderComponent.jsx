import '../assets/styles/Header.css'
import sportify from '../assets/img/sportify.png'
import { useNavigate } from 'react-router';
import {useLocalStorage} from '@uidotdev/usehooks';
import {NavLink} from 'react-router-dom';

function Header(){
	
	const [isLoggued, setIsLoggued] = useLocalStorage("token", null);
	const navigate = useNavigate();
	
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
				{
				isLoggued == null ? 
				<>
					<NavLink className={({isActive}) => isActive ? "header-sportify-button header-sportify-button-active" : "header-sportify-button"} to={"/registro"}>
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
