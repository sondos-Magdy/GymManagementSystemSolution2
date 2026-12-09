using GymManagementSystem.Context;
using GymManagementSystem.Entities;
using GymManagementSystem.Reposatories.Classes;
using GymManagementSystem.Reposatories.Interfaces;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModel.Plans;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;
       

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public async Task<IActionResult> Index()
        {
            var planViewModels = await _planService.GetAllPlanAsync();
            return View(planViewModels);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct)
        {
            var plan =  await _planService.GetPLanViewModelAsync(id);
            if (plan is null )
            {
                TempData["ErrorMessage"] = "This plan can't be edited";
                return RedirectToAction(nameof (Index));
            }
           
                return View(plan);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id ,UpdatePLanViewModel UpdatedPlan , CancellationToken ct)
        {
           if(!ModelState.IsValid) return View(UpdatedPlan);

            
            var result = await _planService.UpdatePlanAsync(id, UpdatedPlan,ct);

            if (!result )
            {

                TempData["ErrorMessage"] = "Plan failed to update.";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = "Plan Updated successfully";
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id ,CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id , ct);

            if (result)
            {
                TempData["SuccessMessage"] = "PLan status changed";

            }
            else
            {
                TempData["ErrorMessage"] = "Failed to change plan status";
            }
            return RedirectToAction(nameof (Index));
        }
    }
}
