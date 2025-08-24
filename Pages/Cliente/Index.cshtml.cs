using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProbandoEF.Data;
using ProbandoEF.Models;


namespace ProbandoEF.Pages.Cliente
{
    public class IndexModel : PageModel
    {
        public readonly AppDbContext _context;

        public IndexModel(AppDbContext context) 
        { _context = context; }

        public List<Models.Cliente> listaCliente { get; set; } = new List<Models.Cliente>();
        public void OnGet()
        {
            listaCliente=_context.Cliente.ToList();
            if (listaCliente.Count()<=0) 
            { TempData["Mensaje"] = "No hay clientes registrados"; }
        }

        public async Task<IActionResult> OnPostBorrar(int id) 
        { 
            var cli = await _context.Cliente.FindAsync(id);
            string msj;

            if (cli == null)
            {
                
                msj = "No se encontro el cliente";
            }
            else
            {

                _context.Cliente.Remove(cli);
                await _context.SaveChangesAsync();
                msj = "Se borro el cliente con el id "+id;
            }
            TempData["Mensaje"] = msj;
            return RedirectToPage();
        }
    }
}
