using FreelancePlatform.Application.DTOs.Orders;
using FreelancePlatform.Application.DTOs.Proposals;
using FreelancePlatform.Application.DTOs.Reviews;
using FreelancePlatform.Application.DTOs.Users;
using FreelancePlatform.Application.Interfaces;
using FreelancePlatform.Domain.Enums;
using FreelancePlatform.Infrastructure.EntityFramework;
using FreelancePlatform.Infrastructure.EntityFramework.DependencyInjection;
using FreelancePlatform.Application.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FreelancePlatform.ConsoleDemo;

public static class ApplicationPersistenceSmokeTest
{
    public static async Task RunAsync()
    {
        var connectionString =
            Environment.GetEnvironmentVariable("FREELANCEPLATFORM_CONNECTION_STRING");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Не задана переменная окружения FREELANCEPLATFORM_CONNECTION_STRING.");
        }

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddInfrastructure(connectionString);
        services.AddApplication();

        await using var serviceProvider = services.BuildServiceProvider();
        await using var scope = serviceProvider.CreateAsyncScope();

        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userService = scope.ServiceProvider.GetRequiredService<IUserService>();
        var orderService = scope.ServiceProvider.GetRequiredService<IOrderService>();
        var contractService = scope.ServiceProvider.GetRequiredService<IContractService>();
        var reviewService = scope.ServiceProvider.GetRequiredService<IReviewService>();

        await using var transaction = await context.Database.BeginTransactionAsync();
        var cancellationToken = CancellationToken.None;

