
using gymmanagement.BLL.Services.interfaces;
using gymmanagement.BLL.ViowModel.SessionViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace gymmanagement.DAL.Controllers
{
    [Authorize]
    public class SessionController : Controller
    {
        private readonly ISessionServices sessionService;

        public SessionController(ISessionServices sessionService)
        {
            this.sessionService = sessionService;
        }

        // Index
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var sessions = await sessionService.GetAllSessionAsync(ct);
            return View(sessions);
        }

        // Schedule
        public async Task<IActionResult> Schedule(CancellationToken ct)
        {
            var sessions = await sessionService.GetAllSessionAsync(ct);

            return View("~/Views/Session/Schedule.cshtml", sessions);
        }

        // Create - GET
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await PopulateDropdownsAsync(ct);
            return View();
        }

        // Create - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateSessionViewModel model,
            CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(ct);
                return View(model);
            }

            var result = await sessionService.CreateSessionAsync(model, ct);

            if (result.Success)
            {
                TempData["SuccessMessage"] = "Session created successfully.";
                return RedirectToAction(nameof(Index));
            }

            TempData["ErrorMessage"] = result.Error;
            await PopulateDropdownsAsync(ct);
            return View(model);
        }

        // Details
        [HttpGet]
        public async Task<IActionResult> Details(int Id, CancellationToken ct)
        {
            var session = await sessionService.GetSessionByIdAsync(Id, ct);

            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }

        // Edit - GET
        [HttpGet]
        public async Task<IActionResult> Edit(int Id, CancellationToken ct)
        {
            var session = await sessionService.GetSessionForUpdateAsync(Id, ct);

            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found.";
                return RedirectToAction(nameof(Index));
            }

            await PopulateDropdownsAsync(ct);

            return View("~/Views/Session/Edit.cshtml", session);
        }

        // Edit - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            UpdateSessionViewModel model,
            CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(ct);
                return View("~/Views/Session/Edit.cshtml", model);
            }

            var result = await sessionService.UpdateSessionAsync(model, ct);

            if (result.Success)
            {
                TempData["SuccessMessage"] = "Session updated successfully.";
                return RedirectToAction(nameof(Index));
            }

            TempData["ErrorMessage"] = result.Error;
            await PopulateDropdownsAsync(ct);

            return View("~/Views/Session/Edit.cshtml", model);
        }

        // Delete - GET
        [HttpGet]
        public async Task<IActionResult> Delete(int Id, CancellationToken ct)
        {
            var session = await sessionService.GetSessionByIdAsync(Id, ct);

            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found.";
                return RedirectToAction(nameof(Index));
            }

            return View("~/Views/Session/Delete.cshtml", session);
        }

        // Delete - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await sessionService.DeleteSessionAsync(id, ct);

            if (result.Success)
            {
                TempData["SuccessMessage"] = "Session deleted successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = result.Error;
            }

            return RedirectToAction(nameof(Index));
        }

        // Dropdowns
        private async Task PopulateDropdownsAsync(CancellationToken ct)
        {
            ViewBag.Trainers = new SelectList(
                await sessionService.GetTrainersForDropDownAsync(ct),
                "Id",
                "Name");

            ViewBag.Categories = new SelectList(
                await sessionService.GetCategoriesForDropDownAsync(ct),
                "Id",
                "CategoryName");
        }
    }
}
