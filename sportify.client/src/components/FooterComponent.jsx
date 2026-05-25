import '../assets/styles/Footer.css'
import React from "react";
import { FaInstagram, FaEnvelope, FaWhatsapp } from 'react-icons/fa'
import miLogo from '../assets/img/imageSportify.png';
import { useNavigate } from 'react-router-dom';

function Footer() {
   
    const navigate = useNavigate(); 
    
    const anioactual = new Date().getFullYear();
    
    return (
        <footer className="footer-container"> 
            <div className='footer-content'> 
                <button className='footer-logo' onClick={() => navigate('/')}>
                    <img src={miLogo} className="icono-sportify" alt="LogoSportify"/>
                </button>
                
                <div className="footer-socials">
                    {/* 2. Cambiamos los <a> internos por <span> */}
                    <a href="https://instagram.com/sportifylaplata" target="_blank" rel="noopener noreferrer" className="social-link1">
                       <span className='letra'>sportifylaplata </span><FaInstagram />
                    </a>
                    
                    <a href="mailto:SportifyLaPlata@gmail.com" target="_blank" rel="noopener noreferrer" className="social-link2">
                       <span className='letra'>SportifyLaPlata@gmail.com </span><FaEnvelope />
                    </a>
                    
                    <a href="https://wa.me/5492215681203" target="_blank" rel="noopener noreferrer" className="social-link3">
                       <span className='letra'>+54 9 221 568-1203 </span><FaWhatsapp />
                    </a>
                </div>
            </div>
            
            <div className="footer-copyright">
                <p>&copy; {anioactual} Sportify. Todos los derechos reservados.</p>
            </div>
        </footer>
    );
}

export default Footer;