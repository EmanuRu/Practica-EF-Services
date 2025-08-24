using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ProbandoEF.Data;
using ProbandoEF.Models;

namespace ProbandoEF.Pages.Producto
{
    public class IndexModel : PageModel
    {
        private readonly ProbandoEF.Data.AppDbContext _context;

        public IndexModel(ProbandoEF.Data.AppDbContext context)
        {
            _context = context;
        }

        public IList<Models.Producto> Producto { get;set; } = default!;

        public async Task OnGetAsync()
        {
            if (_context.Productos != null)
            {
                Producto = await _context.Productos
                .Include(p => p.Cliente).ToListAsync();
            }
        }

        public Models.Producto PEliminar { get; set; }
        public async Task<IActionResult> OnPostBorrarAsync(int? id)
        {
            if (id == null || _context.Productos == null)
            {
                return NotFound();
            }
            var producto = await _context.Productos.FindAsync(id);

            if (producto != null)
            {
                PEliminar = producto;
                _context.Productos.Remove(PEliminar);
                await _context.SaveChangesAsync();
                TempData ["Mensaje"] =$"Se borro el producto con el id {producto.Id} y el nombre {producto.Nombre}";
            }

            return RedirectToPage("./Index");
        }
    }
}
