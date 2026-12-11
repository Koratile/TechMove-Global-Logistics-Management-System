using Microsoft.AspNetCore.Mvc;
using TechMoveGLMS.Shared.Models;
using TechMoveGLMS.Web.Services;

namespace TechMoveGLMS.Web.Controllers
{
    public class ServiceRequestsController : Controller
    {
        private readonly ApiService _api;

        public ServiceRequestsController(ApiService api)
        {
            _api = api;
        }

        // GET: /ServiceRequests
        public async Task<IActionResult> Index()
        {
            var requests = await _api.GetServiceRequestsAsync();
            return View(requests);
        }

        // GET: /ServiceRequests/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var request = await _api.GetServiceRequestAsync(id);
            if (request == null) return NotFound();
            return View(request);
        }

        // GET: /ServiceRequests/Create?contractId=5
        public async Task<IActionResult> Create(int contractId)
        {
            var contract = await _api.GetContractAsync(contractId);
            if (contract == null) return NotFound();
            ViewBag.Contract = contract;
            return View(new CreateServiceRequestDto { ContractId = contractId });
        }

        // POST: /ServiceRequests/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int contractId, string description,
            decimal usdAmount, string serviceLevel)
        {
            var dto = new CreateServiceRequestDto
            {
                ContractId = contractId,
                Description = description,
                USDAmount = usdAmount,
                ServiceLevel = serviceLevel
            };

            var (request, error) = await _api.CreateServiceRequestAsync(dto);
            if (error != null)
            {
                TempData["Error"] = error;
                return RedirectToAction("Details", "Contracts", new { id = contractId });
            }

            TempData["Success"] =
                $"Service request created! ${usdAmount:F2} USD = R{request!.ZARAmount:F2} ZAR (Rate: {request.ExchangeRateUsed:F4})";
            return RedirectToAction("Details", "Contracts", new { id = contractId });
        }

        // POST: /ServiceRequests/UpdateStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string newStatus)
        {
            var error = await _api.UpdateServiceRequestStatusAsync(id, newStatus);
            if (error != null)
                TempData["Error"] = error;
            else
                TempData["Success"] = $"Status updated to {newStatus}.";

            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: /ServiceRequests/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var request = await _api.GetServiceRequestAsync(id);
            if (request == null) return NotFound();
            return View(request);
        }

        // POST: /ServiceRequests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var error = await _api.DeleteServiceRequestAsync(id);
            if (error != null)
                TempData["Error"] = error;
            else
                TempData["Success"] = "Service request deleted.";

            return RedirectToAction(nameof(Index));
        }

        // GET: /ServiceRequests/GetCount  (used by dashboard)
        public async Task<IActionResult> GetCount()
        {
            return Json(await _api.GetServiceRequestCountAsync());
        }

        // GET: /ServiceRequests/GetRecent?count=5  (used by dashboard)
        public async Task<IActionResult> GetRecent(int count = 5)
        {
            var requests = await _api.GetRecentServiceRequestsAsync(count);
            return Json(requests.Select(r => new
            {
                id = r.Id,
                contractId = r.ContractId,
                description = r.Description,
                usdAmount = r.USDAmount,
                zarAmount = r.ZARAmount,
                requestDate = r.RequestDate,
                status = r.Status
            }));
        }
    }
}
