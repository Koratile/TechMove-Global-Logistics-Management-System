using Microsoft.AspNetCore.Mvc;
using TechMoveGLMS.Shared.Models;
using TechMoveGLMS.Web.Models;
using TechMoveGLMS.Web.Services;

namespace TechMoveGLMS.Web.Controllers
{
    public class ContractsController : Controller
    {
        private readonly ApiService _api;

        public ContractsController(ApiService api)
        {
            _api = api;
        }

        // GET: /Contracts
        public async Task<IActionResult> Index(DateTime? startDate, DateTime? endDate, string? status)
        {
            var contracts = await _api.GetContractsAsync(startDate, endDate, status);
            return View(contracts);
        }

        // GET: /Contracts/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var contract = await _api.GetContractAsync(id);
            if (contract == null) return NotFound();
            return View(contract);
        }

        // GET: /Contracts/Create
        public async Task<IActionResult> Create()
        {
            var clients = await _api.GetClientsAsync();
            var vm = new ContractCreateViewModel
            {
                StartDate = DateTime.Today,
                EndDate = DateTime.Today.AddYears(1),
                Clients = clients.Select(c => new ClientSelectItem
                {
                    Id = c.Id,
                    FullName = $"{c.FirstName} {c.LastName}",
                    Email = c.Email
                }).ToList()
            };
            return View(vm);
        }

        // POST: /Contracts/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ContractCreateViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                vm.Clients = (await _api.GetClientsAsync())
                    .Select(c => new ClientSelectItem
                    {
                        Id = c.Id,
                        FullName = $"{c.FirstName} {c.LastName}",
                        Email = c.Email
                    }).ToList();
                return View(vm);
            }

            var dto = new CreateContractDto
            {
                ClientId = vm.ClientId,
                StartDate = vm.StartDate,
                EndDate = vm.EndDate,
                Status = vm.Status,
                ServiceLevel = vm.ServiceLevel
            };

            var (contract, error) = await _api.CreateContractAsync(dto);
            if (error != null)
            {
                ModelState.AddModelError("", error);
                vm.Clients = (await _api.GetClientsAsync())
                    .Select(c => new ClientSelectItem
                    {
                        Id = c.Id,
                        FullName = $"{c.FirstName} {c.LastName}",
                        Email = c.Email
                    }).ToList();
                return View(vm);
            }

            TempData["Success"] = "Contract created successfully!";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Contracts/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var contract = await _api.GetContractAsync(id);
            if (contract == null) return NotFound();
            return View(contract);
        }

        // POST: /Contracts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var error = await _api.DeleteContractAsync(id);
            if (error != null)
            {
                TempData["Error"] = error;
                return RedirectToAction(nameof(Details), new { id });
            }
            TempData["Success"] = "Contract deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Contracts/UpdateStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string newStatus)
        {
            var (_, error) = await _api.UpdateContractStatusAsync(id, newStatus);
            if (error != null)
                TempData["Error"] = error;
            else
                TempData["Success"] = $"Contract status updated to {newStatus}.";

            return RedirectToAction(nameof(Details), new { id });
        }

        // ── Dashboard AJAX endpoints (matching your Part 2 Home/Index.cshtml JS) ──

        // GET: /Contracts/GetStats
        public async Task<IActionResult> GetStats()
        {
            var stats = await _api.GetContractStatsAsync();
            return Json(stats);
        }

        // GET: /Contracts/GetRecent?count=5
        public async Task<IActionResult> GetRecent(int count = 5)
        {
            var contracts = await _api.GetRecentContractsAsync(count);
            return Json(contracts.Select(c => new
            {
                id = c.Id,
                clientName = c.ClientName,
                status = c.Status,
                startDate = c.StartDate,
                endDate = c.EndDate
            }));
        }

        // GET: /Contracts/GetExpiring?days=30
        public async Task<IActionResult> GetExpiring(int days = 30)
        {
            var count = await _api.GetExpiringContractsCountAsync(days);
            return Json(count);
        }
    }
}
