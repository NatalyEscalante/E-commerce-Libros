 //  valoración con estrellas 
    document.addEventListener('DOMContentLoaded', function() {
        const stars = document.querySelectorAll('.star-rating .bi-star-fill');
        const ratingInput = document.getElementById('valoracion-input');
        
        stars.forEach(function(star, index) {
            star.addEventListener('click', function() {
                // Actualizar visualmente
                stars.forEach((s, i) => {
                    s.classList.toggle('checked', i <= index);
                });
                
                // Actualizar el valor oculto 
                ratingInput.value = index + 1;
            });
        });
    });