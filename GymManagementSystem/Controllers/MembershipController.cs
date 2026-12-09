using GymManagementSystem.Entities;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModel.Membership;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagementSystem.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }
        public async Task<IActionResult> Index()
        {
            var memberships = await _membershipService.GetAllMembershipsAsync();
            return View(memberships);
        }
        [HttpGet]
        public async Task<IActionResult> Create(int? memberId, CancellationToken ct)
        {
            await PopulateDropDownsAsync(ct);
            return View(new CreateMembershipViewModel() { MemberId = memberId ?? 0, StartDate = DateTime.Today });
        }

        private async Task PopulateDropDownsAsync(CancellationToken ct)
        {
            ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropDownAsync(ct), "Id", "Name");
            ViewBag.Members = new SelectList(await _membershipService.GetMembersForDropDownAsync(ct), "Id", "Name");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropDownsAsync(ct);
                return View(model);
            }

            var result = await _membershipService.CreateMembershipAsync(model, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "membership Created Successfully.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Can not Create this membership");
                await PopulateDropDownsAsync(ct);
                return View(model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int memberId, CancellationToken ct)
        {
            // Cancel??
            var result = await _membershipService.CancelMembershipAsync(memberId, ct);

            if (result)
                TempData["SuccessMessage"] = "Membership cancelled.";
            else
                TempData["ErrorMessage"] = "Can not Cancel this membership.";

            return RedirectToAction(nameof(Index));
        }
    }
}
