import React from 'react';
import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { BrowserRouter } from 'react-router-dom';

import Layout from './layouts/Layout.jsx';
import AppRoutes from './routes/index.jsx';

import 'bootstrap-icons/font/bootstrap-icons.css'
import 'bootstrap/dist/css/bootstrap.min.css';

//Futuro
import './assets/styles/General.css';
//import './assets/styles/Root.css';


createRoot(document.getElementById('root')).render(
    <BrowserRouter>
        <Layout>
            <AppRoutes />
        </Layout>
    </BrowserRouter>
)

// FUNCIONAMIENTO BASICO:
// <BrowserRouter> Habilita en enrutamiento de React
// Layout envuelve todas las paginas con un mismo header, navbar y footer
// A Layout le mandamos como hijo <AppRoutes>, que va a ser el main
// <AppRoutes> Segun la ruta de la URL retorna una pagina u otra.

// BACKEND
// Para conectarnos con el backend usamos Axios
// Un re lore, investiguen, pero se tiene que utilizar funciones asincronas para hacer llamadas
// En services/apiService colocamos todos los llamados del endpoint. Si quieren podemos dividir las apis
// por archivos para q esten mas organizados.
// En api/api.jsx hay una constante que simplemente nos ahorra tener q crear a cada rato el llamado.
// Tambien podemos interceptar los llamados antes de enviarlo al backend, o los retornos antes de devolverlo a las Pages.
