using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using ProbandoEF.Data;
using ProbandoEF.Models;
using ProbandoEF.Services;

namespace ProbandoEF.Pages.Cliente
{
    public class EditarModel : PageModel
    {
        public readonly AppDbContext _context;
        public readonly ClienteProductoService _serviceCP;
        public EditarModel(AppDbContext context, ClienteProductoService service) 
        { 
            _context = context; 
            _serviceCP = service;
        }
        [BindProperty]
        public int IdCli { get; set; }
        [BindProperty]
        public Models.Cliente cli { get; set; }

        public List<Models.Producto> listaProducto { get; set; }

        public string resultado { get; set; }=string.Empty;

        public async Task<IActionResult> OnGetAsync([FromQuery] int Id)
        {
            IdCli=Id;
            cli = _context.Cliente.Find(Id);
            var p = await _serviceCP.ObtenerProductoPorCLienteAsync(Id);
            if (cli == null) 
            { 
                resultado = "No se encontro cliente"; 
                return Page();
            }
            if (p == null) 
            {
                resultado = "El cliente no cuenta con productos";
                return Page();
            }

            listaProducto = p.ToList();
            return Page();
        }

        public IActionResult OnPostEditar() 
        {
            if (!ModelState.IsValid) 
            {
                string a = "";
                foreach (var kvp in ModelState)
                {

                    var key = kvp.Key;
                    var errors = kvp.Value.Errors;
                    foreach (var error in errors)
                    {
                        a += $"Campo: {key}, Error: {error.ErrorMessage}";
                    }
                }
                return Content(a);
            }
            var ClienteEncontrado = _context.Cliente.Find(cli.Id);

            if (ClienteEncontrado==null) 
            { return Content("No se encontro el cliente"); }

            ClienteEncontrado.Nombre = cli.Nombre;
            _context.SaveChanges();
            string res="Se modifico el nombre del cliente "+cli.Nombre;
            return Content(res);

        }

        public async Task<IActionResult> OnPostBorrarproductosAsync(int Id) 
        {
            try
            {
                
                TempData["Mensaje"] = await _serviceCP.BorrarProductosDelCLiente(Id);
                return RedirectToPage(new { Id = Id });
            }
            catch (Exception ex) 
            { 
                resultado=ex.Message;
                return Content(resultado);
            }
            
        }
    }
}
