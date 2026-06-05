import axios from "axios";

const apiBaseUrl = "/api";

export const api = axios.create({
  baseURL: apiBaseUrl,
  headers: {
    "Content-Type": "application/json",
  },
});

const getStoredToken = () => {
  const storedToken = localStorage.getItem('token');

  if (!storedToken) {
    return null;
  }

  try {
    return JSON.parse(storedToken);
  } catch {
    return storedToken;
  }
};

// Agregamos un interceptor para incluir el token en cada solicitud
api.interceptors.request.use(config => { // config es un objeto que contiene todo lo que tiene la petición actual.
      const token = getStoredToken();
      if (token) {
        // Se lo inyectamos en las cabeceras HTTP como Bearer Token
        config.headers.Authorization = `Bearer ${token}`; // Bearer + token es el estándar que exige el back en .NET para validar la seguridad y los roles.
      }
      return config; // Deja que la petición siga su viaje al servidor, ahora ya 'inyectada' con el token.

    }, error => {
      return Promise.reject(error);
    }
);
// Interceptor de respuesta. Este es el que se encarga de detectar si el token expiró (401) y pedir uno nuevo usando el refresh token.
api.interceptors.response.use(
    (response) => response, // Si el servidor responde con un estado exitoso, el interceptor no hace nada y deja pasar la rta limpia.
    async (error) => {
      const originalRequest = error.config; // Caso contrario (rt con error) se guarda el request original por si hay que intentarlo más adelante.

      if (error.response && error.response.status === 401 && !originalRequest._retry) { // 401 -> Unauthorized, osea que el token ya no es válido.
        originalRequest._retry = true; // Evitamos bucles infinitos de reintentos

        try {
          const refreshToken = localStorage.getItem('refreshToken');

          // Si no existe un refresh token, entonces el user nunca se logueó o ya cerró sesión.
          if (!refreshToken) {
            cerrarSesionForzado(); // Rompe la ejecución.
            return Promise.reject(error);
          }

          // Llamamos al backend para pedir nuevos tokens. 
          // IMPORTANTE: Usamos 'axios' directo y NO 'api' para que no use el interceptor viejo y cause conflicto.
          // Post al endponint del back mandándole el refreshToken viejo para pedir tokens nuevos
          const response = await axios.post(`${apiBaseUrl}/auth/refresh-user`, {
            refreshToken: refreshToken
          });

          if (response.status === 200) { // Si el back acepta el refresh token.
            const { token, refreshToken: nuevoRefreshToken } = response.data;

            // Actualizamos el localStorage con el nuevo par de tokens
            localStorage.setItem('token', token);
            if (nuevoRefreshToken) {
              localStorage.setItem('refreshToken', nuevoRefreshToken);
            }

            // Le ponemos el nuevo token a la petición que originalmente había fallado
            originalRequest.headers['Authorization'] = `Bearer ${token}`;

            // Volvemos a ejecutar la petición original y devolvemos su resultado
            return api(originalRequest);
          }
        } catch (refreshError) {
          console.error('El Refresh Token también expiró o falló. Forzando logout.', refreshError);
          cerrarSesionForzado();
          return Promise.reject(refreshError);
        }
      }

      // Si es cualquier otro error (400, 404, 500, etc.), lo dejamos pasar para que lo maneje el catch de tu componente
      return Promise.reject(error);
    }
);

// Función auxiliar para limpiar la basura del localStorage si todo falla
const cerrarSesionForzado = () => {
  localStorage.removeItem('token');
  localStorage.removeItem('refreshToken');
  localStorage.removeItem('userId');
  localStorage.removeItem('userRol');

  // Redirección directa al login
  window.location.href = '/login';
};