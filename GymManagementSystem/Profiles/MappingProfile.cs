
using AutoMapper;
using GymManagementSystem.Entities;
using GymManagementSystem.ViewModel.Member;
using GymManagementSystem.ViewModel.Members;
using GymManagementSystem.ViewModel.Membership;
using GymManagementSystem.ViewModel.Trainers;
using GymManagementSystem.Views.Member;
using GymManagementSystem.Views.Trainer;

namespace GymManagementSystem.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapTrainer();
            MapMemberships();
        }

        private void MapMember()
        {
            // Member -> MemberViewModel
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender,
                    opt => opt.MapFrom(src =>
                        src.Gender.ToString()));

            // Member -> MemberDetailsViewModel
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(src =>
                        $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))

                .ForMember(dest => dest.PlanName,
                    opt => opt.MapFrom(src =>
                        src.MemberShips.Select(ms => ms.Plan.Name)
                            .FirstOrDefault()))

                .ForMember(dest => dest.MembershipStartDate,
                    opt => opt.MapFrom(src =>
                        src.MemberShips.Any()
                            ? src.MemberShips.First().StartDate.ToShortDateString()
                            : null))

                .ForMember(dest => dest.MembershipEndDate,
                    opt => opt.MapFrom(src =>
                        src.MemberShips.Any()
                            ? src.MemberShips.First().EndDate.ToShortDateString()
                            : null))

                .ForMember(dest => dest.MembershipStatus,
                    opt => opt.Ignore());

            // CreateMemberViewModel -> Member
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(src => new Address
                    {
                        BuildingNumber = src.BuildingNumber,
                        City = src.City,
                        Street = src.Street
                    }));

            CreateMap<Member, UpdateMemberViewModel>().
                ForMember(des => des.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(des => des.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(des => des.Street, opt => opt.MapFrom(src => src.Address.Street));

        }

        private void MapTrainer()
        {
            // Trainer -> TrainerViewModel
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Specialty,
                    opt => opt.MapFrom(src =>
                        src.Specialty.ToString()));

            // Trainer -> TrainerDetailsViewModel
            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(dest => dest.Gender,
                    opt => opt.MapFrom(src =>
                        src.Gender.ToString()))

                .ForMember(dest => dest.Specialty,
                    opt => opt.MapFrom(src =>
                        src.Specialty.ToString()))

                .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(src =>
                        $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))

                .ForMember(dest => dest.HireDate,
                    opt => opt.MapFrom(src =>
                        src.HireDate.ToShortDateString()));

            CreateMap<Trainer, TrainerToUpdateViewModel>()
    .ForMember(dest => dest.BuildingNumber,
        opt => opt.MapFrom(src => src.Address.BuildingNumber))
    .ForMember(dest => dest.City,
        opt => opt.MapFrom(src => src.Address.City))
    .ForMember(dest => dest.Street,
        opt => opt.MapFrom(src => src.Address.Street));

            // CreateTrainerViewModel -> Trainer
            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(src => new Address
                    {
                        BuildingNumber = src.BuildingNumber,
                        City = src.City,
                        Street = src.Street
                    }))
                .ForMember(dest => dest.HireDate,
                    opt => opt.MapFrom(src => DateTime.Now));
            CreateMap<TrainerToUpdateViewModel, Trainer>()
       .ForMember(dest => dest.Address,
           opt => opt.MapFrom(src => new Address
           {
               BuildingNumber = src.BuildingNumber,
               City = src.City,
               Street = src.Street
           }))
       .ForMember(dest => dest.HireDate,
           opt => opt.Ignore())
       .ForMember(dest => dest.Name,
           opt => opt.Ignore())
       .ForMember(dest => dest.DateOfBirth,
           opt => opt.Ignore())
       .ForMember(dest => dest.Gender,
           opt => opt.Ignore());
        }

        private void MapMemberships()
        {
            CreateMap<MemberShip, MembershipViewModel>()
                .ForMember(dist => dist.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dist => dist.PlanName, opt => opt.MapFrom(src => src.Plan.Name));

            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();


        }

    }
}
