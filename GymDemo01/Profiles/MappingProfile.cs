using AutoMapper;
using GymDemo01.Entities;
using GymSystemDemo.ViewModels.Member;
using GymSystemDemo.ViewModels.MembershipViewModels;
using GymSystemDemo.ViewModels.Session;
using GymSystemDemo.ViewModels.Trainer;
namespace GymSystemDemo.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MemberMapping();
            TrainerMapping();
            MembershipMapping();
            SessionMapping();
        }

        private void MemberMapping()
        {
            CreateMap<Member, MemberViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()));

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(D => D.Address, opt => opt.MapFrom(src => new Address
                {
                    BuildingNumber = src.BuildingNumber,
                    Country = src.City,
                    Street = src.Street
                }));

            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(S => S.Address.BuildingNumber))
                .ForMember(D => D.City, opt => opt.MapFrom(S => S.Address.Country))
                .ForMember(D => D.Street, opt => opt.MapFrom(S => S.Address.Street));

            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(D => D.Name, opt => opt.Ignore())
                .AfterMap((S, D) =>
                {
                    D.Address.BuildingNumber = S.BuildingNumber;
                    D.Address.Country = S.City;
                    D.Address.Street = S.Street;
                    D.UpdatedAt = DateTime.Now;
                });
        }

        private void TrainerMapping()
        {
            CreateMap<Trainer , TrainerViewModel>()
                .ForMember(D => D.Speciality, opt => opt.MapFrom(S => S.Speciality.ToString()))
                .ForMember(D => D.Address, opt => opt.MapFrom(S => $"{S.Address.BuildingNumber} - {S.Address.Street} - {S.Address.Country}"));

            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()))
                .ForMember(D => D.Speciality, opt => opt.MapFrom(S => S.Speciality.ToString()))
                .ForMember(D => D.HireDate, opt => opt.MapFrom(S => S.CreatedAt.ToString("dd MMM yyyy")))
                .ForMember(D => D.Address, opt => opt.MapFrom(S => $"{S.Address.BuildingNumber} - {S.Address.Street} - {S.Address.Country}"));
        
            CreateMap<CreateTrainerViewModel , Trainer>()
                .ForMember(D => D.Speciality, opt => opt.MapFrom(S => S.Speciality))
                .ForMember(D => D.Address, opt => opt.MapFrom(S => new Address
                {
                    BuildingNumber = S.BuildingNumber,
                    Street = S.Street,
                    Country = S.City
                }));

            CreateMap<Trainer, UpdateTrainerViewModel>()
                .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(S => S.Address.BuildingNumber))
                .ForMember(D => D.City, opt => opt.MapFrom(S => S.Address.Country))
                .ForMember(D => D.Street, opt => opt.MapFrom(S => S.Address.Street))
                .ForMember(D => D.Speciality, opt => opt.MapFrom(S => S.Speciality));

            CreateMap<UpdateTrainerViewModel, Trainer>()
                .ForMember(D => D.Name, opt => opt.Ignore())
                .ForMember(D => D.Speciality, opt => opt.MapFrom(S => S.Speciality))
                .AfterMap((S, D) =>
                {
                    D.Address.BuildingNumber = S.BuildingNumber;
                    D.Address.Country = S.City;
                    D.Address.Street = S.Street;
                    D.UpdatedAt = DateTime.Now;
                });
        }

        private void MembershipMapping()
        {
            CreateMap<Membership, MembershipViewModel>()
                .ForMember(D => D.MemberName, opt => opt.MapFrom(S => S.Member.Name))
                .ForMember(D => D.PlanName, opt => opt.MapFrom(S => S.Plan.Name));

            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();

        }

        private void SessionMapping()
        {
            CreateMap<Session, SessionViewModel>()
                 .ForMember(D => D.TrainerName, opt => opt.MapFrom(S => S.Trainer.Name));

            CreateMap<CreateSessionViewModel, Session>();

            CreateMap<Session, UpdateSessionViewModel>().ReverseMap();
        }
    }
}
