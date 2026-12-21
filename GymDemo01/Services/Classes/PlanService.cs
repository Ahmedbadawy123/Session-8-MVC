using GymDemo01.Entities;
using GymSystemDemo.Repositories.Interfaces;
using GymSystemDemo.Services.Interfaces;
using GymSystemDemo.ViewModels.Plan;

namespace GymSystemDemo.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository planRepo;
        private readonly IMembershipRepository membershipRepo;

        public PlanService(IPlanRepository planRepo , IMembershipRepository membershipRepo)
        {
            this.planRepo = planRepo;
            this.membershipRepo = membershipRepo;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlanAsync(CancellationToken ct = default)
        {
            var plans = await planRepo.GetAllAsync(null);

            // Cast From Plan To PlanViewModel 
            var planVM = plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                DurationDays = P.DurationDays,
                Price = P.Price,
                IsActive = P.InActive
            });
            return planVM;
        }

        public async Task<EditPlanViewModel> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            // Get The Plan From Source [Database]
            var plan = await planRepo.GetByIdAsync(id);
            if (plan == null || !plan.InActive) return null; // Plan Not Found Or InActive

            var HasMemberships = await membershipRepo
              .AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct); // The Expression Delegate
            if (HasMemberships) return null; // Plan Has Active Memberships

            // Plan -> planVM [Manual Mapping]
            EditPlanViewModel planVM = new EditPlanViewModel()
            {
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
            return planVM;
        }

        public async Task<bool> UpdatePlanAsync(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            // Get The Plan From Source [Database]
            var planDB = await planRepo.GetByIdAsync(id);
            if (planDB == null || !planDB.InActive) return false; // Plan Not Found Or InActive
            var HasMemberships = await membershipRepo
                                .AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct); // The Expression Delegate
            if (HasMemberships) return false; // Plan Has Active Memberships

            // Ready To Update
            // Updated Local [App]
            // Manual Mapping :
            planDB.Price = plan.Price;
            planDB.Description = plan.Description;
            planDB.DurationDays = plan.DurationDays;
            planDB.UpdatedAt = DateTime.Now;

            // Update on Database -> SaveChanges() -> DbContext -> Repo
            var result = await planRepo.UpdateAsync(ct);
            if (result > 0) return true; // Updated Successfully
            return false; // Failed To Update -> Else

        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            // Get The Plan From Source [Database]
            var plan = await planRepo.GetPlanByIdAsync(id , ct);
            if (plan == null) return false; // Plan Not Found
            
            var HasMemberships = await membershipRepo
                                .AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now);
            if (HasMemberships) return false;

            // Soft Delete [Toggle Status]
            // True           False
            // False          True
            plan.InActive = !plan.InActive;
            plan.UpdatedAt = DateTime.Now;

            // Save Changes 
            return await planRepo.UpdateAsync(ct) > 0; 
        }
    }
}
