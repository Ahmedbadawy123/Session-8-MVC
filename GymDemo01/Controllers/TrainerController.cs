using GymSystemDemo.Services.Classes;
using GymSystemDemo.Services.Interfaces;
using GymSystemDemo.ViewModels.Trainer;
using Microsoft.AspNetCore.Mvc;

namespace GymSystemDemo.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            this.trainerService = trainerService;
        }

        #region Get All Trainers
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await trainerService.GetAllTrainerAsync(ct);
            return View(result);
        }

        #endregion

        #region Get Trainer Details

        public async Task<IActionResult> Details(int id , CancellationToken ct = default)
        {
            var result = await trainerService.GetTrainerDetailsAsync(id, ct);
            if (result == null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found !";
                return RedirectToAction(nameof(Index));
            }
            return View(result);
        }

        #endregion

        #region Create Trainer

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel newTrainer , CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(newTrainer);

            var result = await trainerService.AddAsync(newTrainer , ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed To Create Trainer !");
                return View(newTrainer);
            }
            TempData["SuccessMessage"] = "Trainer Created Successfully.";
            return RedirectToAction("Index");
        }


        #endregion

        #region Update Trainer

        [HttpGet]
        public async Task<IActionResult> Edit(int id , CancellationToken ct = default)
        {
            var trainer = await trainerService.GetTrainerToUpdateAsync(id , ct);

            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(trainer);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id ,UpdateTrainerViewModel updateTrainer, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(updateTrainer);

            var result = await trainerService.UpdateTrainerAsync(id , updateTrainer, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to update Trainer !");
                return View(updateTrainer);
            }

            TempData["SuccessMessage"] = "Trainer Updated Successfully !"; 
            return RedirectToAction("Index");
        }
        #endregion

        #region Delete Trainer 

        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
        {
            var memberVM = await trainerService.GetTrainerDetailsAsync(id, ct);
            if (memberVM is null)
            {
                TempData["ErrorMessage"] = "Trainer not Found";
                return RedirectToAction("Index");
            }

            return View(memberVM);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id , CancellationToken ct = default)
        {
            var result = await trainerService.DeleteTrainerAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Trainer Deleted Successfully !";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed To Delete Trainer !";
            }

            return RedirectToAction(nameof(Index));
        }

        #endregion
    }
}
