import HeaderComponent from '../components/HeaderComponent.jsx';
import FooterComponent from '../components/FooterComponent.jsx';
import { NavBarComponent } from '../components/NavBarComponent.jsx';

// Layout de todas las paginas. Desde aca se llama al Router y 

const Layout = ({ children }) => {
    return (
      <>
        <HeaderComponent />
        <NavBarComponent/>
        <main className='main'>{children}</main>
        <FooterComponent/>
      </>
    );
  };
  
  export default Layout;