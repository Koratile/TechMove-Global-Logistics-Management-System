using Microsoft.AspNetCore.Mvc;
using TechMoveGLMS.Shared.Models;
using TechMoveGLMS.Web.Services;

namespace TechMoveGLMS.Web.Controllers
{
    public class ClientsController : Controller
    {
        private readonly ApiService _api;

        public ClientsController(ApiService api)
        {
            _api = api;
        }

        // GET: /Clients
        public async Task<IActionResult> Index()
        {
            var clients = await _api.GetClientsAsync();
            return View(clients);
        }

        // GET: /Clients/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var client = await _api.GetClientAsync(id);
            if (client == null) return NotFound();
            return View(client);
        }

        // GET: /Clients/Create
        public IActionResult Create() => View(new CreateClientDto());

        // POST: /Clients/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateClientDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var (client, error) = await _api.CreateClientAsync(dto);
            if (error != null)
            {
                ModelState.AddModelError("", error);
                return View(dto);
            }

            TempData["Success"] = $"Client {client!.FirstName} {client.LastName} created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Clients/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var client = await _api.GetClientAsync(id);
            if (client == null) return NotFound();

            ViewBag.HasContracts = client.ContractCount > 0;
            ViewBag.ContractCount = client.ContractCount;
            return View(client);
        }

        // POST: /Clients/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var error = await _api.DeleteClientAsync(id);
            if (error != null)
                TempData["Error"] = error;
            else
                TempData["Success"] = "Client deleted successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: /Clients/GetCount  (used by dashboard)
        public async Task<IActionResult> GetCount()
        {
            return Json(await _api.GetClientCountAsync());
        }
    }
}
