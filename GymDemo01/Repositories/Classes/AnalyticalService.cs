using GymDemo01.Entities;
using GymSystemDemo.Repositories.Interfaces;
using GymSystemDemo.Services.Interfaces;
using GymSystemDemo.ViewModels.AnalyticalModels;

namespace GymSystemDemo.Repositories.Classes
{
    public class AnalyticalService : IAnalyticalService
    {
        private readonly IMemberRepository memberRepository;
        private readonly ITrainerRepository trainerRepository;
        private readonly IMembershipRepository membershipRepository;
        private readonly IGenericRepository<Session> sessioRepository;
        private readonly IPlanRepository planRepository;

        public AnalyticalService(IMemberRepository memberRepository,
                                 ITrainerRepository trainerRepository,
                                 IMembershipRepository membershipRepository,
                                 IGenericRepository<Session> sessioRepository,
                                 IPlanRepository planRepository)
        {
            this.memberRepository = memberRepository;
            this.trainerRepository = trainerRepository;
            this.membershipRepository = membershipRepository;
            this.sessioRepository = sessioRepository;
            this.planRepository = planRepository;
        }
        public async Task<AnalyticalViewModel> GetAnalyticalDataAsync(CancellationToken ct = default)
        {
            var now = DateTime.Now;
            var activePlans = await planRepository.GetAllAsync(P => P.InActive, ct);

            return new AnalyticalViewModel
            {
                TotalMembers = await memberRepository.CountAsync(null, ct),
                TotalTrainers = await trainerRepository.CountAsync(null, ct),
                ActiveMembers = await memberRepository.CountAsync(M => M.MemberSubscription.Any(S => S.StartDate <= now && S.EndDate > now)),
                UpcomingSessions = await sessioRepository.CountAsync(S => S.StartDate > now),
                OngoingSessions = await sessioRepository.CountAsync(S => S.StartDate <= now && S.EndDate > now),
                CompletedSessions = await sessioRepository.CountAsync(S => S.EndDate <= now),
                ActivePlans = activePlans.Count()

            };
        }
    }
}
