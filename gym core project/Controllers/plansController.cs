
using gymmanagement.BLL.ViowModel.PlanViewModels;
using gymmanagement.DAL.Date.Models;
using gymmanagement.DAL.Repository.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace gymmanagement.pl.Controllers
{
    [Authorize]
    public class plansController : Controller
    {
        private readonly IUnitOfWork UnitOfWork;
        private readonly IGenericRepository<plan> planRepository;

        public plansController(IUnitOfWork unitOfWork)
        {
            UnitOfWork = unitOfWork;
            planRepository = UnitOfWork.GenericRepository<plan>();
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await planRepository.GetAllyAsync(ct: ct);
            return View(plans);
        }

        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var plan = await planRepository.GetByIdAsync(id, ct);

            if (plan == null)
                return RedirectToAction(nameof(Index));

            return View(plan);
        }

        // GET Edit
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await planRepository.GetByIdAsync(id, ct);

            if (plan == null)
                return RedirectToAction(nameof(Index));

            var model = new UpdatePlanViewModel
            {
                Id = plan.Id,
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };

            return View(model);
        }

        // POST Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            UpdatePlanViewModel model,
            CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var plan = await planRepository.GetByIdAsync(model.Id, ct);

            if (plan == null)
                return RedirectToAction(nameof(Index));

            plan.Name = model.PlanName;
            plan.Description = model.Description;
            plan.DurationDays = model.DurationDays;
            plan.Price = model.Price;

            planRepository.Update(plan);

            await UnitOfWork.SaveChangesAsync(ct);

            TempData["SuccessMessage"] = "Plan updated successfully";

            return RedirectToAction(nameof(Index));
        }
        // POST Activate / Deactivate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(int id, CancellationToken ct)
        {
            var plan = await planRepository.GetByIdAsync(id, ct);

            if (plan == null)
            {
                return RedirectToAction(nameof(Index));
            }

            // Toggle Active Status
            plan.IsActive = !plan.IsActive;

            planRepository.Update(plan);

            await UnitOfWork.SaveChangesAsync(ct);

            TempData["SuccessMessage"] = plan.IsActive
                ? "Plan activated successfully."
                : "Plan deactivated successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
