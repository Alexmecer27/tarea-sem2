using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tipo_Datos.Data;
using Tipo_Datos.Models.Entidades;

namespace Tipo_Datos.Controllers
{
    public class ClientesController : Controller
    {
        private readonly DatosDbContext _dbContext;

        public ClientesController(DatosDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // GET: Clientes
        public async Task<IActionResult> Index()
        {
            return View(await _dbContext.Clientes.Where(c => !c.isDelete).ToListAsync());
        }

        // GET: Clientes/Nuevo
        public IActionResult Nuevo()
        {
            return View();
        }

        // POST: Clientes/Nuevo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Nuevo([Bind("Nombres,Email,Telefono,Direccion,Cedula_RUC")] ClientesModel cliente)
        {
            if (ModelState.IsValid)
            {
                cliente.Create_At = DateTime.Now;
                cliente.Update_At = DateTime.Now;
                cliente.isDelete = false;

                _dbContext.Add(cliente);
                await _dbContext.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cliente);
        }

        // GET: Clientes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _dbContext.Clientes.FindAsync(id);
            if (cliente == null || cliente.isDelete)
            {
                return NotFound();
            }
            return View(cliente);
        }

        // POST: Clientes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombres,Email,Telefono,Direccion,Cedula_RUC")] ClientesModel clientesmodel)
        {
            if (id != clientesmodel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var clienteExistente = await _dbContext.Clientes.FindAsync(id);
                    clienteExistente.Nombres = clientesmodel.Nombres;
                    clienteExistente.Email = clientesmodel.Email;
                    clienteExistente.Telefono = clientesmodel.Telefono;
                    clienteExistente.Direccion = clientesmodel.Direccion;
                    clienteExistente.Cedula_RUC = clientesmodel.Cedula_RUC;
                    clienteExistente.Update_At = DateTime.Now;

                    _dbContext.Update(clienteExistente);
                    await _dbContext.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClienteExists(clientesmodel.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(clientesmodel);
        }

        // GET: Clientes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cliente = await _dbContext.Clientes
                .FirstOrDefaultAsync(m => m.Id == id && !m.isDelete);
            if (cliente == null)
            {
                return NotFound();
            }

            return View(cliente);
        }

        // POST: Clientes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cliente = await _dbContext.Clientes.FindAsync(id);
            if (cliente != null)
            {
                // Soft delete (marcar como eliminado)
                cliente.isDelete = true;
                cliente.Update_At = DateTime.Now;
                _dbContext.Update(cliente);
                await _dbContext.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ClienteExists(int id)
        {
            return _dbContext.Clientes.Any(e => e.Id == id && !e.isDelete);
        }
    }
}