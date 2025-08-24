using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ProbandoEF.Data;
using ProbandoEF.Models;
using System.ComponentModel.DataAnnotations;

namespace ProbandoEF.Pages.Cliente
{
    public class CrearModel : PageModel
    {
        [BindProperty]
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        public string Nom { get; set; } = string.Empty;

        public string resultado { get; set; } = string.Empty;


        public readonly AppDbContext _context;

        public CrearModel(AppDbContext context)
        {
            _context = context;
        }


        public IActionResult OnPostCrearNuevoCli() 
        {
            if (!ModelState.IsValid)
            {
                string a="";
                foreach (var kvp in ModelState)
                {
                    
                    var key = kvp.Key;
                    var errors = kvp.Value.Errors;
                    foreach (var error in errors)
                    {
                        a +=$"Campo: {key}, Error: {error.ErrorMessage}";
                    }
                }
                return Content(a);
            }

            var nuevoCli = new Models.Cliente { Nombre = Nom };

            _context.Cliente.Add(nuevoCli);
            _context.SaveChanges();
            string res = "Se registro el cliente " + Nom;
            return Content(res);
        }
        public void OnGet()
        {
        }
    }
}
