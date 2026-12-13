using AutoMapper;
using FreelancePlatform.Application.DTOs.Contracts;
using FreelancePlatform.Application.DTOs.Orders;
using FreelancePlatform.Application.DTOs.Proposals;
using FreelancePlatform.Application.DTOs.Reviews;
using FreelancePlatform.Application.DTOs.Users;
using FreelancePlatform.Application.Mappings;
using FreelancePlatform.Domain.Entities;
using FreelancePlatform.Domain.Enums;
using FreelancePlatform.ValueObjects.Objects;
using Microsoft.Extensions.Logging.Abstractions;

namespace FreelancePlatform.ConsoleDemo;

public static class ApplicationSmokeTest
{
    public static void Run()
    {
        var configuration = new MapperConfiguration(
            config => config.AddProfile<FreelancePlatformMappingProfile>(),
            NullLoggerFactory.Instance);

        configuration.AssertConfigurationIsValid();

        var mapper = configuration.CreateMapper();

        var client = mapper.Map<User>(new CreateUserDto
        {
            Id = 101,
            Name = "Тестовый заказчик",
            Email = "app-client@example.test",
            PasswordHash = "test-hash",
            Role = UserRole.Client
        });

        var freelancer = mapper.Map<User>(new CreateUserDto
        {
            Id = 102,
            Name = "Тестовый исполнитель",
            Email = "app-freelancer@example.test",
            PasswordHash = "test-hash",
            Role = UserRole.Freelancer
        });

        freelancer.AddSkill(new Skill(103, new Title("C#")));
        freelancer.AddPortfolioItem(new PortfolioItem(
            104,
            new Title("Тестовый проект"),
            new Description("Проект для проверки AutoMapper."),
            new ImageUrl("https://example.test/project.png")));

        var order = mapper.Map<Order>(
            new CreateOrderDto
            {
                Id = 105,
                ClientId = client.Id,
                Title = "Проверка Application Layer",
                Description = "Тестовое описание заказа.",
                Budget = 1000m,
                Category = "Тестирование"
            },
            options => options.Items["Client"] = client);

        var proposal = mapper.Map<Proposal>(
            new CreateProposalDto
            {
                Id = 106,
                OrderId = order.Id,
                FreelancerId = freelancer.Id,
                Message = "Готов выполнить работу.",
                ProposedPrice = 900m
            },
            options =>
            {
                options.Items["Order"] = order;
                options.Items["Freelancer"] = freelancer;
            });

        order.AddProposal(proposal);

        var contract = order.AcceptProposal(proposal, 107);
        contract.Complete();

        var review = mapper.Map<Review>(
            new CreateReviewDto
            {
                Id = 108,
                ContractId = contract.Id,
                ReviewerId = client.Id,
                TargetUserId = freelancer.Id,
                Rating = 5,
                Comment = "Отличная работа."
            },
            options =>
            {
                options.Items["Contract"] = contract;
                options.Items["Reviewer"] = client;
                options.Items["TargetUser"] = freelancer;
            });

        freelancer.AddReview(review);

        var userDto = mapper.Map<UserDto>(freelancer);
        var orderDto = mapper.Map<OrderDto>(order);
        var proposalDto = mapper.Map<ProposalDto>(proposal);
        var contractDto = mapper.Map<ContractDto>(contract);
        var reviewDto = mapper.Map<ReviewDto>(review);

        if (userDto.Rating != 5m ||
            userDto.Skills.Count != 1 ||
            userDto.Portfolio.Count != 1 ||
            userDto.Reviews.Count != 1 ||
            orderDto.Proposals.Count != 1 ||
            proposalDto.FreelancerId != freelancer.Id ||
            contractDto.Status != ContractStatus.Completed ||
            reviewDto.Rating != 5)
        {
            throw new InvalidOperationException(
                "Проверка DTO и AutoMapper завершилась с некорректными результатами.");
        }

        Console.WriteLine("Проверка Application Layer завершилась успешно:");
        Console.WriteLine("- конфигурация AutoMapper корректна;");
        Console.WriteLine("- DTO создания преобразуются в доменные сущности;");
        Console.WriteLine("- доменные сущности преобразуются в DTO получения;");
        Console.WriteLine("- коллекции навыков, портфолио, откликов и отзывов преобразуются;");
    }
}
