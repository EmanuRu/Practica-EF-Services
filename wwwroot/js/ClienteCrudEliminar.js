/*document.getElementById("forEliminar").addEventListener("submit", async function (e) {
    e.preventDefault();

    let form = e.target;

    let formData = new FormData(form);

    try {
        const idC = document.getElementById("IdCliente").value;

        let respuesta = await fetch(`?handler=Borrar&id=${idC}`,
            { method: "POST", body: formData });

        if (!respuesta.ok)
        { throw new Error("Ocurrio un error con la respuesta") }

        let texto = await respuesta.text();
        document.getElementById("Resultado").textContent = texto;

    } catch (error)
    {
        document.getElementById("Resultado").textContent=error;
    }
})*/

/*document.querySelectorAll(".formEliminar").forEach(formulario =>
{
    formulario.addEventListener("submit", async function (e) {

        e.preventDefault();
        const idC = formulario.dataset.id;

        try {
            let respuesta = await fetch(`?handler=Borrar&id=${idC}`, { method:"POST" });

            if (!respuesta.ok) { throw new Error("Ocurrio un error en la peticion"); }

            let texto = await respuesta.text();
            document.getElementById("Resultado").textContent = texto;

        } catch (error) { document.getElementById("Resultado").textContent = error; };
    })
})*/