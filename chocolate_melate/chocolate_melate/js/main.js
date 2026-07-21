const swiper = new Swiper(".swiper", {
  autoplay: {
    delay: 4000,
    disableOnInteraction: false,
  },
  effect: "fade",
  loop: true,

  pagination: {
    el: ".swiper-pagination",
    clickable: true,
  },
});

// Selecciona el elemento HTML que tiene la clase "menu" y lo asigna a la variable 'menu'
let menu = document.querySelector(".menu");

// Selecciona todos los elementos HTML que tienen la clase "num" y los asigna a la variable 'nums' como una lista de nodos.
let nums = document.querySelectorAll(".num");

// Variable que indica si la animación de contar ha comenzado o no. Inicialmente establecida como false.
let start = false;

// Agrega un event listener que escucha el evento de scroll en la ventana del navegador.
window.addEventListener("scroll", () => {
  // Selecciona el elemento HTML que tiene la clase "navbar" y lo asigna a la variable 'navbar'
  const navbar = document.querySelector(".navbar");

  // Agrega o remueve la clase "sticky" del elemento navbar dependiendo de si la posición de desplazamiento vertical de la ventana es mayor que 0.

  navbar.classList.toggle("sticky", window.scrollY > 0);

  // Comprueba si la posición de desplazamiento vertical de la ventana es mayor o igual a la posición vertical del elemento 'menu'.

  if (window.scrollY >= menu.offsetTop) {
    // Si la animación aún no ha comenzado, se ejecuta un bucle forEach en todos los elementos 'num' y llama a la función startCount con cada uno.
    if (!start) {
      nums.forEach((num) => {
        startCount(num);
      });
    }
    // Se establece la variable 'start' como true, indicando que la animación ha comenzado.
    start = true;
  }
});

// Función que inicia la animación de contar en un elemento específico.
const startCount = (el) => {
  // Obtiene el valor máximo del atributo 'data-val' del elemento 'el' y lo asigna a la variable 'max'.
  let max = el.dataset.val;

  // Inicia un intervalo que incrementa el contenido de texto del elemento 'el' en 1 en cada iteración, hasta alcanzar el valor máximo.
  let count = setInterval(() => {
    el.textContent++;
    // Si el contenido de texto del elemento 'el' es igual al valor máximo, se detiene el intervalo.
    if (el.textContent === max) {
      clearInterval(count);
    }
  }, 2000 / nums);
};
