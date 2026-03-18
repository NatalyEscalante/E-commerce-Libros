
/*//selecciona el elemento  slider y form
const slider = document.querySelector(".slider"); // el area que se arrastra
const form = document.querySelector(".form");//el contenido que se moverá
//posición X del mouse cuando se presiona el botón
let mouseDownAt = 0;
//Almacena la posicion actual del despplazamiento
let left = 0;

//Evento cuando se presiona el en el area del slider del mouse
slider.onmousedown = (e) => {
    mouseDownAt = e.clientX;
    console.log(mouseDownAt);
};

//Cuando se suelta el boton del mouse
slider.onmouseup = () => {
    mouseDownAt = 0;  
    slider.style.userSelect = 'unset';
    slider.style.cursor = 'unset';
    form.style.pointerEvents = 'unset';
    //elimina las clases de direcciones
    form.classList.remove('left');
    form.classList.remove('right');
}


//Evento cuando se mueve el mouse
slider.onmousemove = e => {
    //Si no se presiona el botón sale de la funcion
    if(mouseDownAt == 0) return;
    slider.style.userSelect = 'none';
    slider.style.cursor = 'grab';
    form.style.pointerEvents = 'none';
    

    //Si el mouse se mueve a la derecha, anade clase left y quita right
    if(e.clientX > mouseDownAt){
        form.classList.add('left');
        form.classList.remove('right');

    //Si el mouse se mueve a la izquierda, anade clase 'right' y quita 'left'    
    }else if(e.clientX < mouseDownAt){
        form.classList.remove('left');
        form.classList.add('right');
    }
    // increase or decrease the speed 
    //by changing the value of 'speed'
    let speed = 3;
    let leftTemporary = left + ((e.clientX - mouseDownAt) / speed);
    let leftLimit = form.offsetWidth - slider.offsetWidth / 2;

    
    if(leftTemporary < 0 && Math.abs(leftTemporary) < leftLimit){
        form.style.setProperty('--left', left + 'px');
        left = leftTemporary;
        mouseDownAt = e.clientX;
    }

}*/

        document.addEventListener('DOMContentLoaded', function() {
    // Seleccionamos TODOS los sliders
    const sliders = document.querySelectorAll('.slider');
    
    // Iteramos sobre cada slider
    sliders.forEach(slider => {
        // Elementos específicos de este slider
        const form = slider.querySelector('.form');
        let mouseDownAt = 0;
        let left = 0;
        
        // Configuramos los event listeners para este slider específico
        slider.addEventListener('mousedown', (e) => {
            mouseDownAt = e.clientX;
            console.log('Slider activado:', slider);
        });

        slider.addEventListener('mouseup', () => {
            mouseDownAt = 0;  
            slider.style.userSelect = 'unset';
            slider.style.cursor = 'unset';
            form.style.pointerEvents = 'unset';
            form.classList.remove('left');
            form.classList.remove('right');
        });

        slider.addEventListener('mousemove', (e) => {
            if(mouseDownAt === 0) return;
            
            slider.style.userSelect = 'none';
            slider.style.cursor = 'grab';
            form.style.pointerEvents = 'none';
            
            // Determinar dirección del movimiento
            if(e.clientX > mouseDownAt){
                form.classList.add('left');
                form.classList.remove('right');
            } else if(e.clientX < mouseDownAt){
                form.classList.remove('left');
                form.classList.add('right');
            }
            
            // Calcular nueva posición
            const speed = 3;
            const leftTemporary = left + ((e.clientX - mouseDownAt) / speed);
            const leftLimit = form.offsetWidth - slider.offsetWidth / 2;
            
            // Aplicar transformación si está dentro de los límites
            if(leftTemporary < 0 && Math.abs(leftTemporary) < leftLimit){
                form.style.setProperty('--left', leftTemporary + 'px');
                left = leftTemporary;
                mouseDownAt = e.clientX;
            }
        });
        
        // Para dispositivos táctiles
        slider.addEventListener('touchstart', (e) => {
            mouseDownAt = e.touches[0].clientX;
        }, {passive: true});
        
        slider.addEventListener('touchend', () => {
            mouseDownAt = 0;
            slider.style.userSelect = 'unset';
            slider.style.cursor = 'unset';
            form.style.pointerEvents = 'unset';
            form.classList.remove('left');
            form.classList.remove('right');
        }, {passive: true});
        
        slider.addEventListener('touchmove', (e) => {
            if(mouseDownAt === 0) return;
            
            const touch = e.touches[0];
            if(touch.clientX > mouseDownAt){
                form.classList.add('left');
                form.classList.remove('right');
            } else if(touch.clientX < mouseDownAt){
                form.classList.remove('left');
                form.classList.add('right');
            }
            
            const speed = 3;
            const leftTemporary = left + ((touch.clientX - mouseDownAt) / speed);
            const leftLimit = form.offsetWidth - slider.offsetWidth / 2;
            
            if(leftTemporary < 0 && Math.abs(leftTemporary) < leftLimit){
                form.style.setProperty('--left', leftTemporary + 'px');
                left = leftTemporary;
                mouseDownAt = touch.clientX;
            }
        }, {passive: true});
    });
});