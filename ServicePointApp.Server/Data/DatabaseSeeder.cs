using Microsoft.EntityFrameworkCore;
using ServicePoint.Data.Entities;

namespace ServicePoint.Data
{
    /// <summary>
    /// Заполняет базу данных начальными тестовыми данными при первом запуске приложения.
    /// Запускается только если в таблице Orders нет записей.
    /// Весь процесс обёрнут в транзакцию: при любой ошибке данные откатываются.
    /// </summary>
    public static class DatabaseSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // Запускаем сидер только если заказов ещё нет
            if (await context.Orders.AnyAsync()) return;

            await using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                var hash = BCrypt.Net.BCrypt.HashPassword("11111111");
                var now  = DateTime.UtcNow;

                // ══════════════════════════════════════════════════════
                // 1. ЗАГРУЖАЕМ КАТЕГОРИИ (уже созданы через AppDbContext)
                // ══════════════════════════════════════════════════════
                var categories = await context.Categories.ToListAsync();
                int catBeauty    = categories.FirstOrDefault(c => c.Name == "Красота и уход")?.Id       ?? 1;
                int catRepair    = categories.FirstOrDefault(c => c.Name == "Ремонт и отделка")?.Id     ?? 2;
                int catIT        = categories.FirstOrDefault(c => c.Name == "IT и техника")?.Id          ?? 3;
                int catEducation = categories.FirstOrDefault(c => c.Name == "Обучение и репетиторы")?.Id ?? 4;
                int catCleaning  = categories.FirstOrDefault(c => c.Name == "Клининг и уборка")?.Id     ?? 5;
                int catPlumbing  = categories.FirstOrDefault(c => c.Name == "Сантехника и электрика")?.Id ?? 6;
                int catPhoto     = categories.FirstOrDefault(c => c.Name == "Фото и видео съёмка")?.Id  ?? 7;
                int catSports    = categories.FirstOrDefault(c => c.Name == "Спорт и здоровье")?.Id     ?? 9;
                int catEvents    = categories.FirstOrDefault(c => c.Name == "Праздники и мероприятия")?.Id ?? 10;

