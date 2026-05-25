// Importar el Nav-bar, Header y Footer!!!
import { useNavigate } from 'react-router-dom';
import '../assets/styles/Home.css';
// Imágenes.
import funcional1 from '../assets/img/funcional1.jpg';
import PersonaCelu1 from '../assets/img/PersonaCelu1.webp';
import personas1 from '../assets/img/personas1.jpg';
import pilates1 from '../assets/img/pilates1.jpg';
import pilatesPersonas from '../assets/img/pilatesPersonas.webp';
import sede1 from '../assets/img/sede1.jpg';
import sede2 from '../assets/img/sede2.jpg';
import yogaPersonas from '../assets/img/yogaPersonas.jpg';
import yogaPersonas2 from '../assets/img/yogaPersonas2.avif';
import funcional2 from '../assets/img/funcional2.jpg';

const Home = () => {
  const navigate = useNavigate();

  return (
    <div className="home-container">
        
        {/* Futuro: acá va el <NavBar /> o <Header /> */}

        {/* CONTENIDO PRINCIPAL (Tu sección) */}
        <main className="home-main-content">
            
            {/* 1. SECCIÓN HERO: Título motivador y botones */}
            <section className="hero-section">
                <div className="hero-content">
                    <h1>ES HOY.</h1>
                    <h2>Entrená en un lugar que te motiva de verdad.</h2>
                    <p> Cada persona que entrena en Sportify es parte de una comunidad que entrena, se motiva, y crece. Promovemos un estilo de vida activo y saludable, ofreciendo espacios modernos, atención personalizada y atención personalizada.</p>
                    <h2><strong>#EXPERIENCIA SPORTIFY</strong></h2>
                    
                    {/* Contenedor para las 5 estrellas (lo manejamos después en CSS) */}
                    <div className="stars-container">⭐⭐⭐⭐⭐</div>
                </div>
                <div className="hero-images-group">
                  <img src={sede1} alt="Entrenamiento Sportify" className="home-img img-cover" />
                  <img src={sede2} alt="Entrenamiento Sportify" className="home-img img-cover" />
                </div>
            </section>

            {/* 2. SECCIÓN: ¿Quiénes Somos? */}
            <section id="quienes-somos" className="about-section">
                <h1>¿Quiénes Somos?</h1>
                <div className="about-container">
                    {/* Linea separadora de color entre el título quienes somos y el texto de respuesta.*/}
                    <p>Somos un centro deportivo oriundo de la ciudad de La Plata, que busca dar soluciones de bienestar integral, contando con el equipamiento más novedoso del mercado, horarios flexibles, profesores presentes, y con beneficios exlusivos adicionales.</p>
                    <p>Sportify es un gimnasio que siempre te da más. Por ello, proyectamos un crecimiento sostenido y ordenado, con nuestra sede para brindar mayor comodidad para los socios y profesores, respetando la calidad del servicio y el buen entorno de trabajo.</p>
                </div>
                <div className="hero-image-container">
                  <img src={personas1} alt="Entrenamiento Sportify" className="home-img img-contain" />
                </div>
            </section>

            {/* 3. SECCIÓN: App y botones */}
            <section id="app" className="app-section">
                <h1>Página web de Sportify</h1>
                <div className="app-content">
                    <p>Más que un gimnasio, Sportify es una experiencia. Nuestros socios tienen acceso a una cuenta especial en la página que les permite ver el cronograma, reservar clases, enterarse de las novedades, gestionar el abono, y mucho más.</p>
                    <h2>¿Ya tenés una cuenta?</h2>
                    <div className="app-buttons">
                        <button onClick={() => navigate('/registro')} className="btn-primary">
                            Registrate!
                        </button>
                        <button onClick={() => navigate('/login')} className="btn-secondary">
                            Iniciar Sesión
                        </button>
                    </div>
                </div>
            </section>


            {/* 4. SECCIÓN: Información de las Clases */}
            <section id="clases" className="classes-section">
                <h1>Nuestras Clases</h1>
                <div className="classes-grid">
                    <article className="class-card">
                        <h3>Funcional</h3>
                        <p>Son entrenamientos que mejoran la fuerza, la agilidad y el movimiento a través de ejercicios multiarticulares. Nuestros profesores planifican tu rutina, y la adaptan a vos.</p>
                        <div className="hero-images-group">
                          <img src={funcional1} alt="Entrenamiento Sportify" className="home-img" />
                          <img src={funcional2} alt="Entrenamiento Sportify" className="home-img" />
                        </div>

                    </article>
                    <article className="class-card">
                        <h3>Yoga</h3>
                        <p>A través de posturas, respiración y meditación, buscamos el bienestar integral, la flexibilidad, la fuerza y la reducción del estrés.</p>
                        <div className="hero-images-group">
                          <img src={yogaPersonas} alt="Entrenamiento Sportify" className="home-img" />
                          <img src={yogaPersonas2} alt="Entrenamiento Sportify" className="home-img" />
                        </div>
                    </article>
                    <article className="class-card">
                        <h3>Pilates</h3>
                        <p>Los profes de Sportify te guían, y adaptan y supervisan tu entrenamiento, combinando fuerza muscular, control mental, respiración y relajación.</p>
                        <div className="hero-images-group">
                          <img src={pilates1} alt="Entrenamiento Sportify" className="home-img" />
                          <img src={pilatesPersonas} alt="Entrenamiento Sportify" className="home-img" />
                        </div>
                    </article>
                </div>
            </section>

            {/* 5. SECCIÓN: Beneficios de la Membresía */}
            <section id="beneficios" className="benefits-section">
                <h2>Beneficios Sportify</h2>
                <p>Siendo socio de Sportify tenés acceso a la membresía; nuestro esquema de suscripción mensual que te brinda</p>
                <ul className="benefits-list">
                    <li>Acceso a todas las clases de una disciplina que elijas (en un día y horario pautados), durante un mes.</li>
                    <li>Prioridad en las listas de espera de las clases.</li>
                    <li>Descuentos en los pagos.</li>
                    <li>Cupones de clases a favor.</li>
                </ul>
            </section>

            {/* 6. SECCIÓN: Contactanos */}
            <section id="contacto" className="contact-section">
                <h2>Contactanos</h2>
                <div className="contact-info">
                    <p><strong>Es hoy</strong>. Conocé más sobre nosotros en nuestro {' '}
                        {/* enlace a insta */}
                        <a 
                            href="https://www.instagram.com/sportifylaplata/" 
                            target="_blank" 
                            rel="noopener noreferrer"
                            className="instagram-link"
                        >
                            instagram
                        </a>
                        , o escribinos a +54 9 2215 68-1203, o a sportifylaplata@gmail.com  </p>
                </div>
                <div className="hero-image-container">
                   <img src={PersonaCelu1} alt="Entrenamiento Sportify" className="home-img img-contain" />
                </div>
            </section>

        </main>

        {/* Futuro: acá va el <Footer /> */}
    </div>
  );
  
};

export default Home;
