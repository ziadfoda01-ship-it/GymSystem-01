using GymSystem.Context;
using GymSystem.Entities;
using GymSystem_01.Repositories;
using GymSystem_01.Repositories.Intarfaces;
using GymSystem_01.Services.Interfaces;
using GymSystem_01.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymSystem_01.Controllers
{

    public class PlanController : Controller
    {
        public PlanController(IPlanServices planServices)
        {
          
            this.planServices = planServices;
        }

     
        private readonly IPlanServices planServices;
        #region GetPlan

        public async Task<IActionResult> IndexTest(CancellationToken ct)
        {
            var planVM = await planServices.GetAllPlanAsync(ct);
            return View(planVM);
        } 
        #endregion

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var planVM = await planServices.GetPlanToUpdateAsync(id, ct);
            if (planVM is null)
            {
                TempData["ErrorMessage"] = "This plan cannot be edited while it is inactive or has active memberships.";
                return RedirectToAction(nameof(IndexTest));
            }

            return View(planVM);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PlanviewModels plan, CancellationToken ct)
        {
            if (id != plan.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(plan);
            }

            var result = await planServices.UpdatePlanAsync(id, plan, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan updated successfully.";
                return RedirectToAction(nameof(IndexTest));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "The plan could not be updated. Check that it is active and has no active memberships.");
                return View(plan);
            }
        }

        [HttpPost]
        
        public async Task<IActionResult> Deactivate(int id, CancellationToken ct)
        {
            var success = await planServices.SetPlanActiveAsync(id, false, ct);
            TempData[success ? "SuccessMessage" : "ErrorMessage"] = success
                ? "Plan deactivated successfully."
                : "The plan could not be deactivated. It may have active or upcoming memberships.";

            return RedirectToAction(nameof(IndexTest));
        }

        [HttpPost]
        
        public async Task<IActionResult> Activate(int id, CancellationToken ct)
        {
            var success = await planServices.SetPlanActiveAsync(id, true, ct);
            TempData[success ? "SuccessMessage" : "ErrorMessage"] = success
                ? "Plan activated successfully."
                : "The plan could not be activated.";

            return RedirectToAction(nameof(IndexTest));
        }
    }
}
