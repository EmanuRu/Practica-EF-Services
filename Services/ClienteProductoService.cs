using Microsoft.EntityFrameworkCore;
using ProbandoEF.Models;
using ProbandoEF.Data;
namespace ProbandoEF.Services
{

    public class ClienteProductoService
    {
        public readonly AppDbContext _context;

        public ClienteProductoService(AppDbContext context) 
        { _context = context; }

        public async Task<List<Producto>> ObtenerProductoPorCLienteAsync(int ClienteId) 
        { 
            return await _context.Productos.Where(p=>p.ClienteId==ClienteId).ToListAsync();
        }

        public async Task<Cliente?> ObtenerClienteConProductos(int ClienteId) 
        {
            return await _context.Cliente.Include(c=>c.Productos).FirstOrDefaultAsync(c => c.Id==ClienteId);
        }

        public async Task<string> BorrarProductosDelCLiente(int ClienteId) 
        {
            List<Producto> productos = await _context.Productos.Where(p => p.ClienteId == ClienteId).ToListAsync();
            if (productos.Count<=0) 
            { return $"No se encontraron productos pertenecientes al cliente con ID {ClienteId}"; }

            try 
            {
                foreach (var producto in productos) 
                { 
                    _context.Productos.Remove(producto);
                }
                await _context.SaveChangesAsync();
                return $"Se borraron lo productos del cliente con ID {ClienteId}";
            } catch (Exception ex) 
            { throw; }
        }
    }
}
