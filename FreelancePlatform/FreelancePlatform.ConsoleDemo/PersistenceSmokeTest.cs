using FreelancePlatform.Domain.Entities;
using FreelancePlatform.Domain.Enums;
using FreelancePlatform.Domain.Exceptions;
using FreelancePlatform.Infrastructure.EntityFramework;
using FreelancePlatform.Infrastructure.EntityFramework.Repositories;
using FreelancePlatform.ValueObjects.Exceptions;
using FreelancePlatform.ValueObjects.Objects;
using FreelancePlatform.ValueObjects.Validators;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FreelancePlatform.ConsoleDemo;

public static class PersistenceSmokeTest
{
    public static async Task RunAsync()
    {
        VerifyDomainRules();

        var connectionString =
            Environment.GetEnvironmentVariable("FREELANCEPLATFORM_CONNECTION_STRING");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Не задана переменная окружения FREELANCEPLATFORM_CONNECTION_STRING.");
        }

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        await using var context = new ApplicationDbContext(options);
        await using var transaction = await context.Database.BeginTransactionAsync();

        try
        {
            var id = Guid.NewGuid();

            var client = new User(
                new UserName("Тестовый заказчик"),
                new Email($"client-{id}@example.test"),
                new PasswordHash("smoke-test-hash"),
                UserRole.Client);

            var freelancer = new User(
                new UserName("Тестовый исполнитель"),
                new Email($"freelancer-{id}@example.test"),
                new PasswordHash("smoke-test-hash"),
                UserRole.Freelancer);

            freelancer.AddSkill(new Skill(
                new Title("Тестовый навык")));

            freelancer.AddPortfolioItem(new PortfolioItem(
                new Title("Тестовый проект"),
                new Description("Элемент портфолио для проверки сохранения."),
                new ImageUrl("https://example.test/portfolio.png")));

            var userRepository = new EFUserRepository(context);

            var missingUser = await userRepository.GetByIdAsync(Guid.NewGuid(), CancellationToken.None);
            if (missingUser is not null)
            {
                throw new InvalidOperationException(
                    "По несуществующему идентификатору ожидался null.");
            }

            Console.WriteLine("- отсутствующий пользователь корректно возвращает null;");

            _ = await userRepository.AddAsync(client, CancellationToken.None)
                ?? throw new InvalidOperationException("Не удалось сохранить заказчика.");
            _ = await userRepository.AddAsync(freelancer, CancellationToken.None)
                ?? throw new InvalidOperationException("Не удалось сохранить исполнителя.");

            context.ChangeTracker.Clear();

            var loadedClient = await userRepository.GetByIdAsync(client.Id, CancellationToken.None)
                ?? throw new InvalidOperationException("Не удалось прочитать заказчика из БД.");

            var loadedFreelancer = await userRepository.GetByIdAsync(freelancer.Id, CancellationToken.None)
                ?? throw new InvalidOperationException("Не удалось прочитать исполнителя из БД.");

            if (loadedFreelancer.Skills.Count != 1 ||
                loadedFreelancer.Portfolio.Count != 1)
            {
                throw new InvalidOperationException(
                    "Навыки или портфолио не загрузились вместе с пользователем.");
            }

            loadedFreelancer.AddSkill(new Skill(
                new Title("Дополнительный тестовый навык")));

            if (!await userRepository.UpdateAsync(loadedFreelancer, CancellationToken.None))
                throw new InvalidOperationException("Не удалось обновить пользователя.");

            context.ChangeTracker.Clear();

            loadedFreelancer = await userRepository.GetByIdAsync(freelancer.Id, CancellationToken.None)
                ?? throw new InvalidOperationException(
                    "Не удалось повторно прочитать исполнителя после обновления.");

            if (loadedFreelancer.Skills.Count != 2)
            {
                throw new InvalidOperationException(
                    "Изменение коллекции навыков пользователя не сохранилось.");
            }

            var order = new Order(
                loadedClient,
                new Title("Проверка сохранения заказа"),
                new Description("Тестовая запись, которая будет отменена транзакцией."),
                new Money(1250m),
                new CategoryName("Тестирование"));

            order.AddProposal(new Proposal(
                order,
                loadedFreelancer,
                new Description("Тестовый отклик."),
                new Money(1100m)));

            var orderRepository = new EFOrderRepository(context);
            _ = await orderRepository.AddAsync(order, CancellationToken.None)
                ?? throw new InvalidOperationException("Не удалось сохранить заказ.");

            context.ChangeTracker.Clear();

            var loadedOrder = await orderRepository.GetByIdAsync(order.Id, CancellationToken.None)
                ?? throw new InvalidOperationException("Не удалось прочитать заказ из БД.");

            if (loadedOrder.Proposals.Count != 1 ||
                loadedOrder.Proposals.Single().Freelancer.Id != freelancer.Id)
            {
                throw new InvalidOperationException(
                    "Отклик или связанный исполнитель не загрузились вместе с заказом.");
            }

            // Проверяем ограничение PostgreSQL напрямую, минуя доменный метод AddProposal.
            // Это подтверждает, что уникальность защищена не только кодом Domain.
            var duplicateProposal = new Proposal(
                loadedOrder,
                loadedOrder.Proposals.Single().Freelancer,
                new Description("Повторный тестовый отклик."),
                new Money(1050m));

            context.Proposals.Add(duplicateProposal);

            try
            {
                await context.SaveChangesAsync(CancellationToken.None);

                throw new InvalidOperationException(
                    "База данных разрешила повторный отклик того же исполнителя на заказ.");
            }
            catch (DbUpdateException exception)
                when (exception.GetBaseException() is PostgresException postgresException &&
                      postgresException.SqlState == PostgresErrorCodes.UniqueViolation)
            {
                context.ChangeTracker.Clear();
                Console.WriteLine("- повторный отклик отклонён уникальным индексом PostgreSQL;");
            }

            loadedOrder = await orderRepository.GetByIdAsync(order.Id, CancellationToken.None)
                ?? throw new InvalidOperationException(
                    "Не удалось повторно прочитать заказ после проверки уникальности отклика.");

            // Приём отклика переводит заказ в работу и создаёт контракт.
            var acceptedProposal = loadedOrder.Proposals.Single();
            var contract = loadedOrder.AcceptProposal(acceptedProposal);
            context.Contracts.Add(contract);

            if (!await orderRepository.UpdateAsync(loadedOrder, CancellationToken.None))
                throw new InvalidOperationException(
                    "Не удалось сохранить принятие отклика и создание контракта.");

            if (contract.Status != ContractStatus.InProgress)
                throw new InvalidOperationException("Контракт не перешёл в статус InProgress.");

            // Завершение контракта должно завершить и связанный заказ.
            contract.Complete();
            await context.SaveChangesAsync(CancellationToken.None);

            context.ChangeTracker.Clear();

            var updatedOrder = await orderRepository.GetByIdAsync(order.Id, CancellationToken.None)
                ?? throw new InvalidOperationException("Не удалось повторно прочитать заказ.");

            var updatedContract = await context.Contracts
                .FirstOrDefaultAsync(item => item.Id == contract.Id, CancellationToken.None)
                ?? throw new InvalidOperationException("Не удалось прочитать контракт из БД.");

            if (updatedOrder.Status != OrderStatus.Completed ||
                updatedContract.Status != ContractStatus.Completed ||
                updatedContract.CompletedAt is null)
            {
                throw new InvalidOperationException(
                    "Завершение контракта или связанного заказа не сохранилось в PostgreSQL.");
            }

            // Создаём взаимные отзывы после завершения контракта.
            context.ChangeTracker.Clear();

            var reviewContract = await context.Contracts
                .Include(item => item.Order)
                .Include(item => item.Client)
                .Include(item => item.Freelancer)
                .FirstOrDefaultAsync(item => item.Id == contract.Id, CancellationToken.None)
                ?? throw new InvalidOperationException("Не удалось загрузить контракт для отзывов.");

            var reviewForFreelancer = new Review(
                reviewContract,
                reviewContract.Client,
                reviewContract.Freelancer,
                new Rating(5),
                new ReviewComment("Отличная работа."));

            var reviewForClient = new Review(
                reviewContract,
                reviewContract.Freelancer,
                reviewContract.Client,
                new Rating(4),
                new ReviewComment("Хорошая коммуникация."));

            reviewContract.Freelancer.AddReview(reviewForFreelancer);
            reviewContract.Client.AddReview(reviewForClient);

            await context.SaveChangesAsync(CancellationToken.None);
            context.ChangeTracker.Clear();

            var freelancerWithReviews = await userRepository.GetByIdAsync(
                freelancer.Id, CancellationToken.None)
                ?? throw new InvalidOperationException("Не удалось загрузить отзывы исполнителя.");

            var clientWithReviews = await userRepository.GetByIdAsync(
                client.Id, CancellationToken.None)
                ?? throw new InvalidOperationException("Не удалось загрузить отзывы заказчика.");

            if (freelancerWithReviews.Reviews.Count != 1 ||
                freelancerWithReviews.Rating != 5m ||
                freelancerWithReviews.Reviews.Single().Reviewer.Id != client.Id ||
                freelancerWithReviews.Reviews.Single().Contract.Id != contract.Id)
            {
                throw new InvalidOperationException(
                    "Отзыв исполнителя или его рейтинг некорректно сохранился/загрузился.");
            }

            if (clientWithReviews.Reviews.Count != 1 ||
                clientWithReviews.Rating != 4m ||
                clientWithReviews.Reviews.Single().Reviewer.Id != freelancer.Id ||
                clientWithReviews.Reviews.Single().Contract.Id != contract.Id)
            {
                throw new InvalidOperationException(
                    "Отзыв заказчика или его рейтинг некорректно сохранился/загрузился.");
            }

            Console.WriteLine("- взаимные отзывы сохранены и загружены;");
            Console.WriteLine("- рейтинг пользователей корректно рассчитан;");

            // UserRepository загрузил отзывы вместе с контрактами и начал их отслеживать.
            // Повторно получаем контракт из текущего DbContext, чтобы использовать тот же экземпляр.
            var trackedReviewContract = await context.Contracts
                .Include(item => item.Client)
                .Include(item => item.Freelancer)
                .FirstOrDefaultAsync(item => item.Id == contract.Id, CancellationToken.None)
                ?? throw new InvalidOperationException(
                    "Не удалось получить отслеживаемый контракт для проверки уникальности отзывов.");

            // Проверяем уникальное ограничение БД напрямую, обходя User.AddReview.
            var duplicateReview = new Review(
                trackedReviewContract,
                trackedReviewContract.Client,
                trackedReviewContract.Freelancer,
                new Rating(3),
                new ReviewComment("Повторный отзыв для проверки ограничения БД."));

            context.Reviews.Add(duplicateReview);

            try
            {
                await context.SaveChangesAsync(CancellationToken.None);

                throw new InvalidOperationException(
                    "База данных разрешила повторный отзыв участника по одному контракту.");
            }
            catch (DbUpdateException exception)
                when (exception.GetBaseException() is PostgresException postgresException &&
                      postgresException.SqlState == PostgresErrorCodes.UniqueViolation)
            {
                context.ChangeTracker.Clear();
                Console.WriteLine("- повторный отзыв отклонён уникальным индексом PostgreSQL;");
            }

            // Проверяем уникальный индекс Email на стороне PostgreSQL.
            context.ChangeTracker.Clear();

            var duplicateEmailUser = new User(
                new UserName("Дубликат Email"),
                new Email($"client-{id}@example.test"),
                new PasswordHash("smoke-test-hash"),
                UserRole.Client);

            try
            {
                _ = await userRepository.AddAsync(duplicateEmailUser, CancellationToken.None);

                throw new InvalidOperationException(
                    "База данных разрешила добавить пользователя с повторным Email.");
            }
            catch (DbUpdateException exception)
                when (exception.GetBaseException() is PostgresException postgresException &&
                      postgresException.SqlState == PostgresErrorCodes.UniqueViolation)
            {
                context.ChangeTracker.Clear();
                Console.WriteLine("- повторный Email отклонён уникальным индексом PostgreSQL;");
            }

            Console.WriteLine("Проверка EF Core завершилась успешно:");
            Console.WriteLine("- пользователь сохранён и прочитан;");
            Console.WriteLine("- навыки и портфолио сохранены и загружены;");
            Console.WriteLine("- добавление навыка к загруженному пользователю сохранено;");
            Console.WriteLine("- заказ и отклик сохранены и прочитаны;");
            Console.WriteLine("- связанный исполнитель загружен;");
            Console.WriteLine("- изменение статуса заказа сохранено;");
            Console.WriteLine("- взаимные отзывы и рейтинг сохранены;");
            Console.WriteLine("Тестовые записи будут отменены через Rollback.");
        }
        finally
        {
            await transaction.RollbackAsync();
        }
    }

    private static void VerifyDomainRules()
    {
        var id = Guid.NewGuid();

        var client = new User(
            new UserName("Проверка домена"),
            new Email($"domain-client-{id}@example.test"),
            new PasswordHash("domain-test-hash"),
            UserRole.Client);

        var freelancer = new User(
            new UserName("Проверка исполнителя"),
            new Email($"domain-freelancer-{id}@example.test"),
            new PasswordHash("domain-test-hash"),
            UserRole.Freelancer);

        try
        {
            client.AddSkill(new Skill(new Title("Недопустимый навык")));
            throw new InvalidOperationException(
                "Заказчик смог добавить навык, предназначенный для профиля исполнителя.");
        }
        catch (InvalidUserRoleException)
        {
            Console.WriteLine("- заказчик не может добавлять навыки;");
        }

        try
        {
            client.AddPortfolioItem(new PortfolioItem(
                new Title("Недопустимое портфолио"),
                new Description("Портфолио заказчика."),
                new ImageUrl("https://example.test/client-portfolio.png")));

            throw new InvalidOperationException(
                "Заказчик смог добавить элемент портфолио исполнителя.");
        }
        catch (InvalidUserRoleException)
        {
            Console.WriteLine("- заказчик не может добавлять элементы портфолио;");
        }

        var order = new Order(
            client,
            new Title("Доменная проверка"),
            new Description("Проверка бизнес-правил без обращения к БД."),
            new Money(100m),
            new CategoryName("Тестирование"));

        var proposal = new Proposal(
            order,
            freelancer,
            new Description("Первый отклик."),
            new Money(90m));

        order.AddProposal(proposal);

        var secondFreelancer = new User(
            new UserName("Второй исполнитель"),
            new Email($"second-freelancer-{id}@example.test"),
            new PasswordHash("domain-test-hash"),
            UserRole.Freelancer);

        var secondProposal = new Proposal(
            order,
            secondFreelancer,
            new Description("Второй отклик."),
            new Money(95m));

        order.AddProposal(secondProposal);

        try
        {
            order.AddProposal(new Proposal(
                order,
                freelancer,
                new Description("Повторный отклик."),
                new Money(80m)));

            throw new InvalidOperationException(
                "Домен разрешил исполнителю отправить повторный отклик.");
        }
        catch (DuplicateProposalException)
        {
            Console.WriteLine("- домен запрещает повторный отклик исполнителя;");
        }

        var anotherOrder = new Order(
            client,
            new Title("Другой заказ"),
            new Description("Заказ для проверки принадлежности отклика."),
            new Money(200m),
            new CategoryName("Тестирование"));

        try
        {
            anotherOrder.AcceptProposal(proposal);

            throw new InvalidOperationException(
                "Домен разрешил принять отклик, принадлежащий другому заказу.");
        }
        catch (ProposalNotFoundException)
        {
            Console.WriteLine("- домен не принимает отклик чужого заказа;");
        }

        var foreignProposalWithSameId = new Proposal(
            anotherOrder,
            freelancer,
            new Description("Отклик с совпадающим идентификатором из другого заказа."),
            new Money(85m));

        try
        {
            order.AcceptProposal(foreignProposalWithSameId);

            throw new InvalidOperationException(
                "Домен принял одноимённый отклик, принадлежащий другому заказу.");
        }
        catch (ProposalNotFoundException)
        {
            Console.WriteLine("- домен проверяет заказ даже при совпадении ID отклика;");
        }

        var incompleteOrder = new Order(
            client,
            new Title("Незавершённый контракт"),
            new Description("Контракт создан для проверки запрета раннего отзыва."),
            new Money(150m),
            new CategoryName("Тестирование"));

        var incompleteProposal = new Proposal(
            incompleteOrder,
            freelancer,
            new Description("Отклик для незавершённого контракта."),
            new Money(140m));

        incompleteOrder.AddProposal(incompleteProposal);
        var incompleteContract = incompleteOrder.AcceptProposal(incompleteProposal);

        try
        {
            _ = new Review(
                incompleteContract,
                client,
                freelancer,
                new Rating(5),
                new ReviewComment("Слишком ранний отзыв."));

            throw new InvalidOperationException(
                "Домен разрешил оставить отзыв до завершения контракта.");
        }
        catch (InvalidReviewException)
        {
            Console.WriteLine("- отзыв нельзя оставить до завершения контракта;");
        }

        var contract = order.AcceptProposal(proposal);

        if (secondProposal.Status != ProposalStatus.Rejected)
        {
            throw new InvalidOperationException(
                "После принятия одного отклика остальные ожидающие отклики должны быть отклонены.");
        }

        var contractCannotUseDifferentFreelancer = false;
        try
        {
            _ = new Contract(order, client, secondFreelancer);
        }
        catch (InvalidOperationException)
        {
            contractCannotUseDifferentFreelancer = true;
        }

        if (!contractCannotUseDifferentFreelancer)
        {
            throw new InvalidOperationException(
                "Домен разрешил создать контракт с исполнителем, чей отклик не был принят.");
        }

        Console.WriteLine("- контракт связан только с исполнителем принятого отклика;");

        contract.Complete();

        var reviewForFreelancer = new Review(
            contract,
            client,
            freelancer,
            new Rating(5),
            new ReviewComment("Отличная работа."));

        freelancer.AddReview(reviewForFreelancer);

        if (freelancer.Rating != 5m)
            throw new InvalidOperationException("Рейтинг исполнителя рассчитан неверно.");

        try
        {
            client.AddReview(reviewForFreelancer);

            throw new InvalidOperationException(
                "Пользователь принял отзыв, адресованный другому человеку.");
        }
        catch (InvalidReviewException)
        {
            Console.WriteLine("- пользователь не может добавить чужой отзыв;");
        }

        try
        {
            freelancer.AddReview(new Review(
                contract,
                client,
                freelancer,
                new Rating(4),
                new ReviewComment("Повторный отзыв.")));

            throw new InvalidOperationException(
                "Пользователь принял повторный отзыв от одного участника контракта.");
        }
        catch (InvalidReviewException)
        {
            Console.WriteLine("- повторный отзыв от одного участника контракта запрещён;");
        }

        try
        {
            _ = new Review(
                contract,
                client,
                freelancer,
                new Rating(0),
                new ReviewComment("Некорректная оценка."));

            throw new InvalidOperationException("Домен разрешил оценку меньше 1.");
        }
        catch (InvalidRatingValueException)
        {
            Console.WriteLine("- оценка отзыва должна находиться в диапазоне от 1 до 5;");
        }

        var outsider = new User(
            new UserName("Посторонний пользователь"),
            new Email($"outsider-{id}@example.test"),
            new PasswordHash("domain-test-hash"),
            UserRole.Client);

        try
        {
            _ = new Review(
                contract,
                outsider,
                freelancer,
                new Rating(5),
                new ReviewComment("Чужой отзыв."));

            throw new InvalidOperationException(
                "Домен разрешил оставить отзыв человеку, не участвовавшему в контракте.");
        }
        catch (InvalidReviewException)
        {
            Console.WriteLine("- отзыв доступен только участникам контракта;");
        }

        var acceptedProposalCannotBeAcceptedAgain = false;
        try
        {
            order.AcceptProposal(proposal);
        }
        catch (OrderClosedException)
        {
            acceptedProposalCannotBeAcceptedAgain = true;
        }

        if (!acceptedProposalCannotBeAcceptedAgain)
            throw new InvalidOperationException("Домен разрешил повторно принять отклик после закрытия заказа.");

        var acceptedProposalCannotBeRejected = false;
        try
        {
            order.RejectProposal(proposal);
        }
        catch (OrderClosedException)
        {
            acceptedProposalCannotBeRejected = true;
        }

        if (!acceptedProposalCannotBeRejected)
            throw new InvalidOperationException("Домен разрешил отклонить уже принятый отклик.");

        Console.WriteLine("- повторное принятие и отклонение принятого отклика запрещены;");

        try
        {
            contract.Complete();

            throw new InvalidOperationException(
                "Домен разрешил повторно завершить контракт.");
        }
        catch (ContractAlreadyCompletedException)
        {
            Console.WriteLine("- домен запрещает повторное завершение контракта;");
        }

        var rejectedProposal = new Proposal(
            anotherOrder,
            freelancer,
            new Description("Отклик для проверки отклонения."),
            new Money(75m));

        anotherOrder.AddProposal(rejectedProposal);

        if (!anotherOrder.RejectProposal(rejectedProposal))
            throw new InvalidOperationException("Первое отклонение отклика не изменило статус.");

        if (anotherOrder.RejectProposal(rejectedProposal))
            throw new InvalidOperationException("Повторное отклонение изменило статус.");

        var rejectedProposalCannotBeAccepted = false;
        try
        {
            anotherOrder.AcceptProposal(rejectedProposal);
        }
        catch (InvalidOperationException)
        {
            rejectedProposalCannotBeAccepted = true;
        }

        if (!rejectedProposalCannotBeAccepted)
            throw new InvalidOperationException("Домен разрешил принять отклонённый отклик.");

        Console.WriteLine("- отклонённый отклик нельзя принять, повторное отклонение не меняет статус;");

        var contractCannotBeCreatedForOpenOrder = false;
        try
        {
            _ = new Contract(anotherOrder, client, freelancer);
        }
        catch (InvalidOperationException)
        {
            contractCannotBeCreatedForOpenOrder = true;
        }

        if (!contractCannotBeCreatedForOpenOrder)
            throw new InvalidOperationException("Домен разрешил создать контракт для открытого заказа.");

        Console.WriteLine("- контракт нельзя создать до принятия отклика;");

        try
        {
            order.AddProposal(new Proposal(
                order,
                freelancer,
                new Description("Отклик после завершения заказа."),
                new Money(70m)));

            throw new InvalidOperationException(
                "Домен разрешил отправить отклик на завершённый заказ.");
        }
        catch (OrderClosedException)
        {
            Console.WriteLine("- домен запрещает отклики на закрытый заказ;");
        }

        if (!new Email("VALUE@example.test").Equals(new Email("value@example.test")))
        {
            throw new InvalidOperationException(
                "Value Objects не сравниваются по нормализованному значению.");
        }

        Console.WriteLine("- Value Objects сравниваются по значению;");

        if (new Rating(4) != new Rating(4) ||
            new Rating(1).Value != RatingValidator.MIN_VALUE ||
            new Rating(5).Value != RatingValidator.MAX_VALUE)
        {
            throw new InvalidOperationException(
                "Rating некорректно сравнивается по значению или нарушает границы диапазона.");
        }

        Console.WriteLine("- Rating сравнивается по значению и принимает границы от 1 до 5;");

        try
        {
            _ = new ImageUrl("not-a-valid-absolute-url");

            throw new InvalidOperationException(
                "ImageUrl принял некорректный абсолютный URL.");
        }
        catch (InvalidUrlException)
        {
            Console.WriteLine("- ImageUrl отклоняет некорректный URL;");
        }

        try
        {
            _ = new Email("invalid-email");
            throw new InvalidOperationException("Email принял некорректный адрес.");
        }
        catch (InvalidEmailException)
        {
            Console.WriteLine("- Email отклоняет некорректный адрес;");
        }

        try
        {
            _ = new Money(0m);
            throw new InvalidOperationException("Money принял нулевую сумму.");
        }
        catch (InvalidMoneyException)
        {
            Console.WriteLine("- Money отклоняет нулевую сумму;");
        }

        try
        {
            _ = new Money(10.001m);
            throw new InvalidOperationException(
                "Money принял сумму с более чем двумя знаками после запятой.");
        }
        catch (InvalidMoneyException)
        {
            Console.WriteLine("- Money отклоняет точность выше двух знаков после запятой;");
        }

        try
        {
            _ = new Money(10000000000000000m);
            throw new InvalidOperationException(
                "Money принял сумму за пределами numeric(18,2).");
        }
        catch (InvalidMoneyException)
        {
            Console.WriteLine("- Money отклоняет сумму за пределами numeric(18,2);");
        }

        _ = new Money(9999999999999999.99m);
        Console.WriteLine("- Money принимает максимальную сумму numeric(18,2);");

        try
        {
            _ = new Title(new string('x', TitleValidator.MAX_LENGTH + 1));
            throw new InvalidOperationException("Title принял значение длиннее допустимого.");
        }
        catch (ValueTooLongException)
        {
            Console.WriteLine("- Title проверяет максимальную длину;");
        }

        try
        {
            _ = new Skill(null!);
            throw new InvalidOperationException("Skill принял null вместо названия.");
        }
        catch (ArgumentNullValueException)
        {
            Console.WriteLine("- доменная сущность отклоняет null в обязательном аргументе;");
        }

        try
        {
            client.AddSkill(null!);
            throw new InvalidOperationException("Коллекция пользователя приняла null.");
        }
        catch (ArgumentNullValueException)
        {
            Console.WriteLine("- методы коллекций пользователя отклоняют null;");
        }
    }
}
