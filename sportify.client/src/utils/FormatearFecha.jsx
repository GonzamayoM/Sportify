
export const formatearFecha = (fecha) => {
        return fecha
            ?.split('T')[0]
            .split('-')
            .reverse()
            .join('/');
}