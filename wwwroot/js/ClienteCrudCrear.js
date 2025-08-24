document.getElementById("formCrear").addEventListener("submit", async function (e) {
    e.preventDefault();

    let form = e.target;

    let formData = new FormData(form);

    try {
        let respuesta = await fetch("?handler=CrearNuevoCli",
            {
                method: "POST",
                body: formData
            })

        if (!respuesta.ok) {
            throw new error("error con la peticion");
        }

        let text = await respuesta.text();

        document.getElementById("rs").textContent = text;

    } catch (error) {
        console.error('el error es el siguiente: ', error);
    }
})