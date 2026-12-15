using GymDemo01.Contexts;
using GymDemo01.Entities;
using GymSystemDemo.Repositories.Classes;
using GymSystemDemo.Repositories.Interfaces;
using GymSystemDemo.Services.Interfaces;
using GymSystemDemo.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Numerics;
using System.Runtime.InteropServices;

namespace GymSystemDemo.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository planRepo;
        private readonly IMembershipRepository membershipRepo;
        private readonly IPlanService planService;

        public PlanController(IPlanService planService)
        {
            this.planService = planService;
        }

        #region Get All Plans

        public async Task<IActionResult> Index(CancellationToken ct) // The Task Make A Mark That It's Async
        {
            var planVM = await planService.GetAllPlanAsync(ct); // Call The Service Method To Get All Plans  
            return View(planVM); 
        }

        #endregion 

        #region Edit Action
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)  
        {
            var planVM = await planService.GetPlanToUpdateAsync(id, ct); // Call The Service Method To Get The Plan To Update
            if (planVM == null)
            {
                TempData["ErrorMessage"] = "This Plan Cannot Be Updated !.";
                return RedirectToAction(nameof(Index));
            }
            return View(planVM);
        }
       
        [HttpPost]
        public async Task<IActionResult> Edit(int id , EditPlanViewModel plan, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(plan); // Model Validation
        
            var result = await planService.UpdatePlanAsync(id, plan, ct); // Call The Service Method To Update The Plan
            if (result) // Updated Successfully
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully.";
                return RedirectToAction(nameof(Index));
            }
            else // Failed To Update
            {
                // Model Error 
                ModelState.AddModelError(string.Empty, "Failed To Update The Plan , Try Again later...");
                return View(plan);
            }
        }
        #endregion

        #region Active And Deactive Plan
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
            var result = await planService.ToggleActivationAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Plan Status Changed Successfully.";
            else
                TempData["ErrorMessage"] = "Failed To Change Plan Status.";
            return RedirectToAction(nameof(Index));
        }

        #endregion

    }
}

// Repository Pattern :
// Depends On Abstraction (IPlan Repository) , Not Implementation.
// Plan Controller -> IPlan Repository -> Plan Repository.
#region Views Types (ViewData, ViewBag, TempData)

// ViewData 
//ViewData["Data"] = "Hello From ViewData";

// ViewBag (Similar To ViewData But Different Syntax)
//ViewBag.Data = "Hello From ViewBag";

// TempData
//TempData["Data"] = "Hello From TempData";

#endregion
