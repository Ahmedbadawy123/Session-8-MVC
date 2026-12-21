using GymSystemDemo.Services.Interfaces;
using GymSystemDemo.ViewModels.Member;
using Microsoft.AspNetCore.Mvc;

namespace GymSystemDemo.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService memberService;
        private readonly IAttachmentService attachmentService;

        // Inject MemberService From The Container
        public MemberController(IMemberService memberService,
                                IAttachmentService attachmentService)
        {
            this.memberService = memberService;
            this.attachmentService = attachmentService;
        }

        #region Get All Members

        // BaseURl/Member/Index -> Get All Members
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await memberService.GetAllMembersAsync(ct);
            return View(result);
        }
        #endregion

        #region Get Member Details

        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var result = await memberService.GetMemberDetailsAsync(id, ct);
            if (result is null)
            {
                TempData["ErrorMessage"] = $"Member not Found";
                return RedirectToAction("Index");
            }
            return View(result);
        }
        #endregion

        #region Create Member
        // Show Member Registration Form
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel newMember , CancellationToken ct = default)
        {
            // Check ModelState Is Valid Or Not [Email , Phone]
            if (!ModelState.IsValid) return View(newMember);

            // Create
            var result = await memberService.AddAsync(newMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to create member !");
                return View(newMember); // if error return to the same page with the model data
            }
            TempData["SuccessMessage"] = "Member Created Successfully !";
            return RedirectToAction("Index");
        }


        #endregion

        #region Update Member

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var member = await memberService.GetMemberToUpdateAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not Found";
                return RedirectToAction("Index");
            }
            return View(member);
        }

        [HttpPost]
        public async Task<IActionResult> Edit( int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(updateMember);

            var result = await memberService.UpdateMemberAsync(id , updateMember, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Failed to update member !");
                return View(updateMember);
            }
          
            TempData["SuccessMessage"] = "Member Updated Successfully !";
            return RedirectToAction("Index");
        }

        #endregion

        #region Delete Member

        [HttpGet]
        public async Task<IActionResult> Delete(int id , CancellationToken ct = default)
        {
            var memberVM = await memberService.GetMemberDetailsAsync(id, ct);
            if (memberVM is null)
            {
                TempData["ErrorMessage"] = "Member not Found";
                return RedirectToAction("Index");
            }

            return View(memberVM);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id , CancellationToken ct = default)
        {
            var result = await memberService.DeleteMemberAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Member Deleted Successfully !";
            }
            else 
            {
                TempData["ErrorMessage"] = "Failed to delete member !";
            }

            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Get Photo 

        [HttpGet]
        public async Task<IActionResult> Picture(int id, CancellationToken ct = default)
        {
            var photo = await memberService.GetMemberPhotoAsync(id, ct);
            if (string.IsNullOrEmpty(photo)) return NotFound();  // From Database

            var file = attachmentService.GetFile(photo, "MembersPhoto");
            if (file is null) return NotFound();

            return File(file.Value.stream , file.Value.ContentType);

        }


        #endregion
    }
}
