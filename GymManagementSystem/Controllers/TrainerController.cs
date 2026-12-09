
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModel.Trainers;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace GymManagementSystem.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        // GET: Trainer
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var trainers = await _trainerService.GetAllTrainersAsync(ct);
            return View(trainers);
        }

        // GET: Trainer/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);

            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer is not found";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        // GET: Trainer/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // POST: Trainer/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateTrainerViewModel model,
            CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var created = await _trainerService.CreateTrainerAsync(model, ct);

            if (!created)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "A trainer with this email or phone number already exists.");

                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer created successfully";

            return RedirectToAction(nameof(Index));
        }

        // GET: Trainer/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerToEditAsync(id, ct);

            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer is not found";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        // POST: Trainer/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            TrainerToUpdateViewModel model,
            CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value != null && x.Value.Errors.Count > 0)
                    .SelectMany(x => x.Value!.Errors)
                    .Select(x => x.ErrorMessage);

                TempData["ErrorMessage"] =
                    string.Join(" | ", errors);

                return View(model);
            }

            var updated = await _trainerService.UpdateTrainerAsync(model, ct);

            if (!updated)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Update failed. Trainer not found or email/phone already exists.");

                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer updated successfully";

            return RedirectToAction(nameof(Index));
        }
        // GET: Trainer/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);

            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        // POST: Trainer/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var deleted = await _trainerService.DeleteTrainerAsync(id, ct);

            if (!deleted)
            {
                TempData["ErrorMessage"] =
                    "Unable to delete trainer. This trainer may be linked to existing sessions.";

                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Trainer deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
