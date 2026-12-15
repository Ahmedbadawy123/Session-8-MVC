using Microsoft.AspNetCore.Mvc;

namespace GymSystemDemo.Controllers
{
    public class MembershipController : Controller
    {
        #region Get All Memberships

        public IActionResult Index()
        {
            return View();
        }

        #endregion
    }
}
