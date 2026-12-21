using GymSystemDemo.Services.Interfaces;
using GymSystemDemo.ViewModels.MembershipViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GymSystemDemo.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            this.membershipService = membershipService;
        }

        #region Get All Memberships
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var memberships = await membershipService.GetAllMembershipAsync(ct);
            return View(memberships);
        }

        #endregion

        #region Create Membership

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            ViewBag.Members = new SelectList(await membershipService.GetMembersForDropDownAsync(ct) , "Id" , "Name");
            ViewBag.Plans = new SelectList(await membershipService.GetPlansForDropDownAsync(ct) , "Id" , "Name");
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMembershipViewModel createMembership , CancellationToken ct = default)
        {
            if (ModelState.IsValid)
            {
                var result = await membershipService.CreateMembershipAsync(createMembership, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Membership Created Successfully";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError(string.Empty, "Cannot Create This Membership");
            }

            return View(createMembership);
        }

        #endregion

        #region Cancel Membership

        [HttpPost]
        public async Task<IActionResult> Cancel(int id , CancellationToken ct = default)
        {
            var result = await membershipService.CancelMembershipAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership Canceled";
            }
            else 
            {
                TempData["ErrorMessage"] = "Cannot Cancel This Membership";
            }
            return RedirectToAction("Index");
        }

        #endregion
    }
}