        try
        {
            var id = Random.Shared.Next(1_000_000, 1_500_000_000);

            var client = await userService.CreateAsync(new CreateUserDto
            {
                Id = id,
                Name = "Application заказчик",
                Email = $"application-client-{id}@example.test",
                PasswordHash = "application-smoke-hash",
                Role = UserRole.Client
            }, cancellationToken);

            var freelancer = await userService.CreateAsync(new CreateUserDto
            {
                Id = id + 1,
                Name = "Application исполнитель",
                Email = $"application-freelancer-{id}@example.test",
                PasswordHash = "application-smoke-hash",
                Role = UserRole.Freelancer
            }, cancellationToken);

            Console.WriteLine("- UserService создаёт пользователей через репозитории;");

            var skill = await userService.AddSkillAsync(new AddSkillDto
            {
                Id = id + 7,
                UserId = freelancer.Id,
                Name = "Application C#"
            }, cancellationToken);

            var portfolioItem = await userService.AddPortfolioItemAsync(new AddPortfolioItemDto
            {
                Id = id + 8,
                UserId = freelancer.Id,
                Title = "Application Portfolio",
                Description = "Портфолио, добавленное через прикладной сервис.",
                ImageUrl = "https://example.test/application-portfolio.png"
            }, cancellationToken);

            if (skill.Name != "Application C#" ||
                portfolioItem.Title != "Application Portfolio")
            {
                throw new InvalidOperationException(
                    "UserService некорректно вернул DTO навыка или портфолио.");
            }

            Console.WriteLine("- UserService добавляет навыки и портфолио;");

            var createdOrder = await orderService.CreateAsync(new CreateOrderDto
            {
                Id = id + 2,
                ClientId = client.Id,
                Title = "Проверка Application Layer",
                Description = "Заказ для сквозной проверки прикладных сервисов.",
                Budget = 1500m,
                Category = "Тестирование"
            }, cancellationToken);

            if (createdOrder.ClientId != client.Id ||
                createdOrder.Status != OrderStatus.Open)
            {
                throw new InvalidOperationException(
                    "OrderService некорректно создал заказ или вернул DTO.");
            }

            Console.WriteLine("- OrderService создаёт заказ и возвращает DTO;");

            var proposal = await orderService.AddProposalAsync(new CreateProposalDto
            {
                Id = id + 3,
                OrderId = createdOrder.Id,
                FreelancerId = freelancer.Id,
                Message = "Готов выполнить тестовую работу.",
                ProposedPrice = 1200m
            }, cancellationToken);

            if (proposal.OrderId != createdOrder.Id ||
                proposal.FreelancerId != freelancer.Id ||
                proposal.Status != ProposalStatus.Pending)
            {
                throw new InvalidOperationException(
                    "OrderService некорректно сохранил отклик или вернул DTO.");
            }

            Console.WriteLine("- OrderService сохраняет отклик;");

            var contract = await orderService.AcceptProposalAsync(
                createdOrder.Id,
                proposal.Id,
                id + 4,
                cancellationToken);

            if (contract.Status != ContractStatus.InProgress)
            {
                throw new InvalidOperationException(
                    "Принятие отклика не создало контракт со статусом InProgress.");
            }

            Console.WriteLine("- принятие отклика создаёт и сохраняет контракт;");

            var completedContract = await contractService.CompleteAsync(
                contract.Id,
                cancellationToken);

            if (completedContract.Status != ContractStatus.Completed ||
                completedContract.CompletedAt is null)
            {
                throw new InvalidOperationException(
                    "ContractService не сохранил завершение контракта.");
            }

            Console.WriteLine("- ContractService завершает контракт;");

            var clientReview = await reviewService.AddAsync(new CreateReviewDto
            {
                Id = id + 5,
                ContractId = contract.Id,
                ReviewerId = client.Id,
                TargetUserId = freelancer.Id,
                Rating = 5,
                Comment = "Отличная работа через Application Layer."
            }, cancellationToken);

            var freelancerReview = await reviewService.AddAsync(new CreateReviewDto
            {
                Id = id + 6,
                ContractId = contract.Id,
                ReviewerId = freelancer.Id,
                TargetUserId = client.Id,
                Rating = 4,
                Comment = "Хорошее взаимодействие через Application Layer."
            }, cancellationToken);

            if (clientReview.Rating != 5 || freelancerReview.Rating != 4)
            {
                throw new InvalidOperationException(
                    "ReviewService вернул некорректные DTO отзывов.");
            }

            Console.WriteLine("- ReviewService сохраняет взаимные отзывы;");

            var rejectedOrder = await orderService.CreateAsync(new CreateOrderDto
            {
                Id = id + 9,
                ClientId = client.Id,
                Title = "Проверка отклонения отклика",
                Description = "Второй заказ для проверки RejectProposalAsync.",
                Budget = 500m,
                Category = "Тестирование"
            }, cancellationToken);

            var pendingProposal = await orderService.AddProposalAsync(new CreateProposalDto
            {
                Id = id + 10,
                OrderId = rejectedOrder.Id,
                FreelancerId = freelancer.Id,
                Message = "Отклик для проверки отклонения.",
                ProposedPrice = 450m
            }, cancellationToken);

            var rejectedProposal = await orderService.RejectProposalAsync(
                rejectedOrder.Id,
                pendingProposal.Id,
                cancellationToken);

            if (rejectedProposal.Status != ProposalStatus.Rejected)
            {
                throw new InvalidOperationException(
                    "OrderService не сохранил отклонение отклика.");
            }

            Console.WriteLine("- OrderService отклоняет отклик через доменную модель;");

            var freelancerWithReviews = await userService.GetByIdAsync(
                freelancer.Id, cancellationToken)
                ?? throw new InvalidOperationException(
                    "UserService не смог повторно прочитать исполнителя.");

            var clientWithReviews = await userService.GetByIdAsync(
                client.Id, cancellationToken)
                ?? throw new InvalidOperationException(
                    "UserService не смог повторно прочитать заказчика.");

            var completedOrder = await orderService.GetByIdAsync(
                createdOrder.Id, cancellationToken)
                ?? throw new InvalidOperationException(
                    "OrderService не смог повторно прочитать заказ.");

            if (freelancerWithReviews.Rating != 5m ||
                freelancerWithReviews.Reviews.Count != 1 ||
                clientWithReviews.Rating != 4m ||
                clientWithReviews.Reviews.Count != 1 ||
                completedOrder.Status != OrderStatus.Completed ||
                completedOrder.Proposals.Count != 1 ||
                completedOrder.Proposals.Single().Status != ProposalStatus.Accepted)
            {
                throw new InvalidOperationException(
                    "Повторное чтение DTO не подтвердило сохранённые статусы, отзывы и рейтинги.");
            }

            var freelancerReviews = await reviewService.GetForUserAsync(
                freelancer.Id, cancellationToken);

            if (freelancerReviews.Count != 1 ||
                freelancerReviews.Single().ContractId != contract.Id)
            {
                throw new InvalidOperationException(
                    "ReviewService некорректно возвращает отзывы пользователя.");
            }

            // Проверяем методы получения списков: они используют AsNoTracking
            // и должны загружать все навигации, необходимые для DTO.
            var allUsers = await userService.GetAllAsync(cancellationToken);
            var listedFreelancer = allUsers.FirstOrDefault(user => user.Id == freelancer.Id)
                ?? throw new InvalidOperationException(
                    "UserService.GetAllAsync не вернул созданного исполнителя.");

            if (listedFreelancer.Reviews.Count != 1 ||
                listedFreelancer.Reviews.Single().TargetUserId != freelancer.Id ||
                listedFreelancer.Reviews.Single().ReviewerId != client.Id ||
                listedFreelancer.Rating != 5m ||
                listedFreelancer.Skills.Count != 1 ||
                listedFreelancer.Skills.Single().Name != "Application C#" ||
                listedFreelancer.Portfolio.Count != 1 ||
                listedFreelancer.Portfolio.Single().Title != "Application Portfolio")
            {
                throw new InvalidOperationException(
                    "UserService.GetAllAsync некорректно преобразовал отзывы пользователя.");
            }

            var allOrders = await orderService.GetAllAsync(cancellationToken);
            var listedOrder = allOrders.FirstOrDefault(item => item.Id == createdOrder.Id)
                ?? throw new InvalidOperationException(
                    "OrderService.GetAllAsync не вернул созданный заказ.");

            if (listedOrder.Proposals.Count != 1 ||
                listedOrder.Proposals.Single().FreelancerId != freelancer.Id ||
                listedOrder.Proposals.Single().FreelancerName != freelancer.Name ||
                listedOrder.Proposals.Single().Status != ProposalStatus.Accepted)
            {
                throw new InvalidOperationException(
                    "OrderService.GetAllAsync некорректно загрузил отклики или исполнителя.");
            }

            var rejectedOrderFromList = allOrders.FirstOrDefault(item => item.Id == rejectedOrder.Id)
                ?? throw new InvalidOperationException(
                    "OrderService.GetAllAsync не вернул заказ с отклонённым откликом.");

            if (rejectedOrderFromList.Status != OrderStatus.Open ||
                rejectedOrderFromList.Proposals.Count != 1 ||
                rejectedOrderFromList.Proposals.Single().Status != ProposalStatus.Rejected)
            {
                throw new InvalidOperationException(
                    "Отклонение отклика некорректно сохранило состояние заказа или отклика.");
            }

            Console.WriteLine("- сервисы повторно загружают DTO из PostgreSQL;");
            Console.WriteLine("- методы GetAllAsync возвращают связанные данные и корректные DTO;");
            Console.WriteLine("- статусы, отзывы и рейтинги соответствуют данным БД;");
            Console.WriteLine("Проверка Application Layer с PostgreSQL завершилась успешно.");
        }
        finally
        {
            await transaction.RollbackAsync(cancellationToken);
            Console.WriteLine("Тестовые записи Application Layer отменены через Rollback.");
        }
    }
}