                // ══════════════════════════════════════════════════════
                // 2. ПОЛЬЗОВАТЕЛИ-АДМИНИСТРАТОРЫ И РАЗРАБОТЧИКИ
                // ══════════════════════════════════════════════════════
                var admin = new UserAccount { Name = "Администратор", Email = "admin@gmail.com",          PasswordHash = hash, Role = UserRole.Admin, IsVerified = true, City = "Москва", CreatedAt = now, UpdatedAt = now };
                var roman = new UserAccount { Name = "Роман Сидоров", Email = "ntcnjdsqfrr03@gmail.com", PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 900 111-22-33", CreatedAt = now, UpdatedAt = now };
                var petr  = new UserAccount { Name = "Пётр Кузнецов", Email = "tycusim@gmail.com",       PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 900 444-55-66", CreatedAt = now, UpdatedAt = now };

                // ══════════════════════════════════════════════════════
                // 3. КЛИЕНТЫ (customer1-5@gmail.com)
                // ══════════════════════════════════════════════════════
                var cust1 = new UserAccount { Name = "Алексей Попов",       Email = "customer1@gmail.com", PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 916 100-11-22", CreatedAt = now, UpdatedAt = now };
                var cust2 = new UserAccount { Name = "Наталья Михайлова",   Email = "customer2@gmail.com", PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 916 200-33-44", CreatedAt = now, UpdatedAt = now };
                var cust3 = new UserAccount { Name = "Владимир Никитин",    Email = "customer3@gmail.com", PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 916 300-55-66", CreatedAt = now, UpdatedAt = now };
                var cust4 = new UserAccount { Name = "Светлана Орлова",     Email = "customer4@gmail.com", PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 916 400-77-88", CreatedAt = now, UpdatedAt = now };
                var cust5 = new UserAccount { Name = "Андрей Белов",        Email = "customer5@gmail.com", PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 916 500-99-00", CreatedAt = now, UpdatedAt = now };

                // ══════════════════════════════════════════════════════
                // 4. МАСТЕРА (performer1-30@gmail.com)
                // ══════════════════════════════════════════════════════
                var perf01U = new UserAccount { Name = "Виктория Лазарева",  Email = "performer1@gmail.com",  PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 926 001-11-11", CreatedAt = now, UpdatedAt = now };
                var perf02U = new UserAccount { Name = "Кирилл Морозов",     Email = "performer2@gmail.com",  PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 926 002-22-22", CreatedAt = now, UpdatedAt = now };
                var perf03U = new UserAccount { Name = "Юлия Петрова",       Email = "performer3@gmail.com",  PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 926 003-33-33", CreatedAt = now, UpdatedAt = now };
                var perf04U = new UserAccount { Name = "Максим Сидоров",     Email = "performer4@gmail.com",  PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 926 004-44-44", CreatedAt = now, UpdatedAt = now };
                var perf05U = new UserAccount { Name = "Екатерина Романова", Email = "performer5@gmail.com",  PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 926 005-55-55", CreatedAt = now, UpdatedAt = now };
                var perf06U = new UserAccount { Name = "Николай Фёдоров",    Email = "performer6@gmail.com",  PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 926 006-66-66", CreatedAt = now, UpdatedAt = now };
                var perf07U = new UserAccount { Name = "Ольга Иванова",      Email = "performer7@gmail.com",  PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 926 007-77-77", CreatedAt = now, UpdatedAt = now };
                var perf08U = new UserAccount { Name = "Артём Козлов",       Email = "performer8@gmail.com",  PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 926 008-88-88", CreatedAt = now, UpdatedAt = now };
                var perf09U = new UserAccount { Name = "Тамара Алексеева",   Email = "performer9@gmail.com",  PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 926 009-99-99", CreatedAt = now, UpdatedAt = now };
                var perf10U = new UserAccount { Name = "Денис Воронов",      Email = "performer10@gmail.com", PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 926 010-10-10", CreatedAt = now, UpdatedAt = now };
                var perf11U = new UserAccount { Name = "Ирина Захарова",     Email = "performer11@gmail.com", PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 926 011-11-11", CreatedAt = now, UpdatedAt = now };
                var perf12U = new UserAccount { Name = "Андрей Соколов",     Email = "performer12@gmail.com", PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 926 012-12-12", CreatedAt = now, UpdatedAt = now };
                var perf13U = new UserAccount { Name = "Марина Громова",     Email = "performer13@gmail.com", PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 926 013-13-13", CreatedAt = now, UpdatedAt = now };
                var perf14U = new UserAccount { Name = "Евгений Попов",      Email = "performer14@gmail.com", PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 926 014-14-14", CreatedAt = now, UpdatedAt = now };
                var perf15U = new UserAccount { Name = "Наталья Семёнова",   Email = "performer15@gmail.com", PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 926 015-15-15", CreatedAt = now, UpdatedAt = now };
                var perf16U = new UserAccount { Name = "Вячеслав Крылов",    Email = "performer16@gmail.com", PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 926 016-16-16", CreatedAt = now, UpdatedAt = now };
                var perf17U = new UserAccount { Name = "Алина Панова",       Email = "performer17@gmail.com", PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 926 017-17-17", CreatedAt = now, UpdatedAt = now };
                var perf18U = new UserAccount { Name = "Игорь Орлов",        Email = "performer18@gmail.com", PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 926 018-18-18", CreatedAt = now, UpdatedAt = now };
                var perf19U = new UserAccount { Name = "Дарья Белова",       Email = "performer19@gmail.com", PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 926 019-19-19", CreatedAt = now, UpdatedAt = now };
                var perf20U = new UserAccount { Name = "Павел Зайцев",       Email = "performer20@gmail.com", PasswordHash = hash, IsVerified = true, City = "Москва", PhoneNumber = "+7 926 020-20-20", CreatedAt = now, UpdatedAt = now };
                var perf21U = new UserAccount { Name = "Ксения Новикова",    Email = "performer21@gmail.com", PasswordHash = hash, IsVerified = true, City = "Санкт-Петербург", PhoneNumber = "+7 926 021-21-21", CreatedAt = now, UpdatedAt = now };
                var perf22U = new UserAccount { Name = "Роман Карпов",       Email = "performer22@gmail.com", PasswordHash = hash, IsVerified = true, City = "Казань",            PhoneNumber = "+7 926 022-22-22", CreatedAt = now, UpdatedAt = now };
                var perf23U = new UserAccount { Name = "Яна Соловьёва",      Email = "performer23@gmail.com", PasswordHash = hash, IsVerified = true, City = "Новосибирск",       PhoneNumber = "+7 926 023-23-23", CreatedAt = now, UpdatedAt = now };
                var perf24U = new UserAccount { Name = "Константин Борисов", Email = "performer24@gmail.com", PasswordHash = hash, IsVerified = true, City = "Москва",            PhoneNumber = "+7 926 024-24-24", CreatedAt = now, UpdatedAt = now };
                var perf25U = new UserAccount { Name = "Лариса Кузнецова",   Email = "performer25@gmail.com", PasswordHash = hash, IsVerified = true, City = "Екатеринбург",      PhoneNumber = "+7 926 025-25-25", CreatedAt = now, UpdatedAt = now };
                var perf26U = new UserAccount { Name = "Тимур Абрамов",      Email = "performer26@gmail.com", PasswordHash = hash, IsVerified = true, City = "Санкт-Петербург",  PhoneNumber = "+7 926 026-26-26", CreatedAt = now, UpdatedAt = now };
                var perf27U = new UserAccount { Name = "Елена Черняк",       Email = "performer27@gmail.com", PasswordHash = hash, IsVerified = true, City = "Краснодар",         PhoneNumber = "+7 926 027-27-27", CreatedAt = now, UpdatedAt = now };
                var perf28U = new UserAccount { Name = "Сергей Громов",      Email = "performer28@gmail.com", PasswordHash = hash, IsVerified = true, City = "Москва",            PhoneNumber = "+7 926 028-28-28", CreatedAt = now, UpdatedAt = now };
                var perf29U = new UserAccount { Name = "Вера Орлова",        Email = "performer29@gmail.com", PasswordHash = hash, IsVerified = true, City = "Нижний Новгород",   PhoneNumber = "+7 926 029-29-29", CreatedAt = now, UpdatedAt = now };
                var perf30U = new UserAccount { Name = "Михаил Петровский",  Email = "performer30@gmail.com", PasswordHash = hash, IsVerified = true, City = "Самара",            PhoneNumber = "+7 926 030-30-30", CreatedAt = now, UpdatedAt = now };

                context.UserAccounts.AddRange(
                    admin, roman, petr,
                    cust1, cust2, cust3, cust4, cust5,
                    perf01U, perf02U, perf03U, perf04U, perf05U,
                    perf06U, perf07U, perf08U, perf09U, perf10U,
                    perf11U, perf12U, perf13U, perf14U, perf15U,
                    perf16U, perf17U, perf18U, perf19U, perf20U,
                    perf21U, perf22U, perf23U, perf24U, perf25U,
                    perf26U, perf27U, perf28U, perf29U, perf30U
                );
                await context.SaveChangesAsync();

                // ══════════════════════════════════════════════════════
                // 5. ПРОФИЛИ МАСТЕРОВ
                //    IsRemoteWorker = false → работает в компании/салоне
                //    IsRemoteWorker = true  → выезжает к клиенту
                // ══════════════════════════════════════════════════════
                // --- Стационарные (работают в компании) ---
                var p01 = new Performer { UserId = perf01U.Id, Rating = 4.9, RatingCount = 87,  CompletedOrdersCount = 87,  Description = "Ведущий мастер маникюра и педикюра Brilliance Studio, 7 лет опыта.",            IsRemoteWorker = false, BusinessAddressText = "Москва, ул. Арбат, 15",         BusinessLatitude = 55.7520, BusinessLongitude = 37.5900 };
                var p02 = new Performer { UserId = perf02U.Id, Rating = 4.8, RatingCount = 63,  CompletedOrdersCount = 63,  Description = "IT-специалист широкого профиля. Диагностика и ремонт ПК/ноутбуков.",             IsRemoteWorker = false, BusinessAddressText = "Москва, ул. Тверская, 10",      BusinessLatitude = 55.7615, BusinessLongitude = 37.6085 };
                var p03 = new Performer { UserId = perf03U.Id, Rating = 4.7, RatingCount = 54,  CompletedOrdersCount = 54,  Description = "Мастер маникюра и педикюра в GlamourBeauty, художественный дизайн ногтей.",     IsRemoteWorker = false, BusinessAddressText = "Москва, пр. Мира, 22",          BusinessLatitude = 55.7788, BusinessLongitude = 37.6177 };
                var p04 = new Performer { UserId = perf04U.Id, Rating = 4.6, RatingCount = 41,  CompletedOrdersCount = 41,  Description = "Мастер по ремонту квартир и офисов, работает в МasterRepair.",                  IsRemoteWorker = false, BusinessAddressText = "Москва, ул. Садовая, 5",        BusinessLatitude = 55.7700, BusinessLongitude = 37.6200 };
                var p05 = new Performer { UserId = perf05U.Id, Rating = 4.8, RatingCount = 72,  CompletedOrdersCount = 72,  Description = "Стилист-парикмахер GlamourBeauty. Стрижки, окрашивание, укладки.",              IsRemoteWorker = false, BusinessAddressText = "Москва, пр. Мира, 22",          BusinessLatitude = 55.7788, BusinessLongitude = 37.6177 };
                var p06 = new Performer { UserId = perf06U.Id, Rating = 4.9, RatingCount = 98,  CompletedOrdersCount = 98,  Description = "Основатель и ведущий массажист RelaxSpa. Классический и лечебный массаж.",      IsRemoteWorker = false, BusinessAddressText = "Москва, ул. Новый Арбат, 8",    BusinessLatitude = 55.7530, BusinessLongitude = 37.5850 };
                var p07 = new Performer { UserId = perf07U.Id, Rating = 4.7, RatingCount = 59,  CompletedOrdersCount = 59,  Description = "Директор GlamourBeauty. Визаж, макияж для мероприятий и свадеб.",               IsRemoteWorker = false, BusinessAddressText = "Москва, пр. Мира, 22",          BusinessLatitude = 55.7788, BusinessLongitude = 37.6177 };
                var p08 = new Performer { UserId = perf08U.Id, Rating = 4.5, RatingCount = 33,  CompletedOrdersCount = 33,  Description = "IT Solutions: настройка серверов, сетей, веб-разработка.",                      IsRemoteWorker = false, BusinessAddressText = "Москва, ул. Тверская, 10",      BusinessLatitude = 55.7615, BusinessLongitude = 37.6085 };
                var p09 = new Performer { UserId = perf09U.Id, Rating = 4.8, RatingCount = 67,  CompletedOrdersCount = 67,  Description = "Мастер по наращиванию ресниц и коррекции бровей в Brilliance Studio.",          IsRemoteWorker = false, BusinessAddressText = "Москва, ул. Арбат, 15",         BusinessLatitude = 55.7520, BusinessLongitude = 37.5900 };
                var p10 = new Performer { UserId = perf10U.Id, Rating = 4.6, RatingCount = 45,  CompletedOrdersCount = 45,  Description = "CleanMaster: профессиональная уборка квартир и офисов, опыт 5 лет.",            IsRemoteWorker = false, BusinessAddressText = "Москва, ул. Профсоюзная, 30",   BusinessLatitude = 55.7050, BusinessLongitude = 37.5700 };
                var p11 = new Performer { UserId = perf11U.Id, Rating = 4.9, RatingCount = 112, CompletedOrdersCount = 112, Description = "Топ-мастер маникюра RelaxSpa. SPA-маникюр, педикюр, уход за руками.",            IsRemoteWorker = false, BusinessAddressText = "Москва, ул. Новый Арбат, 8",    BusinessLatitude = 55.7530, BusinessLongitude = 37.5850 };
                var p12 = new Performer { UserId = perf12U.Id, Rating = 4.7, RatingCount = 38,  CompletedOrdersCount = 38,  Description = "Мастер ремонта и отделки MasterRepair. Штукатурка, плитка, покраска.",           IsRemoteWorker = false, BusinessAddressText = "Москва, ул. Садовая, 5",        BusinessLatitude = 55.7700, BusinessLongitude = 37.6200 };
                var p13 = new Performer { UserId = perf13U.Id, Rating = 4.6, RatingCount = 29,  CompletedOrdersCount = 29,  Description = "IT Solutions: 1С, бухгалтерские программы, техническая поддержка бизнеса.",     IsRemoteWorker = false, BusinessAddressText = "Москва, ул. Тверская, 10",      BusinessLatitude = 55.7615, BusinessLongitude = 37.6085 };
                var p14 = new Performer { UserId = perf14U.Id, Rating = 4.8, RatingCount = 76,  CompletedOrdersCount = 76,  Description = "Персональный тренер FitnessPro. Силовые и функциональные тренировки.",           IsRemoteWorker = false, BusinessAddressText = "Москва, ул. Ленинградская, 45", BusinessLatitude = 55.7900, BusinessLongitude = 37.5780 };
                var p15 = new Performer { UserId = perf15U.Id, Rating = 4.7, RatingCount = 52,  CompletedOrdersCount = 52,  Description = "Массажист RelaxSpa. Антицеллюлитный, расслабляющий, медовый массаж.",            IsRemoteWorker = false, BusinessAddressText = "Москва, ул. Новый Арбат, 8",    BusinessLatitude = 55.7530, BusinessLongitude = 37.5850 };
                var p16 = new Performer { UserId = perf16U.Id, Rating = 4.5, RatingCount = 27,  CompletedOrdersCount = 27,  Description = "Электрик AutoExpert. Диагностика и ремонт автомобильной электрики.",              IsRemoteWorker = false, BusinessAddressText = "Москва, ул. Варшавская, 50",    BusinessLatitude = 55.6880, BusinessLongitude = 37.6200 };
                var p17 = new Performer { UserId = perf17U.Id, Rating = 4.9, RatingCount = 81,  CompletedOrdersCount = 81,  Description = "Профессиональный фотограф PhotoPro Studio. Портретная и event-съёмка.",          IsRemoteWorker = false, BusinessAddressText = "Москва, Кутузовский пр., 12",   BusinessLatitude = 55.7430, BusinessLongitude = 37.5450 };
                var p18 = new Performer { UserId = perf18U.Id, Rating = 4.7, RatingCount = 44,  CompletedOrdersCount = 44,  Description = "Видеограф PhotoPro Studio. Съёмка и монтаж рекламных роликов и событий.",        IsRemoteWorker = false, BusinessAddressText = "Москва, Кутузовский пр., 12",   BusinessLatitude = 55.7430, BusinessLongitude = 37.5450 };
                var p19 = new Performer { UserId = perf19U.Id, Rating = 4.8, RatingCount = 66,  CompletedOrdersCount = 66,  Description = "Мастер Красота Люкс. Нейл-арт, покрытие Shellac, ламинирование бровей.",         IsRemoteWorker = false, BusinessAddressText = "Москва, ул. Большая Якиманка, 3",BusinessLatitude = 55.7340, BusinessLongitude = 37.6100 };
                var p20 = new Performer { UserId = perf20U.Id, Rating = 4.6, RatingCount = 35,  CompletedOrdersCount = 35,  Description = "FitnessPro: йога и растяжка для всех уровней подготовки.",                       IsRemoteWorker = false, BusinessAddressText = "Москва, ул. Ленинградская, 45", BusinessLatitude = 55.7900, BusinessLongitude = 37.5780 };
                // --- Выездные (приезжают к клиенту) ---
                var p21 = new Performer { UserId = perf21U.Id, Rating = 4.9, RatingCount = 103, CompletedOrdersCount = 103, Description = "Выездной мастер маникюра. Работаю на дому у клиента по всей Москве.",             IsRemoteWorker = true };
                var p22 = new Performer { UserId = perf22U.Id, Rating = 4.6, RatingCount = 47,  CompletedOrdersCount = 47,  Description = "Выездной компьютерный мастер. Ремонт и настройка ПК, ноутбуков на дому.",         IsRemoteWorker = true };
                var p23 = new Performer { UserId = perf23U.Id, Rating = 4.8, RatingCount = 58,  CompletedOrdersCount = 58,  Description = "Выездной фотограф. Семейные, детские, love story съёмки на природе.",             IsRemoteWorker = true };
                var p24 = new Performer { UserId = perf24U.Id, Rating = 4.7, RatingCount = 69,  CompletedOrdersCount = 69,  Description = "Выездной массажист. Классический, тайский, антицеллюлитный массаж на дому.",      IsRemoteWorker = true };
                var p25 = new Performer { UserId = perf25U.Id, Rating = 4.5, RatingCount = 22,  CompletedOrdersCount = 22,  Description = "Клинер-профессионал. Генеральная и поддерживающая уборка квартир.",               IsRemoteWorker = true };
                var p26 = new Performer { UserId = perf26U.Id, Rating = 4.8, RatingCount = 90,  CompletedOrdersCount = 90,  Description = "Выездной мастер по наращиванию ресниц и броламинированию.",                       IsRemoteWorker = true };
                var p27 = new Performer { UserId = perf27U.Id, Rating = 4.7, RatingCount = 61,  CompletedOrdersCount = 61,  Description = "Репетитор по математике и физике, онлайн и выезд к ученику.",                    IsRemoteWorker = true };
                var p28 = new Performer { UserId = perf28U.Id, Rating = 4.9, RatingCount = 77,  CompletedOrdersCount = 77,  Description = "Личный тренер: бег, функциональные тренировки на свежем воздухе.",                IsRemoteWorker = true };
                var p29 = new Performer { UserId = perf29U.Id, Rating = 4.6, RatingCount = 34,  CompletedOrdersCount = 34,  Description = "Выездной визажист. Макияж на свадьбу, выпускной, фотосессии.",                    IsRemoteWorker = true };
                var p30 = new Performer { UserId = perf30U.Id, Rating = 4.5, RatingCount = 19,  CompletedOrdersCount = 19,  Description = "Сантехник-электрик. Установка сантехники, ремонт проводки, выезд.",               IsRemoteWorker = true };

                context.Performers.AddRange(
                    p01, p02, p03, p04, p05, p06, p07, p08, p09, p10,
                    p11, p12, p13, p14, p15, p16, p17, p18, p19, p20,
                    p21, p22, p23, p24, p25, p26, p27, p28, p29, p30
                );
                await context.SaveChangesAsync();

                // ══════════════════════════════════════════════════════
                // 6. КОМПАНИИ (10 штук)
                // ══════════════════════════════════════════════════════
                var biz1 = new Business { Name = "Brilliance Studio",    Description = "Современный салон красоты в центре Москвы. Маникюр, педикюр, наращивание ресниц.", OwnerId = perf01U.Id, AddressText = "Москва, ул. Арбат, 15",          Latitude = 55.7520, Longitude = 37.5900, CreatedAt = now };
                var biz2 = new Business { Name = "IT Solutions Center",  Description = "Сервисный центр по ремонту и настройке компьютерной техники. Корпоративное IT-обслуживание.", OwnerId = perf02U.Id, AddressText = "Москва, ул. Тверская, 10",       Latitude = 55.7615, Longitude = 37.6085, CreatedAt = now };
                var biz3 = new Business { Name = "GlamourBeauty",        Description = "Салон красоты полного цикла: парикмахерские услуги, маникюр, макияж, визаж.", OwnerId = perf07U.Id, AddressText = "Москва, пр. Мира, 22",           Latitude = 55.7788, Longitude = 37.6177, CreatedAt = now };
                var biz4 = new Business { Name = "RelaxSpa",             Description = "Спа-центр с широким спектром массажных услуг и косметических процедур. Полный релакс.", OwnerId = perf06U.Id, AddressText = "Москва, ул. Новый Арбат, 8",     Latitude = 55.7530, Longitude = 37.5850, CreatedAt = now };
                var biz5 = new Business { Name = "MasterRepair",         Description = "Строительная компания. Ремонт квартир и офисов под ключ, отделочные работы.", OwnerId = perf04U.Id, AddressText = "Москва, ул. Садовая, 5",          Latitude = 55.7700, Longitude = 37.6200, CreatedAt = now };
                var biz6 = new Business { Name = "FitnessPro",           Description = "Фитнес-студия: персональные тренировки, йога, растяжка, функциональный тренинг.", OwnerId = perf14U.Id, AddressText = "Москва, ул. Ленинградская, 45",   Latitude = 55.7900, Longitude = 37.5780, CreatedAt = now };
                var biz7 = new Business { Name = "PhotoPro Studio",      Description = "Профессиональная фото и видеосъёмка. Свадьбы, корпоративы, рекламные проекты.", OwnerId = perf17U.Id, AddressText = "Москва, Кутузовский пр., 12",      Latitude = 55.7430, Longitude = 37.5450, CreatedAt = now };
                var biz8 = new Business { Name = "CleanMaster",          Description = "Клининговая компания. Генеральная и регулярная уборка квартир, офисов и производственных помещений.", OwnerId = perf10U.Id, AddressText = "Москва, ул. Профсоюзная, 30",    Latitude = 55.7050, Longitude = 37.5700, CreatedAt = now };
                var biz9 = new Business { Name = "Красота Люкс",         Description = "Премиальный салон красоты. Нейл-сервис, ламинирование бровей, уходовые процедуры.", OwnerId = perf19U.Id, AddressText = "Москва, ул. Большая Якиманка, 3",  Latitude = 55.7340, Longitude = 37.6100, CreatedAt = now };
                var biz10 = new Business { Name = "AutoExpert",          Description = "Автосервис полного цикла. Диагностика, ТО, ремонт электрики, шиномонтаж.", OwnerId = perf16U.Id, AddressText = "Москва, ул. Варшавская, 50",      Latitude = 55.6880, Longitude = 37.6200, CreatedAt = now };

                context.Businesses.AddRange(biz1, biz2, biz3, biz4, biz5, biz6, biz7, biz8, biz9, biz10);
                await context.SaveChangesAsync();

                // ══════════════════════════════════════════════════════
                // 7. РАСПРЕДЕЛЕНИЕ МАСТЕРОВ ПО КОМПАНИЯМ
                //    Каждый стационарный мастер привязан к одной компании.
                //    Выездные мастера (p21-p30) не привязаны к компаниям.
                // ══════════════════════════════════════════════════════
                context.BusinessPerformers.AddRange(
                    // Brilliance Studio (biz1)
                    new BusinessPerformer { BusinessId = biz1.Id, PerformerId = p01.Id, IsActive = true },
                    new BusinessPerformer { BusinessId = biz1.Id, PerformerId = p09.Id, IsActive = true },
                    // IT Solutions (biz2)
                    new BusinessPerformer { BusinessId = biz2.Id, PerformerId = p02.Id, IsActive = true },
                    new BusinessPerformer { BusinessId = biz2.Id, PerformerId = p08.Id, IsActive = true },
                    new BusinessPerformer { BusinessId = biz2.Id, PerformerId = p13.Id, IsActive = true },
                    // GlamourBeauty (biz3)
                    new BusinessPerformer { BusinessId = biz3.Id, PerformerId = p07.Id, IsActive = true },
                    new BusinessPerformer { BusinessId = biz3.Id, PerformerId = p03.Id, IsActive = true },
                    new BusinessPerformer { BusinessId = biz3.Id, PerformerId = p05.Id, IsActive = true },
                    // RelaxSpa (biz4)
                    new BusinessPerformer { BusinessId = biz4.Id, PerformerId = p06.Id, IsActive = true },
                    new BusinessPerformer { BusinessId = biz4.Id, PerformerId = p11.Id, IsActive = true },
                    new BusinessPerformer { BusinessId = biz4.Id, PerformerId = p15.Id, IsActive = true },
                    // MasterRepair (biz5)
                    new BusinessPerformer { BusinessId = biz5.Id, PerformerId = p04.Id, IsActive = true },
                    new BusinessPerformer { BusinessId = biz5.Id, PerformerId = p12.Id, IsActive = true },
                    // FitnessPro (biz6)
                    new BusinessPerformer { BusinessId = biz6.Id, PerformerId = p14.Id, IsActive = true },
                    new BusinessPerformer { BusinessId = biz6.Id, PerformerId = p20.Id, IsActive = true },
                    // PhotoPro Studio (biz7)
                    new BusinessPerformer { BusinessId = biz7.Id, PerformerId = p17.Id, IsActive = true },
                    new BusinessPerformer { BusinessId = biz7.Id, PerformerId = p18.Id, IsActive = true },
                    // CleanMaster (biz8)
                    new BusinessPerformer { BusinessId = biz8.Id, PerformerId = p10.Id, IsActive = true },
                    // Красота Люкс (biz9)
                    new BusinessPerformer { BusinessId = biz9.Id, PerformerId = p19.Id, IsActive = true },
                    // AutoExpert (biz10)
                    new BusinessPerformer { BusinessId = biz10.Id, PerformerId = p16.Id, IsActive = true }
                );
                await context.SaveChangesAsync();

                // ══════════════════════════════════════════════════════
                // 8. УСЛУГИ (минимум 2 на каждого мастера)
                // ══════════════════════════════════════════════════════

                // --- Brilliance Studio: p01 (маникюр) ---
                var s_p01_1 = Svc("Маникюр классический",     "Классический маникюр с покрытием гель-лак",             60,  700,  catBeauty, p01.Id, biz1.Id, false, now);
                var s_p01_2 = Svc("Педикюр с гель-лаком",     "Аппаратный педикюр с нанесением гель-лак покрытия",     90,  1000, catBeauty, p01.Id, biz1.Id, false, now);
                var s_p01_3 = Svc("Spa-маникюр",              "Маникюр + питательная маска и массаж рук",              75,  900,  catBeauty, p01.Id, biz1.Id, false, now);

                // --- Brilliance Studio: p09 (ресницы, брови) ---
                var s_p09_1 = Svc("Наращивание ресниц",       "Классическое наращивание, эффект натуральности",        120, 3000, catBeauty, p09.Id, biz1.Id, false, now);
                var s_p09_2 = Svc("Коррекция бровей",         "Оформление и окрашивание бровей хной",                  45,  800,  catBeauty, p09.Id, biz1.Id, false, now);
                var s_p09_3 = Svc("Ламинирование ресниц",     "Долговременная укладка ресниц на 6–8 недель",           60,  2000, catBeauty, p09.Id, biz1.Id, false, now);

                // --- IT Solutions: p02 (IT-специалист) ---
                var s_p02_1 = Svc("Ремонт ноутбука",          "Диагностика, замена деталей, чистка ноутбуков",         60,  1500, catIT, p02.Id, biz2.Id, false, now);
                var s_p02_2 = Svc("Настройка ПК",             "Установка ОС и программ, оптимизация системы",          60,  1000, catIT, p02.Id, biz2.Id, false, now);
                var s_p02_3 = Svc("Восстановление данных",    "Восстановление файлов с повреждённых носителей",         90,  2500, catIT, p02.Id, biz2.Id, false, now);

                // --- IT Solutions: p08 (сети и серверы) ---
                var s_p08_1 = Svc("Настройка сети",           "Проектирование и настройка домашней/офисной сети",      90,  2000, catIT, p08.Id, biz2.Id, false, now);
                var s_p08_2 = Svc("Администрирование сервера","Установка и настройка Linux-сервера",                   120, 3500, catIT, p08.Id, biz2.Id, false, now);

                // --- IT Solutions: p13 (1С и бухгалтерия) ---
                var s_p13_1 = Svc("Настройка 1С",             "Установка, настройка и обновление 1С:Бухгалтерия",      90,  2000, catIT, p13.Id, biz2.Id, false, now);
                var s_p13_2 = Svc("Техподдержка бизнеса",     "Абонентское IT-обслуживание компании",                  60,  1500, catIT, p13.Id, biz2.Id, false, now);

                // --- GlamourBeauty: p07 (директор, визаж) ---
                var s_p07_1 = Svc("Вечерний макияж",          "Профессиональный вечерний или свадебный макияж",        90,  2500, catBeauty, p07.Id, biz3.Id, false, now);
                var s_p07_2 = Svc("Дневной макияж",           "Лёгкий натуральный макияж на каждый день",             60,  1800, catBeauty, p07.Id, biz3.Id, false, now);

                // --- GlamourBeauty: p03 (маникюр, дизайн) ---
                var s_p03_1 = Svc("Маникюр + дизайн",         "Маникюр гель-лак с авторским рисунком",                90,  1200, catBeauty, p03.Id, biz3.Id, false, now);
                var s_p03_2 = Svc("Педикюр классический",     "Педикюр с обработкой кожи и покрытием",                80,  900,  catBeauty, p03.Id, biz3.Id, false, now);

                // --- GlamourBeauty: p05 (парикмахер) ---
                var s_p05_1 = Svc("Стрижка женская",          "Стрижка любой сложности с укладкой",                   60,  1200, catBeauty, p05.Id, biz3.Id, false, now);
                var s_p05_2 = Svc("Окрашивание волос",        "Однотонное окрашивание профессиональными красителями",  180, 3500, catBeauty, p05.Id, biz3.Id, false, now);
                var s_p05_3 = Svc("Кератиновое выпрямление",  "Процедура разглаживания волос кератином",              180, 5000, catBeauty, p05.Id, biz3.Id, false, now);

                // --- RelaxSpa: p06 (массаж) ---
                var s_p06_1 = Svc("Классический массаж",      "Полноценный расслабляющий массаж тела, 60 мин",         60,  2000, catSports, p06.Id, biz4.Id, false, now);
                var s_p06_2 = Svc("Тайский массаж",           "Традиционный тайский массаж тела, 90 мин",             90,  3000, catSports, p06.Id, biz4.Id, false, now);
                var s_p06_3 = Svc("Лечебный массаж спины",    "Массаж спины и шейно-воротниковой зоны",               45,  1500, catSports, p06.Id, biz4.Id, false, now);

                // --- RelaxSpa: p11 (spa-маникюр) ---
                var s_p11_1 = Svc("Spa-маникюр Premium",      "Маникюр + парафиновая ванночка + массаж рук",          90,  1400, catBeauty, p11.Id, biz4.Id, false, now);
                var s_p11_2 = Svc("Spa-педикюр",              "Педикюр + маска для ног + массаж стоп",                100, 1600, catBeauty, p11.Id, biz4.Id, false, now);

                // --- RelaxSpa: p15 (антицеллюлитный и другие) ---
                var s_p15_1 = Svc("Антицеллюлитный массаж",   "Интенсивный массаж против целлюлита, 60 мин",          60,  2200, catSports, p15.Id, biz4.Id, false, now);
                var s_p15_2 = Svc("Медовый массаж",           "Массаж с натуральным мёдом, детокс кожи",              60,  2500, catSports, p15.Id, biz4.Id, false, now);

                // --- MasterRepair: p04 (ремонт) ---
                var s_p04_1 = Svc("Укладка плитки",           "Укладка керамической и керамогранитной плитки",        120, 3000, catRepair, p04.Id, biz5.Id, false, now);
                var s_p04_2 = Svc("Штукатурка стен",          "Выравнивание стен цементным или гипсовым раствором",   120, 2500, catRepair, p04.Id, biz5.Id, false, now);
                var s_p04_3 = Svc("Поклейка обоев",           "Оклейка стен обоями любой сложности",                  90,  2000, catRepair, p04.Id, biz5.Id, false, now);

                // --- MasterRepair: p12 (ещё ремонт) ---
                var s_p12_1 = Svc("Покраска стен",            "Окраска стен водоэмульсионной краской",                90,  1800, catRepair, p12.Id, biz5.Id, false, now);
                var s_p12_2 = Svc("Монтаж потолка",           "Установка натяжного или гипсокартонного потолка",      180, 5000, catRepair, p12.Id, biz5.Id, false, now);

                // --- FitnessPro: p14 (персональный тренер) ---
                var s_p14_1 = Svc("Персональная тренировка",  "Индивидуальное занятие в тренажёрном зале, 60 мин",    60,  1500, catSports, p14.Id, biz6.Id, false, now);
                var s_p14_2 = Svc("Составление программы",    "Разработка тренировочного плана на месяц",             60,  2000, catSports, p14.Id, biz6.Id, false, now);
                var s_p14_3 = Svc("Функциональная тренировка","Групповая/индивидуальная функциональная тренировка",   45,  1200, catSports, p14.Id, biz6.Id, false, now);

                // --- FitnessPro: p20 (йога) ---
                var s_p20_1 = Svc("Йога для начинающих",      "Индивидуальное занятие йогой, базовые асаны",          60,  1300, catSports, p20.Id, biz6.Id, false, now);
                var s_p20_2 = Svc("Растяжка (стретчинг)",     "Занятие по развитию гибкости и подвижности",           45,  1000, catSports, p20.Id, biz6.Id, false, now);

                // --- PhotoPro: p17 (фото) ---
                var s_p17_1 = Svc("Портретная фотосессия",    "Профессиональная портретная съёмка в студии, 1 час",   60,  3000, catPhoto, p17.Id, biz7.Id, false, now);
                var s_p17_2 = Svc("Свадебная фотосъёмка",    "Полный день свадебной съёмки, до 8 часов",             480, 20000,catPhoto, p17.Id, biz7.Id, false, now);
                var s_p17_3 = Svc("Фотосессия для бизнеса",  "Корпоративная фотосессия, деловые портреты",            60,  4000, catPhoto, p17.Id, biz7.Id, false, now);

                // --- PhotoPro: p18 (видео) ---
                var s_p18_1 = Svc("Видеосъёмка мероприятий", "Видеосъёмка корпоратива или вечеринки",                240, 8000, catPhoto, p18.Id, biz7.Id, false, now);
                var s_p18_2 = Svc("Монтаж видео",             "Профессиональный монтаж отснятого материала",           180, 5000, catPhoto, p18.Id, biz7.Id, false, now);

                // --- CleanMaster: p10 ---
                var s_p10_1 = Svc("Генеральная уборка",       "Полная генеральная уборка квартиры до 60 м²",          180, 4000, catCleaning, p10.Id, biz8.Id, false, now);
                var s_p10_2 = Svc("Поддерживающая уборка",    "Еженедельная поддерживающая уборка до 60 м²",           90,  2000, catCleaning, p10.Id, biz8.Id, false, now);
                var s_p10_3 = Svc("Уборка офиса",             "Ежедневная или разовая уборка офисного помещения",      120, 3000, catCleaning, p10.Id, biz8.Id, false, now);

                // --- Красота Люкс: p19 ---
                var s_p19_1 = Svc("Нейл-арт",                 "Авторский дизайн ногтей: стразы, фольга, аквариум",    120, 1500, catBeauty, p19.Id, biz9.Id, false, now);
                var s_p19_2 = Svc("Shellac покрытие",         "Нанесение Shellac на натуральные ногти",               45,  800,  catBeauty, p19.Id, biz9.Id, false, now);
                var s_p19_3 = Svc("Ламинирование бровей",     "Долговременная укладка бровей + окрашивание",          60,  1200, catBeauty, p19.Id, biz9.Id, false, now);

                // --- AutoExpert: p16 ---
                var s_p16_1 = Svc("Компьютерная диагностика", "Диагностика всех систем автомобиля",                   60,  1000, catRepair, p16.Id, biz10.Id, false, now);
                var s_p16_2 = Svc("Ремонт электрики авто",    "Поиск и устранение неисправностей электросистемы",     120, 2500, catRepair, p16.Id, biz10.Id, false, now);

                // --- ВЫЕЗДНЫЕ МАСТЕРА (без BusinessId) ---
                var s_p21_1 = Svc("Маникюр на дому",          "Выездной маникюр с покрытием гель-лак у вас дома",     75,  900,  catBeauty,   p21.Id, null, true, now);
                var s_p21_2 = Svc("Педикюр на дому",          "Выездной педикюр + покрытие гель-лак",                 90,  1100, catBeauty,   p21.Id, null, true, now);
                var s_p21_3 = Svc("Наращивание ногтей (выезд)","Наращивание акрилом или гелем на дому у клиента",     120, 2500, catBeauty,   p21.Id, null, true, now);

                var s_p22_1 = Svc("Ремонт компьютера на дому","Выезд к клиенту: диагностика и ремонт ПК",             60,  1500, catIT,       p22.Id, null, true, now);
                var s_p22_2 = Svc("Настройка роутера",        "Настройка Wi-Fi и домашней сети с выездом",            45,  800,  catIT,       p22.Id, null, true, now);

                var s_p23_1 = Svc("Семейная фотосессия",      "Съёмка семьи на природе или в интерьере",              120, 5000, catPhoto,    p23.Id, null, true, now);
                var s_p23_2 = Svc("Love story съёмка",        "Романтическая фотосессия для двоих",                   90,  4000, catPhoto,    p23.Id, null, true, now);

                var s_p24_1 = Svc("Классический массаж (дом)", "Расслабляющий массаж всего тела у клиента дома",      60,  2200, catSports,   p24.Id, null, true, now);
                var s_p24_2 = Svc("Тайский массаж (выезд)",   "Тайский массаж тела на выезде",                        90,  3200, catSports,   p24.Id, null, true, now);

                var s_p25_1 = Svc("Уборка квартиры (выезд)",  "Поддерживающая уборка квартиры с выездом",             90,  2200, catCleaning, p25.Id, null, true, now);
                var s_p25_2 = Svc("Мытьё окон",               "Профессиональная мойка окон с выездом",                60,  1500, catCleaning, p25.Id, null, true, now);

                var s_p26_1 = Svc("Наращивание ресниц (выезд)","Классическое наращивание ресниц на дому",             120, 3200, catBeauty,   p26.Id, null, true, now);
                var s_p26_2 = Svc("Бровяминирование (выезд)", "Ламинирование + окрашивание бровей на дому",           60,  1300, catBeauty,   p26.Id, null, true, now);

                var s_p27_1 = Svc("Репетитор математики",     "Индивидуальные занятия по математике (школа/ЕГЭ)",     60,  1200, catEducation, p27.Id, null, true, now);
                var s_p27_2 = Svc("Репетитор физики",         "Индивидуальные занятия по физике (школа/ЕГЭ)",         60,  1200, catEducation, p27.Id, null, true, now);

                var s_p28_1 = Svc("Беговая тренировка",       "Индивидуальная тренировка по бегу на улице",           60,  1300, catSports,   p28.Id, null, true, now);
                var s_p28_2 = Svc("Функциональный тренинг",   "Выездная функциональная тренировка на свежем воздухе", 60,  1400, catSports,   p28.Id, null, true, now);

                var s_p29_1 = Svc("Свадебный макияж (выезд)", "Профессиональный свадебный макияж с выездом",          90,  3500, catBeauty,   p29.Id, null, true, now);
                var s_p29_2 = Svc("Повседневный макияж (выезд)","Лёгкий дневной макияж с выездом к клиенту",          60,  2000, catBeauty,   p29.Id, null, true, now);

                var s_p30_1 = Svc("Ремонт сантехники",        "Замена смесителей, труб, устранение протечек",         60,  1800, catPlumbing, p30.Id, null, true, now);
                var s_p30_2 = Svc("Электромонтажные работы",  "Замена розеток, выключателей, прокладка проводки",     60,  2000, catPlumbing, p30.Id, null, true, now);
                var s_p30_3 = Svc("Установка сантехники",     "Монтаж унитаза, раковины, ванны, душевой кабины",      90,  3000, catPlumbing, p30.Id, null, true, now);

                context.Services.AddRange(
                    s_p01_1, s_p01_2, s_p01_3,
                    s_p09_1, s_p09_2, s_p09_3,
                    s_p02_1, s_p02_2, s_p02_3,
                    s_p08_1, s_p08_2,
                    s_p13_1, s_p13_2,
                    s_p07_1, s_p07_2,
                    s_p03_1, s_p03_2,
                    s_p05_1, s_p05_2, s_p05_3,
                    s_p06_1, s_p06_2, s_p06_3,
                    s_p11_1, s_p11_2,
                    s_p15_1, s_p15_2,
                    s_p04_1, s_p04_2, s_p04_3,
                    s_p12_1, s_p12_2,
                    s_p14_1, s_p14_2, s_p14_3,
                    s_p20_1, s_p20_2,
                    s_p17_1, s_p17_2, s_p17_3,
                    s_p18_1, s_p18_2,
                    s_p10_1, s_p10_2, s_p10_3,
                    s_p19_1, s_p19_2, s_p19_3,
                    s_p16_1, s_p16_2,
                    s_p21_1, s_p21_2, s_p21_3,
                    s_p22_1, s_p22_2,
                    s_p23_1, s_p23_2,
                    s_p24_1, s_p24_2,
                    s_p25_1, s_p25_2,
                    s_p26_1, s_p26_2,
                    s_p27_1, s_p27_2,
                    s_p28_1, s_p28_2,
                    s_p29_1, s_p29_2,
                    s_p30_1, s_p30_2, s_p30_3
                );
                await context.SaveChangesAsync();

                // ══════════════════════════════════════════════════════
                // 9. ГРАФИКИ РАБОТЫ
                //    Стационарные: пн-пт 09:00-18:00, сб 10:00-16:00
                //    Выездные:     пн-вс 09:00-21:00 (гибкий график)
                // ══════════════════════════════════════════════════════
                var schedules = new List<WorkSchedule>();
                var weekdays = new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday };
                var allDays  = new[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday, DayOfWeek.Friday, DayOfWeek.Saturday, DayOfWeek.Sunday };

                // Стационарные мастера (p01-p20): пн-пт + суббота сокращённая
                foreach (var p in new[] { p01, p02, p03, p04, p05, p06, p07, p08, p09, p10, p11, p12, p13, p14, p15, p16, p17, p18, p19, p20 })
                {
                    foreach (var day in weekdays)
                        schedules.Add(new WorkSchedule { PerformerId = p.Id, DayOfWeek = day, StartTime = new TimeSpan(9,  0, 0), EndTime = new TimeSpan(18, 0, 0), IsRemoteWork = false });
                    schedules.Add(new WorkSchedule { PerformerId = p.Id, DayOfWeek = DayOfWeek.Saturday, StartTime = new TimeSpan(10, 0, 0), EndTime = new TimeSpan(16, 0, 0), IsRemoteWork = false });
                }

                // Выездные мастера (p21-p30): все 7 дней
                foreach (var p in new[] { p21, p22, p23, p24, p25, p26, p27, p28, p29, p30 })
                {
                    foreach (var day in allDays)
                        schedules.Add(new WorkSchedule { PerformerId = p.Id, DayOfWeek = day, StartTime = new TimeSpan(9, 0, 0), EndTime = new TimeSpan(21, 0, 0), IsRemoteWork = true });
                }

                context.WorkSchedules.AddRange(schedules);
                await context.SaveChangesAsync();

                // ══════════════════════════════════════════════════════
                // 10. ЗАКАЗЫ
                //     Апрель и май 2026: завершённые + предстоящие.
                //     Клиенты: cust1-5, petr, roman.
                //     Адреса выездных — разные точки Москвы.
                // ══════════════════════════════════════════════════════

                // Вспомогательные адреса для выездных заказов
                const string addrArb   = "Москва, ул. Арбат, 15";
                const string addrTver  = "Москва, ул. Тверская, 10";
                const string addrMira  = "Москва, пр. Мира, 22";
                const string addrNArb  = "Москва, ул. Новый Арбат, 8";
                const string addrSad   = "Москва, ул. Садовая, 5";
                const string addrLen   = "Москва, ул. Ленинградская, 45";
                const string addrKut   = "Москва, Кутузовский пр., 12";
                const string addrProf  = "Москва, ул. Профсоюзная, 30";
                const string addrYak   = "Москва, ул. Большая Якиманка, 3";
                const string addrVar   = "Москва, ул. Варшавская, 50";

                // Координаты выездных заказов (разные районы Москвы)
                (double lat, double lng)[] remoteCoords = {
                    (55.7558, 37.6173), (55.7312, 37.5456), (55.8083, 37.5619),
                    (55.7423, 37.6545), (55.6799, 37.5877), (55.7892, 37.7132),
                    (55.7256, 37.4891), (55.7634, 37.5234), (55.7102, 37.6702),
                };

                var orders = new List<Order>();

                // ── Апрель 2026 — все завершённые ──
                orders.Add(MakeOrder(cust1.Id, p01.Id, D(2026,4,1,10,0),  OrderStatus.Completed, s_p01_1, addrArb,  55.7520, 37.5900));
                orders.Add(MakeOrder(cust2.Id, p01.Id, D(2026,4,1,12,0),  OrderStatus.Completed, s_p01_2, addrArb,  55.7520, 37.5900));
                orders.Add(MakeOrder(petr.Id,  p05.Id, D(2026,4,2,10,0),  OrderStatus.Completed, s_p05_1, addrMira, 55.7788, 37.6177));
                orders.Add(MakeOrder(cust3.Id, p06.Id, D(2026,4,2,14,0),  OrderStatus.Completed, s_p06_1, addrNArb, 55.7530, 37.5850));
                orders.Add(MakeOrder(roman.Id, p09.Id, D(2026,4,3,11,0),  OrderStatus.Completed, s_p09_1, addrArb,  55.7520, 37.5900));
                orders.Add(MakeOrder(cust4.Id, p02.Id, D(2026,4,3,10,0),  OrderStatus.Completed, s_p02_1, addrTver, 55.7615, 37.6085));
                orders.Add(MakeOrder(cust5.Id, p14.Id, D(2026,4,4,9,0),   OrderStatus.Completed, s_p14_1, addrLen,  55.7900, 37.5780));
                orders.Add(MakeOrder(cust1.Id, p21.Id, D(2026,4,5,10,0),  OrderStatus.Completed, s_p21_1, "Москва, ул. Ленина, 5", remoteCoords[0].lat, remoteCoords[0].lng));
                orders.Add(MakeOrder(cust2.Id, p24.Id, D(2026,4,5,15,0),  OrderStatus.Completed, s_p24_1, "Москва, Садовое кольцо, 12", remoteCoords[1].lat, remoteCoords[1].lng));
                orders.Add(MakeOrder(petr.Id,  p07.Id, D(2026,4,7,11,0),  OrderStatus.Completed, s_p07_1, addrMira, 55.7788, 37.6177));
                orders.Add(MakeOrder(cust3.Id, p11.Id, D(2026,4,7,14,0),  OrderStatus.Completed, s_p11_1, addrNArb, 55.7530, 37.5850));
                orders.Add(MakeOrder(cust4.Id, p17.Id, D(2026,4,8,10,0),  OrderStatus.Completed, s_p17_1, addrKut,  55.7430, 37.5450));
                orders.Add(MakeOrder(roman.Id, p06.Id, D(2026,4,8,16,0),  OrderStatus.Completed, s_p06_2, addrNArb, 55.7530, 37.5850));
                orders.Add(MakeOrder(cust5.Id, p22.Id, D(2026,4,9,11,0),  OrderStatus.Completed, s_p22_1, "Москва, ул. Советская, 8", remoteCoords[2].lat, remoteCoords[2].lng));
                orders.Add(MakeOrder(cust1.Id, p03.Id, D(2026,4,10,10,0), OrderStatus.Completed, s_p03_1, addrMira, 55.7788, 37.6177));
                orders.Add(MakeOrder(cust2.Id, p15.Id, D(2026,4,10,14,0), OrderStatus.Completed, s_p15_1, addrNArb, 55.7530, 37.5850));
                orders.Add(MakeOrder(petr.Id,  p26.Id, D(2026,4,11,10,0), OrderStatus.Completed, s_p26_1, "Москва, ул. Чкалова, 3",  remoteCoords[3].lat, remoteCoords[3].lng));
                orders.Add(MakeOrder(cust3.Id, p04.Id, D(2026,4,12,9,0),  OrderStatus.Completed, s_p04_1, addrSad,  55.7700, 37.6200));
                orders.Add(MakeOrder(cust4.Id, p27.Id, D(2026,4,12,14,0), OrderStatus.Completed, s_p27_1, "Москва, ул. Пионерская, 7",remoteCoords[4].lat, remoteCoords[4].lng));
                orders.Add(MakeOrder(roman.Id, p01.Id, D(2026,4,14,10,0), OrderStatus.Completed, s_p01_3, addrArb,  55.7520, 37.5900));
                orders.Add(MakeOrder(cust5.Id, p20.Id, D(2026,4,14,11,0), OrderStatus.Completed, s_p20_1, addrLen,  55.7900, 37.5780));
                orders.Add(MakeOrder(cust1.Id, p28.Id, D(2026,4,15,9,0),  OrderStatus.Completed, s_p28_1, "Москва, Парк Горького",    remoteCoords[5].lat, remoteCoords[5].lng));
                orders.Add(MakeOrder(cust2.Id, p09.Id, D(2026,4,15,12,0), OrderStatus.Completed, s_p09_2, addrArb,  55.7520, 37.5900));
                orders.Add(MakeOrder(petr.Id,  p08.Id, D(2026,4,16,10,0), OrderStatus.Completed, s_p08_1, addrTver, 55.7615, 37.6085));
                orders.Add(MakeOrder(cust3.Id, p29.Id, D(2026,4,17,11,0), OrderStatus.Completed, s_p29_1, "Москва, ул. Некрасова, 2", remoteCoords[6].lat, remoteCoords[6].lng));
                orders.Add(MakeOrder(cust4.Id, p10.Id, D(2026,4,18,9,0),  OrderStatus.Completed, s_p10_1, addrProf, 55.7050, 37.5700));
                orders.Add(MakeOrder(roman.Id, p05.Id, D(2026,4,19,14,0), OrderStatus.Completed, s_p05_2, addrMira, 55.7788, 37.6177));
                orders.Add(MakeOrder(cust5.Id, p19.Id, D(2026,4,21,10,0), OrderStatus.Completed, s_p19_1, addrYak,  55.7340, 37.6100));
                orders.Add(MakeOrder(cust1.Id, p12.Id, D(2026,4,22,9,0),  OrderStatus.Completed, s_p12_1, addrSad,  55.7700, 37.6200));
                orders.Add(MakeOrder(cust2.Id, p25.Id, D(2026,4,22,13,0), OrderStatus.Completed, s_p25_1, "Москва, ул. Победы, 15",  remoteCoords[7].lat, remoteCoords[7].lng));
                orders.Add(MakeOrder(petr.Id,  p16.Id, D(2026,4,23,10,0), OrderStatus.Completed, s_p16_1, addrVar,  55.6880, 37.6200));
                orders.Add(MakeOrder(cust3.Id, p14.Id, D(2026,4,24,11,0), OrderStatus.Completed, s_p14_2, addrLen,  55.7900, 37.5780));
                orders.Add(MakeOrder(cust4.Id, p18.Id, D(2026,4,24,14,0), OrderStatus.Completed, s_p18_1, addrKut,  55.7430, 37.5450));
                orders.Add(MakeOrder(roman.Id, p11.Id, D(2026,4,25,10,0), OrderStatus.Completed, s_p11_2, addrNArb, 55.7530, 37.5850));
                orders.Add(MakeOrder(cust5.Id, p30.Id, D(2026,4,26,9,0),  OrderStatus.Completed, s_p30_1, "Москва, ул. Молодёжная, 4",remoteCoords[8].lat, remoteCoords[8].lng));
                orders.Add(MakeOrder(cust1.Id, p13.Id, D(2026,4,28,10,0), OrderStatus.Completed, s_p13_1, addrTver, 55.7615, 37.6085));
                orders.Add(MakeOrder(cust2.Id, p23.Id, D(2026,4,28,14,0), OrderStatus.Completed, s_p23_1, "Москва, Воробьёвы горы",  remoteCoords[0].lat, remoteCoords[0].lng));
                orders.Add(MakeOrder(petr.Id,  p21.Id, D(2026,4,29,10,0), OrderStatus.Completed, s_p21_2, "Москва, ул. Горького, 9",  remoteCoords[1].lat, remoteCoords[1].lng));
                orders.Add(MakeOrder(cust3.Id, p06.Id, D(2026,4,29,15,0), OrderStatus.Completed, s_p06_3, addrNArb, 55.7530, 37.5850));
                orders.Add(MakeOrder(cust4.Id, p01.Id, D(2026,4,30,10,0), OrderStatus.Completed, s_p01_1, addrArb,  55.7520, 37.5900));

                // ── Май 2026 — завершённые (1-15 мая) ──
                orders.Add(MakeOrder(cust5.Id, p05.Id, D(2026,5,2,10,0),  OrderStatus.Completed, s_p05_1, addrMira, 55.7788, 37.6177));
                orders.Add(MakeOrder(cust1.Id, p09.Id, D(2026,5,2,13,0),  OrderStatus.Completed, s_p09_3, addrArb,  55.7520, 37.5900));
                orders.Add(MakeOrder(roman.Id, p07.Id, D(2026,5,3,11,0),  OrderStatus.Completed, s_p07_2, addrMira, 55.7788, 37.6177));
                orders.Add(MakeOrder(petr.Id,  p14.Id, D(2026,5,4,9,0),   OrderStatus.Completed, s_p14_1, addrLen,  55.7900, 37.5780));
                orders.Add(MakeOrder(cust2.Id, p26.Id, D(2026,5,4,12,0),  OrderStatus.Completed, s_p26_2, "Москва, ул. Чкалова, 3",  remoteCoords[3].lat, remoteCoords[3].lng));
                orders.Add(MakeOrder(cust3.Id, p02.Id, D(2026,5,5,10,0),  OrderStatus.Completed, s_p02_2, addrTver, 55.7615, 37.6085));
                orders.Add(MakeOrder(cust4.Id, p11.Id, D(2026,5,5,14,0),  OrderStatus.Completed, s_p11_1, addrNArb, 55.7530, 37.5850));
                orders.Add(MakeOrder(cust5.Id, p24.Id, D(2026,5,6,10,0),  OrderStatus.Completed, s_p24_2, "Москва, ул. Беговая, 6",  remoteCoords[4].lat, remoteCoords[4].lng));
                orders.Add(MakeOrder(cust1.Id, p03.Id, D(2026,5,7,11,0),  OrderStatus.Completed, s_p03_2, addrMira, 55.7788, 37.6177));
                orders.Add(MakeOrder(roman.Id, p17.Id, D(2026,5,7,14,0),  OrderStatus.Completed, s_p17_3, addrKut,  55.7430, 37.5450));
                orders.Add(MakeOrder(petr.Id,  p01.Id, D(2026,5,9,10,0),  OrderStatus.Completed, s_p01_2, addrArb,  55.7520, 37.5900));
                orders.Add(MakeOrder(cust2.Id, p04.Id, D(2026,5,9,9,0),   OrderStatus.Completed, s_p04_2, addrSad,  55.7700, 37.6200));
                orders.Add(MakeOrder(cust3.Id, p28.Id, D(2026,5,10,9,0),  OrderStatus.Completed, s_p28_2, "Москва, Измайловский парк",remoteCoords[5].lat, remoteCoords[5].lng));
                orders.Add(MakeOrder(cust4.Id, p15.Id, D(2026,5,12,10,0), OrderStatus.Completed, s_p15_2, addrNArb, 55.7530, 37.5850));
                orders.Add(MakeOrder(cust5.Id, p19.Id, D(2026,5,12,14,0), OrderStatus.Completed, s_p19_2, addrYak,  55.7340, 37.6100));
                orders.Add(MakeOrder(roman.Id, p06.Id, D(2026,5,13,11,0), OrderStatus.Completed, s_p06_1, addrNArb, 55.7530, 37.5850));
                orders.Add(MakeOrder(cust1.Id, p22.Id, D(2026,5,13,14,0), OrderStatus.Completed, s_p22_2, "Москва, ул. Мира, 7",     remoteCoords[6].lat, remoteCoords[6].lng));
                orders.Add(MakeOrder(petr.Id,  p20.Id, D(2026,5,14,10,0), OrderStatus.Completed, s_p20_2, addrLen,  55.7900, 37.5780));
                orders.Add(MakeOrder(cust2.Id, p29.Id, D(2026,5,14,14,0), OrderStatus.Completed, s_p29_2, "Москва, ул. Флотская, 2", remoteCoords[7].lat, remoteCoords[7].lng));
                orders.Add(MakeOrder(cust3.Id, p09.Id, D(2026,5,15,10,0), OrderStatus.Completed, s_p09_1, addrArb,  55.7520, 37.5900));

                // ── Май 2026 — предстоящие (16-31 мая) ──
                orders.Add(MakeOrder(cust4.Id, p01.Id, D(2026,5,16,10,0), OrderStatus.Created, s_p01_1, addrArb,  55.7520, 37.5900));
                orders.Add(MakeOrder(cust5.Id, p05.Id, D(2026,5,16,14,0), OrderStatus.Created, s_p05_1, addrMira, 55.7788, 37.6177));
                orders.Add(MakeOrder(roman.Id, p14.Id, D(2026,5,16,9,0),  OrderStatus.Created, s_p14_3, addrLen,  55.7900, 37.5780));
                orders.Add(MakeOrder(petr.Id,  p06.Id, D(2026,5,17,10,0), OrderStatus.Created, s_p06_2, addrNArb, 55.7530, 37.5850));
                orders.Add(MakeOrder(cust1.Id, p24.Id, D(2026,5,17,14,0), OrderStatus.Created, s_p24_1, "Москва, ул. Ленина, 5",    remoteCoords[0].lat, remoteCoords[0].lng));
                orders.Add(MakeOrder(cust2.Id, p03.Id, D(2026,5,19,10,0), OrderStatus.Created, s_p03_1, addrMira, 55.7788, 37.6177));
                orders.Add(MakeOrder(cust3.Id, p17.Id, D(2026,5,19,14,0), OrderStatus.Created, s_p17_1, addrKut,  55.7430, 37.5450));
                orders.Add(MakeOrder(cust4.Id, p21.Id, D(2026,5,20,10,0), OrderStatus.Created, s_p21_1, "Москва, ул. Советская, 8", remoteCoords[2].lat, remoteCoords[2].lng));
                orders.Add(MakeOrder(cust5.Id, p11.Id, D(2026,5,20,14,0), OrderStatus.Created, s_p11_2, addrNArb, 55.7530, 37.5850));
                orders.Add(MakeOrder(roman.Id, p02.Id, D(2026,5,20,10,0), OrderStatus.Created, s_p02_3, addrTver, 55.7615, 37.6085));
                orders.Add(MakeOrder(petr.Id,  p26.Id, D(2026,5,21,10,0), OrderStatus.Created, s_p26_1, "Москва, ул. Чкалова, 3",  remoteCoords[3].lat, remoteCoords[3].lng));
                orders.Add(MakeOrder(cust1.Id, p09.Id, D(2026,5,21,12,0), OrderStatus.Created, s_p09_2, addrArb,  55.7520, 37.5900));
                orders.Add(MakeOrder(cust2.Id, p28.Id, D(2026,5,22,9,0),  OrderStatus.Created, s_p28_1, "Москва, Парк Горького",    remoteCoords[5].lat, remoteCoords[5].lng));
                orders.Add(MakeOrder(cust3.Id, p07.Id, D(2026,5,22,11,0), OrderStatus.Created, s_p07_1, addrMira, 55.7788, 37.6177));
                orders.Add(MakeOrder(cust4.Id, p15.Id, D(2026,5,23,10,0), OrderStatus.Created, s_p15_1, addrNArb, 55.7530, 37.5850));
                orders.Add(MakeOrder(cust5.Id, p23.Id, D(2026,5,24,11,0), OrderStatus.Created, s_p23_2, "Москва, Воробьёвы горы",  remoteCoords[0].lat, remoteCoords[0].lng));
                orders.Add(MakeOrder(roman.Id, p19.Id, D(2026,5,24,14,0), OrderStatus.Created, s_p19_3, addrYak,  55.7340, 37.6100));
                orders.Add(MakeOrder(petr.Id,  p04.Id, D(2026,5,26,9,0),  OrderStatus.Created, s_p04_3, addrSad,  55.7700, 37.6200));
                orders.Add(MakeOrder(cust1.Id, p01.Id, D(2026,5,26,10,0), OrderStatus.Created, s_p01_3, addrArb,  55.7520, 37.5900));
                orders.Add(MakeOrder(cust2.Id, p30.Id, D(2026,5,27,10,0), OrderStatus.Created, s_p30_2, "Москва, ул. Молодёжная, 4",remoteCoords[8].lat, remoteCoords[8].lng));
                orders.Add(MakeOrder(cust3.Id, p20.Id, D(2026,5,27,11,0), OrderStatus.Created, s_p20_1, addrLen,  55.7900, 37.5780));
                orders.Add(MakeOrder(cust4.Id, p08.Id, D(2026,5,28,10,0), OrderStatus.Created, s_p08_2, addrTver, 55.7615, 37.6085));
                orders.Add(MakeOrder(cust5.Id, p27.Id, D(2026,5,28,14,0), OrderStatus.Created, s_p27_2, "Москва, ул. Пионерская, 7",remoteCoords[4].lat, remoteCoords[4].lng));
                orders.Add(MakeOrder(roman.Id, p06.Id, D(2026,5,29,10,0), OrderStatus.Created, s_p06_3, addrNArb, 55.7530, 37.5850));
                orders.Add(MakeOrder(petr.Id,  p13.Id, D(2026,5,29,14,0), OrderStatus.Created, s_p13_2, addrTver, 55.7615, 37.6085));
                orders.Add(MakeOrder(cust1.Id, p25.Id, D(2026,5,30,10,0), OrderStatus.Created, s_p25_2, "Москва, ул. Победы, 15",  remoteCoords[7].lat, remoteCoords[7].lng));
                orders.Add(MakeOrder(cust2.Id, p12.Id, D(2026,5,30,9,0),  OrderStatus.Created, s_p12_2, addrSad,  55.7700, 37.6200));
                orders.Add(MakeOrder(cust3.Id, p18.Id, D(2026,5,31,10,0), OrderStatus.Created, s_p18_2, addrKut,  55.7430, 37.5450));
                orders.Add(MakeOrder(cust4.Id, p16.Id, D(2026,5,31,14,0), OrderStatus.Created, s_p16_2, addrVar,  55.6880, 37.6200));

                context.Orders.AddRange(orders);
                await context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // ══════════════════════════════════════════════════════
        // ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ
        // ══════════════════════════════════════════════════════

        /// <summary>Создаёт Service с заданными параметрами.</summary>
        private static Service Svc(string title, string desc, int dur, decimal price,
            int catId, int performerId, int? bizId, bool isRemote, DateTime now) =>
            new Service
            {
                Title = title, Description = desc, DurationMinutes = dur, Price = price,
                Currency = "RUB", CategoryId = catId, PerformerId = performerId,
                BusinessId = bizId, IsRemote = isRemote, IsActive = true, CreatedAt = now
            };

        /// <summary>Создаёт Order с вложенным OrderItem.</summary>
        private static Order MakeOrder(int customerId, int performerId, DateTime startTime,
            OrderStatus status, Service service, string address, double lat, double lng)
        {
            return new Order
            {
                CustomerId           = customerId,
                PerformerId          = performerId,
                StartTime            = startTime,
                Status               = status,
                TotalPrice           = service.Price,
                TotalDurationMinutes = service.DurationMinutes,
                CreatedAt            = startTime.AddDays(-3),
                CompletedAt          = status == OrderStatus.Completed ? startTime.AddMinutes(service.DurationMinutes) : null,
                AddressText          = address,
                Latitude             = lat,
                Longitude            = lng,
                Items = new List<OrderItem>
                {
                    new OrderItem { ServiceId = service.Id, Price = service.Price, DurationMinutes = service.DurationMinutes }
                }
            };
        }

        /// <summary>Краткая запись UTC-даты для сидера.</summary>
        private static DateTime D(int y, int mo, int d, int h, int min) =>
            new DateTime(y, mo, d, h, min, 0, DateTimeKind.Utc);
    }
}
