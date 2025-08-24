using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProbandoEF.Data;
using ProbandoEF.Models;

namespace ProbandoEF.Pages.Producto
{
    public class CreateModel : PageModel
    {
        private readonly ProbandoEF.Data.AppDbContext _context;

        public CreateModel(ProbandoEF.Data.AppDbContext context)
        {
            _context = context;
        }


        public IActionResult OnGet()
        {
        ViewData["ClienteId"] = new SelectList(_context.Cliente, "Id", "Nombre");
            return Page();
        }

        [BindProperty]
        public Models.Producto Producto { get; set; } = default!;
        

        // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD
        public async Task<IActionResult> OnPostAsync()
        {
          if (!ModelState.IsValid || _context.Productos == null || Producto == null)
            {
                return Page();
            }

            _context.Productos.Add(Producto);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
