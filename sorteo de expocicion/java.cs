const equipos = [
  "Alfa-tasmas",
  "Beta-test",
  "Gamma-zombies",
  "Fuerza Delta-sastre"
];

let pendientes = [...equipos];
let turno = 1;
let sorteando = false;

const boton = document.getElementById("sortear");
const botonNuevaRonda = document.getElementById("nuevaRonda");
const lista = document.getElementById("lista");
const mensaje = document.getElementById("mensaje");
const contador = document.getElementById("contador");

// Comprobar que los elementos existen
if (boton && botonNuevaRonda && lista && mensaje && contador) {

  boton.addEventListener("click", sortearTurno);
  botonNuevaRonda.addEventListener("click", nuevaRonda);

  botonNuevaRonda.hidden = true;

  contador.textContent = `0 / ${equipos.length} turnos`;

  function sortearTurno() {

    if (sorteando || pendientes.length === 0) return;

    sorteando = true;
    boton.disabled = true;
    botonNuevaRonda.disabled = true;

    mensaje.textContent = "Sorteando...";
    mensaje.classList.remove("completado");
    mensaje.classList.add("sorteando");

    setTimeout(() => {

      const indice = Math.floor(Math.random() * pendientes.length);
      const equipo = pendientes.splice(indice, 1)[0];

      const elemento = document.createElement("li");
      const numero = document.createElement("span");
      const nombre = document.createElement("span");

      numero.className = "numero-turno";
      numero.textContent = String(turno).padStart(2, "0");

      nombre.textContent = `Turno ${turno}: ${equipo}`;

      elemento.append(numero, nombre);
      lista.appendChild(elemento);

      turno++;

      contador.textContent =
        `${turno - 1} / ${equipos.length} turnos`;

      mensaje.classList.remove("sorteando");

      if (pendientes.length === 0) {

        mensaje.textContent = "¡Sorteo completado!";
        mensaje.classList.add("completado");

        boton.disabled = true;
        botonNuevaRonda.hidden = false;
        botonNuevaRonda.disabled = false;

      } else {

        mensaje.textContent = "Turno asignado correctamente.";
        boton.disabled = false;

      }

      sorteando = false;

    }, 1200);
  }

  function nuevaRonda() {

    if (sorteando || pendientes.length > 0) return;

    pendientes = [...equipos];
    turno = 1;

    lista.replaceChildren();

    mensaje.textContent =
      "Presiona el botón para sortear el primer turno.";

    mensaje.classList.remove("completado", "sorteando");

    contador.textContent = `0 / ${equipos.length} turnos`;

    botonNuevaRonda.hidden = true;
    botonNuevaRonda.disabled = true;
    boton.disabled = false;
  }

} else {
  console.error("Error: No se encontraron todos los elementos HTML.");
}