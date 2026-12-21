using GymSystemDemo.Services.Interfaces;
using GymSystemDemo.ViewModels.Session;
using GymSystemDemo.ViewModels.Trainer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymSystemDemo.Controllers
{
    public class SessionController : Controller
    {
        private readonly ISessionService sessionService;

        public SessionController(ISessionService sessionService)
        {
            this.sessionService = sessionService;
        }

        #region Get All Sessions

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var sessions = await sessionService.GetAllSessionsAsync(ct);
            return View(sessions);
        }


        #endregion

        #region Session Details 

        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            if (id <= 0) return BadRequest();

            var session = await sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found!";
                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }

        #endregion

        #region Session Create 

        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct = default)
        {
            await LoadTrainersDropDownAsync(ct);
            return View(new CreateSessionViewModel());
        }

        private async Task LoadTrainersDropDownAsync(CancellationToken ct = default)
        {
            var trainers = await sessionService.GetTrainersForDropDownAsync(ct);
            ViewBag.Trainers = new SelectList(trainers, nameof(TrainerViewModel.Id), nameof(TrainerViewModel.Name));
        }

        [HttpPost]

        public async Task<IActionResult> Create(CreateSessionViewModel createSession, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                await LoadTrainersDropDownAsync(ct);
                return View(createSession);
            }

            var result = await sessionService.CreateSessionAsync(createSession, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Invalid session data (Start Date must be in the future, End Date after Start Date, and Trainer must exist).");
                await LoadTrainersDropDownAsync(ct);
                return View(createSession);
            }

            TempData["SuccessMessage"] = "Session created successfully!";
            return RedirectToAction(nameof(Index));
        }


        #endregion

        #region Session Edit 

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            if (id <= 0) return BadRequest();

            var session = await sessionService.GetSessionToUpdateAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Only upcoming sessions can be edited!";
                return RedirectToAction(nameof(Index));
            }

            await LoadTrainersDropDownAsync(ct);
            return View(session);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, UpdateSessionViewModel updateSession, CancellationToken ct = default)
        {
            if (id != updateSession.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                await LoadTrainersDropDownAsync(ct);
                return View(updateSession);
            }

            var result = await sessionService.UpdateSessionAsync(id, updateSession, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to update session. Only upcoming sessions with valid dates can be updated.");
                await LoadTrainersDropDownAsync(ct);
                return View(updateSession);
            }

            TempData["SuccessMessage"] = "Session updated successfully!";
            return RedirectToAction(nameof(Index));
        }


        #endregion

        #region Session Delete 

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            if (id <= 0) return NotFound();

            var session = await sessionService.GetSessionDetailsAsync(id, ct);
            if (session is null)
            {
                TempData["ErrorMessage"] = "Session not found!";
                return RedirectToAction(nameof(Index));
            }

            if (session.Status == "Ongoing")
            {
                TempData["ErrorMessage"] = "Ongoing sessions cannot be deleted!";
                return RedirectToAction(nameof(Index));
            }

            return View(session);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct = default)
        {
            if (id <= 0) return NotFound();

            var result = await sessionService.DeleteSessionAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "Cannot delete an ongoing session!";
                return RedirectToAction(nameof(Index));
            }

            TempData["SuccessMessage"] = "Session deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        #endregion
    }
}
