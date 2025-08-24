
/*document.getElementById("formCrear").addEventListener("submit", async function (e)
{
    e.preventDefault();

    let form = e.target;

    let formData = new FormData(form);

    try {
        let respuesta = await fetch("?handler=CrearNuevoCli",
            {
                method: "POST",
                body: formData
            });
        if (!respuesta.ok)
        {
            throw new Error = ("error con la peticion");
        }
        let texto = await respuesta.text();

        document.getElementById("rs").textContent = texto;

    } catch (error)
    {
        document.getElementById("rs").textContent = error.message;
    }
    
});*/



document.getElementById("formEditCli").addEventListener("submit", async function (e) {
    e.preventDefault();

    let form = e.target;

    let formdata = new FormData(form);

    try {
        let respuesta = await fetch("?handler=Editar",
            {
                method: "POST",
                body: formdata
            });

        if (!respuesta.ok) { throw new error("No se cumplio la peticion"); }

        let texto = await respuesta.text();

        document.getElementById("resEdit").textContent = texto;

    } catch (error) { console.error('el error es el siguiente: ', error); }
});

