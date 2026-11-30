using GymSystem.Context;
using GymSystem.Entities;
using GymSystem_01.Repositories;
using GymSystem_01.Repositories.Intarfaces;
using GymSystem_01.ViewModels.Plan;
using Microsoft.AspNetCore.Mvc;

namespace GymSystem_01.Controllers
{

    public class PlanController : Controller
    {
        public PlanController(IPlanRepositories PlanRepo, IMembershipRepository membershipRepo)
        {
            this.PlanRepo = PlanRepo;
            this.membershipRepo = membershipRepo;
        }

        private readonly IPlanRepositories PlanRepo;
        private readonly IMembershipRepository membershipRepo;

        public async Task<IActionResult> IndexTest()
        {
            var plans = await PlanRepo.GetAllAsync();
            return View(plans);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await PlanRepo.GetIdPlan(id, ct);
            if (plan is null || !plan.IsActive)
            {
                return RedirectToAction(nameof(IndexTest));
            }
            var hasMemberships = await membershipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hasMemberships)
            {
                // Error Message
                return RedirectToAction(nameof(IndexTest));
            }
            return View(new PlanviewModels
            {
                Id = plan.Id,
                Name = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationeDays = plan.DurationeDays
            });
        }
        [HttpPost]
        
        public async Task<IActionResult> Edit(int id, PlanviewModels plan, CancellationToken ct)
        {
            if (id != plan.Id)
            {
                return BadRequest();
            }

            var planDB = await PlanRepo.GetIdPlan(id, ct);
            if (planDB is null || !planDB.IsActive)
            {
                return RedirectToAction(nameof(IndexTest));
            }
            var hasMemberships = await membershipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (hasMemberships)
            {
                // Error Message
                return RedirectToAction(nameof(IndexTest));
            }
            if (!ModelState.IsValid)
            {
                plan.Name = planDB.Name;
                return View(plan);
            }
            PlanviewModels planvm = new PlanviewModels()
            {
                Name = plan.Name,
                Description = plan.Description,
                DurationeDays = plan.DurationeDays,
                Price = plan.Price


            };
            var result = await PlanRepo.UpdateAsync(ct);
            if (result > 0)
            {
                // Scssess Message
                return RedirectToAction(nameof(IndexTest));
            }
            ModelState.AddModelError(string.Empty, "Failed To update Plan , Try again later ..... ");
            plan.Name = planDB.Name;
            return View(planvm);
        }

        [HttpPost]
        
        public async Task<IActionResult> Deactivate(int id, CancellationToken ct)
        {
            var plan = await PlanRepo.GetIdPlan(id, ct);
            if (plan is null)
            {
                return NotFound();
            }

            var hasMemberships = await membershipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (!hasMemberships)
            {
                plan.IsActive = false;
                await PlanRepo.UpdateAsync(ct);
            }
         
            return RedirectToAction(nameof(IndexTest));
        }

        [HttpPost]
        
        public async Task<IActionResult> Activate(int id, CancellationToken ct)
        {
            var plan = await PlanRepo.GetIdPlan(id, ct);
            if (plan is null)
            {
                return NotFound();
            }

            plan.IsActive = true;
            await PlanRepo.UpdateAsync(ct);
            return RedirectToAction(nameof(IndexTest));
        }
    }
}
