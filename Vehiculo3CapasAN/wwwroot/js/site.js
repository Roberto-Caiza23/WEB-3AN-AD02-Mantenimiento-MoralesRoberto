// Interacción visual con SweetAlert2. Los datos siguen guardándose en SQL Server.
document.addEventListener("DOMContentLoaded", () => {
    if (window.mensajeExito) {
        Swal.fire({ icon: "success", title: window.mensajeExito, timer: 2500, showConfirmButton: false });
    }
    if (window.mensajeError) {
        Swal.fire({ icon: "error", title: "No se pudo completar la acción", text: window.mensajeError });
    }

    // Confirmación antes de eliminar (formularios con la clase form-eliminar)
    document.querySelectorAll("form.form-eliminar").forEach(form => {
        form.addEventListener("submit", evento => {
            evento.preventDefault();
            Swal.fire({
                icon: "warning",
                title: form.dataset.mensaje || "¿Desea eliminar este registro?",
                text: "Esta acción no se puede deshacer.",
                showCancelButton: true,
                confirmButtonText: "Sí, eliminar",
                cancelButtonText: "Cancelar",
                confirmButtonColor: "#dc3545"
            }).then(resultado => {
                if (resultado.isConfirmed) form.submit();
            });
        });
    });
});
