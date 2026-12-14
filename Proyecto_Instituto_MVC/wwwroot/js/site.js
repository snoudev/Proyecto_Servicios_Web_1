// Marca la sección actual sin reemplazar la navegación normal de los enlaces.
document.querySelectorAll('#menuPrincipal a').forEach(enlace => {
    const destino = new URL(enlace.href).pathname.toLowerCase();
    const actual = window.location.pathname.toLowerCase();
    const seccion = destino.split('/')[1];
    const activo = (actual === '/' && seccion === 'dashboard') ||
        actual.split('/')[1] === seccion;
    if (activo) {
        enlace.classList.add('active');
        enlace.setAttribute('aria-current', 'page');
    }
});

// Filtra solamente los registros que el dashboard recibió del servidor.
const filtroCarrera = document.getElementById('filtroCarrera');
if (filtroCarrera) {
    filtroCarrera.addEventListener('change', () => {
        const carrera = filtroCarrera.value;
        document.querySelectorAll('[data-carrera]').forEach(fila => {
            fila.hidden = carrera !== '' && fila.dataset.carrera !== carrera;
        });
        document.getElementById('sinCarrerasFiltradas').hidden = carrera === '' ||
            document.querySelector('[data-tabla="carreras"]:not([hidden])') !== null;
        document.getElementById('sinActividadFiltrada').hidden = carrera === '' ||
            document.querySelector('[data-tabla="actividad"]:not([hidden])') !== null;
    });
}
