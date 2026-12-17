using AutoMapper;
using FreelancePlatform.Application.DTOs.Contracts;
using FreelancePlatform.Application.DTOs.Orders;
using FreelancePlatform.Application.DTOs.Proposals;
using FreelancePlatform.Application.DTOs.Reviews;
using FreelancePlatform.Application.DTOs.Users;
using FreelancePlatform.Domain.Entities;
using FreelancePlatform.ValueObjects.Objects;

namespace FreelancePlatform.Application.Mappings;

public sealed class FreelancePlatformMappingProfile : Profile
{
    public FreelancePlatformMappingProfile()
    {
        CreateMap<CreateUserDto, User>()
            .ConstructUsing(source => new User(
                source.Id,
                new UserName(source.Name),
                new Email(source.Email),
                new PasswordHash(source.PasswordHash),
                source.Role))
            .ForAllMembers(options => options.Ignore());

        CreateMap<User, UserDto>()
            .ForMember(destination => destination.Name,
                options => options.MapFrom(source => source.Name.Value))
            .ForMember(destination => destination.Email,
                options => options.MapFrom(source => source.Email.Value));

        CreateMap<AddSkillDto, Skill>()
            .ConstructUsing(source => new Skill(
                source.Id,
                new Title(source.Name)))
            .ForAllMembers(options => options.Ignore());

        CreateMap<AddPortfolioItemDto, PortfolioItem>()
            .ConstructUsing(source => new PortfolioItem(
                source.Id,
                new Title(source.Title),
                new Description(source.Description),
                new ImageUrl(source.ImageUrl)))
            .ForAllMembers(options => options.Ignore());

        CreateMap<Skill, SkillDto>()
            .ForMember(destination => destination.Name,
                options => options.MapFrom(source => source.Name.Value));

        CreateMap<PortfolioItem, PortfolioItemDto>()
            .ForMember(destination => destination.Title,
                options => options.MapFrom(source => source.Title.Value))
            .ForMember(destination => destination.Description,
                options => options.MapFrom(source => source.Description.Value))
            .ForMember(destination => destination.ImageUrl,
                options => options.MapFrom(source => source.ImageUrl.Value));

        CreateMap<CreateOrderDto, Order>()
            .ConstructUsing((source, context) => new Order(
                source.Id,
                context.Items["Client"] as User
                    ?? throw new InvalidOperationException("Для создания заказа не передан заказчик."),
                new Title(source.Title),
                new Description(source.Description),
                new Money(source.Budget),
                new CategoryName(source.Category)))
            .ForAllMembers(options => options.Ignore());

        CreateMap<Order, OrderDto>()
            .ForMember(destination => destination.ClientId,
                options => options.MapFrom(source => source.Client.Id))
            .ForMember(destination => destination.ClientName,
                options => options.MapFrom(source => source.Client.Name.Value))
            .ForMember(destination => destination.Title,
                options => options.MapFrom(source => source.Title.Value))
            .ForMember(destination => destination.Description,
                options => options.MapFrom(source => source.Description.Value))
            .ForMember(destination => destination.Budget,
                options => options.MapFrom(source => source.Budget.Value))
            .ForMember(destination => destination.Category,
                options => options.MapFrom(source => source.Category.Value));

        CreateMap<CreateProposalDto, Proposal>()
            .ConstructUsing((source, context) => new Proposal(
                source.Id,
                context.Items["Order"] as Order
                    ?? throw new InvalidOperationException("Для создания отклика не передан заказ."),
                context.Items["Freelancer"] as User
                    ?? throw new InvalidOperationException("Для создания отклика не передан исполнитель."),
                new Description(source.Message),
                new Money(source.ProposedPrice)))
            .ForAllMembers(options => options.Ignore());

        CreateMap<Proposal, ProposalDto>()
            .ForMember(destination => destination.OrderId,
                options => options.MapFrom(source => source.Order.Id))
            .ForMember(destination => destination.FreelancerId,
                options => options.MapFrom(source => source.Freelancer.Id))
            .ForMember(destination => destination.FreelancerName,
                options => options.MapFrom(source => source.Freelancer.Name.Value))
            .ForMember(destination => destination.Message,
                options => options.MapFrom(source => source.Message.Value))
            .ForMember(destination => destination.ProposedPrice,
                options => options.MapFrom(source => source.ProposedPrice.Value));

        CreateMap<Contract, ContractDto>()
            .ForMember(destination => destination.OrderId,
                options => options.MapFrom(source => source.Order.Id))
            .ForMember(destination => destination.ClientId,
                options => options.MapFrom(source => source.Client.Id))
            .ForMember(destination => destination.FreelancerId,
                options => options.MapFrom(source => source.Freelancer.Id));

        CreateMap<CreateReviewDto, Review>()
            .ConstructUsing((source, context) => new Review(
                source.Id,
                context.Items["Contract"] as Contract
                    ?? throw new InvalidOperationException("Для создания отзыва не передан контракт."),
                context.Items["Reviewer"] as User
                    ?? throw new InvalidOperationException("Для создания отзыва не передан автор."),
                context.Items["TargetUser"] as User
                    ?? throw new InvalidOperationException("Для создания отзыва не передан получатель."),
                new Rating(source.Rating),
                new ReviewComment(source.Comment)))
            .ForAllMembers(options => options.Ignore());

        CreateMap<Review, ReviewDto>()
            .ForMember(destination => destination.ContractId,
                options => options.MapFrom(source => source.Contract.Id))
            .ForMember(destination => destination.ReviewerId,
                options => options.MapFrom(source => source.Reviewer.Id))
            .ForMember(destination => destination.TargetUserId,
                options => options.MapFrom(source => source.TargetUser.Id))
            .ForMember(destination => destination.Rating,
                options => options.MapFrom(source => source.Rating.Value))
            .ForMember(destination => destination.Comment,
                options => options.MapFrom(source => source.Comment.Value));
    }
}
