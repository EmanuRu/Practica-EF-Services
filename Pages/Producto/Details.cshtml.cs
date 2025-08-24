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
    public class DetailsModel : PageModel
    {
        private readonly ProbandoEF.Data.AppDbContext _context;

        public DetailsModel(ProbandoEF.Data.AppDbContext context)
        {
            _context = context;
        }

        public Models.Producto Producto { get; set; } = default!;
        public Models.Cliente Cliente { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null || _context.Productos == null)
            {
                return NotFound();
            }

            var producto = await _context.Productos.FirstOrDefaultAsync(m => m.Id == id);

            if (producto == null)
            {
                return NotFound();
            }
            else
            {
                var cliente = await _context.Cliente.FirstOrDefaultAsync(c => c.Id == producto.ClienteId);
                if (cliente == null) { return NotFound(); }

                Producto = producto;
                Cliente = cliente;
            }
            return Page();
        }
    }
}
