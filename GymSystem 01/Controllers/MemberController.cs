using GymSystem_01.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymSystem_01.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberServices memberServices;

        public MemberController(IMemberServices memberServices)
        {
            this.memberServices = memberServices;
        }
        #region GetAllMember
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await memberServices.GetAllMemberAsync(ct);
            return View(result);
        }
        #endregion
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var result = await memberServices.GetMemberDetailsAsync(id, ct);
            if (result is null)
            { 
            TempData["ErrorMessage"] = "Member Not Found ";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }
    }
}
