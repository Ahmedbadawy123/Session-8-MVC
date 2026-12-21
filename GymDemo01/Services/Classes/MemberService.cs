using AutoMapper;
using GymDemo01.Entities;
using GymSystemDemo.Repositories.Interfaces;
using GymSystemDemo.Services.Interfaces;
using GymSystemDemo.ViewModels.Member;

namespace GymSystemDemo.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository memberRepo;
        private readonly IMapper mapper;
        private readonly IGenericRepository<Membership> membershipRepo;
        private readonly IAttachmentService attachmentService;

        // Inject MemberRepository From The Container
        // Inhect AutoMapper From The Container
        public MemberService(IMemberRepository memberRepo ,
                             IMapper mapper , 
                             IGenericRepository<Membership> membershipRepo,
                             IAttachmentService attachmentService)
        {
            this.memberRepo = memberRepo;
            this.mapper = mapper;
            this.membershipRepo = membershipRepo;
            this.attachmentService = attachmentService;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await memberRepo.GetAllAsync(ct);

            //AutoMapping [Automatic]
            var memberVM = mapper.Map<IEnumerable<MemberViewModel>>(members);

            return memberVM;
        }
        public async Task<MemberDetailsViewModel> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetByIdAsync(id, ct);
            if (member == null)
                return null;

            // Member -> MemberDetailsViewModel
           var memberVM = new MemberDetailsViewModel()
           {
               Id = member.Id,
               Name = member.Name,
               Email = member.Email,
               Phone = member.Phone,
               Gender = member.Gender.ToString(),
               DateOfBirth = member.DateOfBirth.ToString("yyyy-MM-dd"),
               Address = $"{member.Address.BuildingNumber} - {member.Address.Street} - {member.Address.Country}"
           };
            return memberVM;
        }
        public async Task<bool> AddAsync(CreateMemberViewModel createMember, CancellationToken ct = default)
        {
            // Check Email Or Phone Are Existed Or NOT
            if (await memberRepo.AnyAsync(M => M.Email == createMember.Email))
                return false;

            if (await memberRepo.AnyAsync(M => M.Phone == createMember.Phone))
                return false;

            // Create New Member
            // CreateMemberViewModel -> Member -> AutoMapping

           using var stream = createMember.PhotoFile.OpenReadStream();

            var photo = await attachmentService.UploadAsync(stream, createMember.PhotoFile.FileName, "MembersPhoto");

            // Upload Member Photo 


            var member = mapper.Map<Member>(createMember);
            member.Photo = photo; // For Photo

            var result = await memberRepo.AddAsync(member, ct) >0;

            if (result == false)  // If Member Failed To Upload The Photo Delete The Photo From The Database
            {
                attachmentService.Delete(member.Photo, "MembersPhoto");
            }
            return result;
        }
        public async Task<UpdateMemberViewModel> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(M => M.Id == id, ct);
            //var member2 = await memberRepo.GetByIdAsync(id, ct); both are Correct

            if (member == null) return null;

            // Member -> UpdateMemberViewModel
            var memberVM = mapper.Map<UpdateMemberViewModel>(member);
            return memberVM;
        }
        public async Task<bool> UpdateMemberAsync(int id, UpdateMemberViewModel updateMember, CancellationToken ct = default)
        {
            var member = await memberRepo.GetFirstOrDefault(M => M.Id == id, ct);
            if (member is null) return false;

            // Check Email Or Phone Are Unique 
            if (await memberRepo.AnyAsync(M => M.Email == updateMember.Email && M.Id != id))
                return false;
            if (await memberRepo.AnyAsync(M => M.Phone == updateMember.Phone && M.Id != id))
                return false;

            // Update Member
            // UpdateMemberViewModel -> Member -> AutoMapping
            mapper.Map(updateMember, member);

            // Update Async
            return await memberRepo.UpdateAsync(ct) > 0;  // > 0 means Save Changes Successfully
        }
        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
           var member = await memberRepo.GetFirstOrDefault(M => M.Id == id,  ct);
            if (member is null) return false;

            // Delete Member 
            // Business Rule : You Cannot Delete Member Has Active Membership 

            var flag = await membershipRepo.AnyAsync(M => M.MemberId == id && M.EndDate > DateTime.Now , ct);
            if (flag) return false;

            var result = await memberRepo.DeleteAsync(member, ct) > 0;
            if (result && member.Photo is not null) // If There Is Photo
            {
                attachmentService.Delete(member.Photo, "MembersPhoto");
            }
            return result;


        }
        public async Task<string?> GetMemberPhotoAsync(int memberId, CancellationToken ct = default)
        {
            return await memberRepo.GetPhotoAsync(memberId, ct);
        }
    }
}
