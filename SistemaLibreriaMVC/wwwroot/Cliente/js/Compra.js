// Mostrar/ocultar datos de tarjeta
document.querySelectorAll('input[name="metodoPago"]').forEach(radio => {
    radio.addEventListener('change', function() {
        document.getElementById('datosTarjeta').style.display = 
            this.value === '2' ? 'block' : 'none';
    });
});

// Actualizar cantidad
async function actualizarCantidad(itemId, cambio) {
    const input = document.getElementById(`cantidad-${itemId}`);
    let nuevaCantidad = parseInt(input.value) + cambio;
    
    if (nuevaCantidad < 1) return;
    
    input.value = nuevaCantidad;
    await actualizarItemCarrito(itemId, nuevaCantidad);
    location.reload(); // Recargar para actualizar totales
}

async function actualizarCantidadInput(itemId) {
    const input = document.getElementById(`cantidad-${itemId}`);
    await actualizarItemCarrito(itemId, parseInt(input.value));
    location.reload(); // Recargar para actualizar totales
}

async function actualizarItemCarrito(itemId, cantidad) {
    try {
        const response = await fetch(`/Carrito/ActualizarCantidad?idItem=${itemId}&cantidad=${cantidad}`, {
            method: 'POST',
            headers: {
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
            }
        });
        
        if (!response.ok) {
            throw new Error('Error al actualizar cantidad');
        }
    } catch (error) {
        console.error('Error:', error);
        Toastify({
            text: "Error al actualizar cantidad: " + error.message,
            duration: 3000,
            gravity: "top",
            position: "right",
            backgroundColor: "linear-gradient(to right, #ff5f6d, #ffc371)",
        }).showToast();
    }
}

// Eliminar item
async function eliminarItem(itemId) {
    try {
        const response = await fetch(`/Carrito/EliminarItem/${itemId}`, {
            method: 'DELETE',
            headers: {
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
            }
        });
        
        if (response.ok) {
            Toastify({
                text: "Producto eliminado del carrito",
                duration: 3000,
                gravity: "top",
                position: "right",
                backgroundColor: "linear-gradient(to right, #00b09b, #96c93d)",
            }).showToast();
            location.reload();
        }
    } catch (error) {
        console.error('Error:', error);
        Toastify({
            text: "Error al eliminar producto: " + error.message,
            duration: 3000,
            gravity: "top",
            position: "right",
            backgroundColor: "linear-gradient(to right, #ff5f6d, #ffc371)",
        }).showToast();
    }
}

// Finalizar compra
document.getElementById('btnFinalizarCompra').addEventListener('click', async function() {
    const metodoPago = document.querySelector('input[name="metodoPago"]:checked').value;
    const provincia = document.getElementById('provincia').value;
    const canton = document.getElementById('canton').value;
    const distrito = document.getElementById('distrito').value;
    const direccionExacta = document.getElementById('direccionExacta').value;
    
    if (!provincia || !canton || !distrito || !direccionExacta) {
        Toastify({
            text: "Por favor complete todos los datos de envío",
            duration: 3000,
            gravity: "top",
            position: "right",
            backgroundColor: "linear-gradient(to right, #ff5f6d, #ffc371)",
        }).showToast();
        return;
    }
    
    if (metodoPago === '2') {
        const nombreTarjeta = document.getElementById('nombreTarjeta').value;
        const numeroTarjeta = document.getElementById('numeroTarjeta').value;
        const expiracionTarjeta = document.getElementById('expiracionTarjeta').value;
        const cvvTarjeta = document.getElementById('cvvTarjeta').value;
        
        if (!nombreTarjeta || !numeroTarjeta || !expiracionTarjeta || !cvvTarjeta) {
            Toastify({
                text: "Por favor complete todos los datos de la tarjeta",
                duration: 3000,
                gravity: "top",
                position: "right",
                backgroundColor: "linear-gradient(to right, #ff5f6d, #ffc371)",
            }).showToast();
            return;
        }
    }
    
    const direccionCompleta = `${direccionExacta}, ${document.getElementById('distrito').options[document.getElementById('distrito').selectedIndex].text}, 
                             ${document.getElementById('canton').options[document.getElementById('canton').selectedIndex].text}, 
                             ${document.getElementById('provincia').options[document.getElementById('provincia').selectedIndex].text}`;
    
    try {
        const response = await fetch('/Carrito/CrearCompra', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded',
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
            },
            body: `direccion=${encodeURIComponent(direccionCompleta)}&idMetodoPago=${metodoPago}`
        });
        
        if (response.ok) {
            window.location.href = '/Compra/Confirmacion';
        } else {
            const error = await response.json();
            Toastify({
                text: error.message || 'Error al procesar la compra',
                duration: 3000,
                gravity: "top",
                position: "right",
                backgroundColor: "linear-gradient(to right, #ff5f6d, #ffc371)",
            }).showToast();
        }
    } catch (error) {
        console.error('Error:', error);
        Toastify({
            text: 'Error al procesar la compra: ' + error.message,
            duration: 3000,
            gravity: "top",
            position: "right",
            backgroundColor: "linear-gradient(to right, #ff5f6d, #ffc371)",
        }).showToast();
    }
});

// Inicializar al cargar la página
document.addEventListener('DOMContentLoaded', function() {
    // Cargar provincias si es necesario
});