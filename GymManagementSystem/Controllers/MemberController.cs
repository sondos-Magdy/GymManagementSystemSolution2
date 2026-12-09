
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModel.Member;
using GymManagementSystem.ViewModel.Members;
using GymManagementSystem.Views.Member;
using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMembersAsync(ct);

            return View(members);
        }

        [HttpGet]
        public async Task<IActionResult> Details(
            int id,
            CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);

            if (member is null)
            {
                TempData["ErrorMessage"] = "Member is not found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            CreateMemberViewModel model,
            CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var created = await _memberService.CreateMemberAsync(model, ct);

            if (!created)
            {
                ModelState.AddModelError(string.Empty,
                    "A member with this email or phone number already exists.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member created successfully";

            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var member =await _memberService.GetMemberToUpdateAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));

            }
            return View(member);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
    UpdateMemberViewModel model,
    CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _memberService.UpdateMemberAsync(model, ct);

            if (!result)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Update failed. Member was not found or Email/Phone is already used.");

                return View(model);
            }

            TempData["SuccessMessage"] = "Member updated successfully!";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));

            }
            return View(member);
        }

        [HttpPost]
        [ActionName ("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
        {
            var result = await _memberService.RemoveMemberAsync(id, ct);
            if (result == true)
            {
                TempData["successMessage"] = "Member Deleted successfully";
            }
            else
                TempData["ErrorMessage"] = "Member cannot be deleted";
            return RedirectToAction(nameof(Index));
        }
}}
