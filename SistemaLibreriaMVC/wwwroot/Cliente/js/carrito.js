document.getElementById('btnAgregarCarrito')?.addEventListener('click', async function() {
    const productoId = this.getAttribute('data-producto-id');
    const descuento = this.getAttribute('data-descuento');
    const stock = parseInt(this.getAttribute('data-stock'));
    const cantidadInput = document.getElementById('cantidadProducto');
    const cantidad = parseInt(cantidadInput.value);
    const token = document.querySelector('input[name="__RequestVerificationToken"]').value;

    // Validación de cantidad
    if (isNaN(cantidad) || cantidad < 1 || cantidad > stock) {
        Toastify({
            text: `La cantidad debe estar entre 1 y ${stock}`,
            duration: 3000,
            close: true,
            gravity: "top",
            position: "right",
            backgroundColor: "#F84241",
        }).showToast();
        cantidadInput.focus();
        return;
    }

    try {
        const response = await fetch('/Producto/CrearCarrito', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/x-www-form-urlencoded',
                'RequestVerificationToken': token
            },
            body: `idProducto=${productoId}&cantidad=${cantidad}&descuento=${descuento}`
        });
        
        if (!response.ok) {
            throw new Error('Error en la respuesta del servidor');
        }
        
        const result = await response.json();
        
        if (result.success) {
            Toastify({
                text: result.message,
                duration: 3000,
                close: true,
                gravity: "top",
                position: "right",
                backgroundColor: "#96c93d",
            }).showToast();
            
            // Actualizar contador del carrito
            const cartCount = document.getElementById('contadorCarrito');
            if (cartCount) {
                const current = parseInt(cartCount.textContent) || 0;
                cartCount.textContent = current + cantidad;
            }
        } else {
            Toastify({
                text: result.message,
                duration: 3000,
                close: true,
                gravity: "top",
                position: "right",
                backgroundColor: "#F84241",
            }).showToast();
        }
    } catch (error) {
        console.error('Error:', error);
        Toastify({
            text: 'Error al agregar al carrito: ' + error.message,
            duration: 3000,
            close: true,
            gravity: "top",
            position: "right",
            backgroundColor: "#F84241",
        }).showToast();
    }
});