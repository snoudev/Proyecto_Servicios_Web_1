(() => {
const urlBuscar = document.getElementById('formPago').dataset.urlBuscar;
        const urlConfirmar = document.getElementById('formPago').dataset.urlConfirmar;

        const btnBuscar = document.getElementById('btnBuscar');
        const btnRegistrar = document.getElementById('btnRegistrar');
        const btnContinuar = document.getElementById('btnContinuar');

        const seccionAlumno = document.getElementById('seccionAlumno');
        const datosAlumno = document.getElementById('datosAlumno');
        const datosNuevoAlumno = document.getElementById('datosNuevoAlumno');
        const seccionPago = document.getElementById('seccionPago');
        const pagoPendiente = document.getElementById('pagoPendiente');
        const mensajeBusqueda = document.getElementById('mensajeBusqueda');

        let idAlumnoEncontrado = 0;
        let idPagoPendiente = 0;

        function limpiarResultado() {
            idAlumnoEncontrado = 0;
            idPagoPendiente = 0;

            seccionAlumno.hidden = true;
            datosAlumno.hidden = true;
            datosNuevoAlumno.hidden = true;
            seccionPago.hidden = false;
            pagoPendiente.hidden = true;

            btnRegistrar.disabled = true;
            btnContinuar.disabled = true;

            mensajeBusqueda.textContent = '';

            document.getElementById('Nombres').value = '';
            document.getElementById('Apellidos').value = '';
            document.getElementById('Telefono').value = '';
            document.getElementById('Correo').value = '';
            document.getElementById('IdMedioPago').value = '';
        }

        document.getElementById('Documento').addEventListener('input', limpiarResultado);
        document.getElementById('IdTipoDocumento').addEventListener('change', limpiarResultado);

        btnBuscar.addEventListener('click', async () => {
            limpiarResultado();

            const idTipoDocumento = document.getElementById('IdTipoDocumento').value;
            const documento = document.getElementById('Documento').value.trim();

            if (!idTipoDocumento || !documento) {
                mensajeBusqueda.textContent = 'Seleccione el tipo e ingrese el número de documento.';
                return;
            }

            btnBuscar.disabled = true;
            mensajeBusqueda.textContent = 'Buscando alumno...';

            try {
                const url = `${urlBuscar}?idTipoDocumento=${encodeURIComponent(idTipoDocumento)}&documento=${encodeURIComponent(documento)}`;

                const response = await fetch(url);

                if (response.status === 404) {
                    seccionAlumno.hidden = false;
                    datosNuevoAlumno.hidden = false;

                    mensajeBusqueda.textContent = 'No se encontró un alumno con ese documento. Registre sus datos.';

                    validarRegistro();
                    return;
                }

                if (!response.ok) {
                    throw new Error('No se pudo realizar la búsqueda.');
                }

                const resultado = await response.json();
                const alumno = resultado.alumno;
                const pago = resultado.pagoPendiente;

                idAlumnoEncontrado = alumno.idAlumno;

                document.getElementById('nombreAlumno').textContent =
                    `${alumno.nombres} ${alumno.apellidos}`;

                document.getElementById('documentoAlumno').textContent =
                    `${alumno.tipoDocumento}: ${alumno.documento}`;

                document.getElementById('telefonoAlumno').textContent =
                    alumno.telefono || 'No registrado';

                document.getElementById('correoAlumno').textContent =
                    alumno.correo || 'No registrado';

                seccionAlumno.hidden = false;
                datosAlumno.hidden = false;

                if (pago) {
                    idPagoPendiente = pago.idPagoMatricula;

                    document.getElementById('montoPendiente').textContent =
                        Number(pago.monto).toFixed(2);

                    document.getElementById('medioPagoPendiente').textContent =
                        pago.medioPago;

                    document.getElementById('fechaPagoPendiente').textContent =
                        new Date(pago.fechaPago).toLocaleString('es-PE');

                    seccionPago.hidden = true;
                    pagoPendiente.hidden = false;

                    btnContinuar.disabled = false;

                    mensajeBusqueda.textContent = 'Se encontró un alumno con un pago pendiente.';
                } else {
                    mensajeBusqueda.textContent = 'Alumno encontrado. Puede registrar un nuevo pago inicial.';

                    validarRegistro();
                }
            }
            catch (error) {
                mensajeBusqueda.textContent = error.message;
            }
            finally {
                btnBuscar.disabled = false;
            }
        });

        function validarRegistro() {
            const idTipoDocumento = document.getElementById('IdTipoDocumento').value;
            const documento = document.getElementById('Documento').value.trim();
            const idMedioPago = document.getElementById('IdMedioPago').value;

            const nombres = document.getElementById('Nombres').value.trim();
            const apellidos = document.getElementById('Apellidos').value.trim();

            const datosValidos = idTipoDocumento &&
                documento &&
                idMedioPago &&
                (idAlumnoEncontrado > 0 || (nombres && apellidos));

            btnRegistrar.disabled = !datosValidos;
        }

        document.getElementById('IdMedioPago').addEventListener('change', validarRegistro);
        document.getElementById('Nombres').addEventListener('input', validarRegistro);
        document.getElementById('Apellidos').addEventListener('input', validarRegistro);

        btnContinuar.addEventListener('click', () => {
            if (idAlumnoEncontrado <= 0 || idPagoPendiente <= 0)
                return;

            const url = `${urlConfirmar}?idAlumno=${idAlumnoEncontrado}&idPagoMatricula=${idPagoPendiente}`;

            window.location.href = url;
        });
})();
