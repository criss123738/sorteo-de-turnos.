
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
const lista = document.getElementById("lista");
const mensaje = document.getElementById("mensaje");

boton.addEventListener("click", sortearTurno);

function sortearTurno() {

    if (sorteando || pendientes.length === 0) {
        return;
    }

    sorteando = true;
    boton.disabled = true;

    mensaje.textContent = "Sorteando...";
    mensaje.classList.add("animacion");

    setTimeout(() => {

        const indice = Math.floor(
            Math.random() * pendientes.length
        );

        const equipo = pendientes.splice(indice, 1)[0];

        const elemento = document.createElement("li");

        elemento.textContent = `Turno ${turno}: ${equipo}`;

        lista.appendChild(elemento);

        turno++;

        mensaje.classList.remove("animacion");

        if (pendientes.length === 0) {

            mensaje.textContent = "Sorteo completado";
            boton.disabled = true;

        } else {

            mensaje.textContent = "Turno asignado correctamente";
            boton.disabled = false;

        }

        sorteando = false;

    }, 1500);
}
