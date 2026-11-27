using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

var outputPath = args.Length > 0 ? args[0] : "study-guide.docx";

using var package = WordprocessingDocument.Create(outputPath, WordprocessingDocumentType.Document);
var mainPart = package.AddMainDocumentPart();
var document = new Document();
var body = new Body();
mainPart.Document = document;
document.Append(body);

body.Append(Title("Как мы тестировали Notes App"));
body.Append(Lead("Учебный конспект к финальному заданию по курсу «Тестирование». Ноябрь 2026."));

body.Append(H1("1. О чём эта работа"));
body.Append(P("Задание требовало взять чужой сайт в интернете и пройти по нему полный цикл тестирования: разобраться, как он устроен, придумать проверки, найти дефекты, замерить скорость и написать отчёт. Проще говоря, нужно было сыграть роль тестировщика, который получил незнакомый продукт и должен сказать о нём что-то осмысленное."));
body.Append(P("Этот документ — не отчёт, а объяснение. Здесь по шагам разобрано, что мы делали, зачем и как это устроено внутри. Отчёт лежит отдельно, он для комиссии; этот текст — для того, чтобы понимать тему и уметь объяснить её своими словами."));

body.Append(H1("2. Что такое тестирование, если коротко"));
body.Append(P("Тестирование — это проверка того, что продукт ведёт себя так, как ожидается, и поиск мест, где он ведёт себя иначе. Важная мысль, которую часто путают: тестирование не доказывает, что ошибок нет. Оно снижает риск того, что ошибка дойдёт до пользователя, и делает этот риск измеримым."));
body.Append(P("На практике тестировщик отвечает на три вопроса: что именно должно происходить, как это проверить и что мы имеем на самом деле. Всё остальное — инструменты, документы и метрики — обслуживает эти три вопроса."));

body.Append(H1("3. Что мы тестировали и как оно устроено"));
body.Append(P("Объект — учебное приложение «заметки» на сайте practice.expandtesting.com. Это одностраничное приложение (SPA): браузер один раз загружает программу на JavaScript, а дальше она сама перерисовывает экраны, не перезагружая страницу. Данные приложение берёт с сервера по протоколу REST, обмениваясь JSON-сообщениями."));

body.Append(H2("3.1. Как устроен вход и зачем токен"));
body.Append(P("Сайт не хранит пароль в браузере. Пользователь вводит email и пароль, приложение отправляет их на адрес POST /notes/api/users/login, сервер проверяет и возвращает длинную строку — токен из 64 символов. Приложение кладёт токен в localStorage (хранилище браузера, которое живёт после закрытия вкладки) и дальше в каждом запросе отправляет его в заголовке x-auth-token."));
body.Append(P("Смысл простой: пароль передаётся один раз, а дальше сервер узнаёт пользователя по токену. Если токен украден — его можно отозвать. Именно так работает выход из аккаунта: запрос DELETE /users/logout делает токен недействительным, и следующий запрос с ним получает ответ 401."));

body.Append(H2("3.2. Единый формат ответа"));
body.Append(P("Все ответы API выглядят одинаково, это удобно и для программы, и для тестировщика:"));
body.Append(Code("{ \"success\": true, \"status\": 200, \"message\": \"Login successful\", \"data\": { ... } }"));
body.Append(P("Поле success говорит, всё ли прошло хорошо, message — человекочитаемое пояснение, data — сами данные. Поэтому в тестах можно проверять и код ответа, и текст сообщения."));

body.Append(H2("3.3. Экраны приложения"));
body.Append(Table(
    new[] { "Экран", "Что делает" },
    new[]
    {
        new[] { "Главная", "предлагает войти или зарегистрироваться" },
        new[] { "Регистрация", "создаёт аккаунт по email, имени и паролю" },
        new[] { "Вход", "проверяет данные и выдаёт токен" },
        new[] { "Сброс пароля", "отправляет письмо со ссылкой восстановления" },
        new[] { "Список заметок", "поиск, фильтр по категориям, счётчик, карточки заметок" },
        new[] { "Профиль", "просмотр данных, смена имени, телефона, компании, пароля, удаление аккаунта" }
    }));

body.Append(H1("4. Какие виды тестирования мы применили"));
body.Append(P("«Виды тестирования» — это не бюрократия, а разные точки зрения на один продукт. Каждый вид отвечает на свой вопрос, и вместе они дают более полную картину."));
body.Append(Table(
    new[] { "Вид", "Какой вопрос задаёт", "Что мы делали" },
    new[]
    {
        new[] { "Поверхностное (smoke)", "Продукт вообще живой?", "Прошли по всем шести экранам, зафиксировали, что открывается и работает" },
        new[] { "Исследовательское (exploratory)", "Что тут есть и где слабые места?", "Изучали интерфейс без заранее написанных кейсов, сразу записывали наблюдения" },
        new[] { "Функциональное", "Каждая функция делает обещанное?", "Составили список из 16 функций и проверили каждую" },
        new[] { "Негативное", "Что будет, если сделать неправильно?", "Пустые поля, неверный пароль, чужие данные, испорченный токен" },
        new[] { "Граничные значения", "Где ломается на краях диапазона?", "Проверили длину заголовка и описания: 3, 4, 100, 101 символ" },
        new[] { "API-тестирование", "Сервер корректен без интерфейса?", "Проверяли 17 операций напрямую, в обход браузера" },
        new[] { "Безопасность (базовая)", "Данные защищены от чужих?", "Запросы без токена, с битым токеном, попытка прочитать чужую заметку" },
        new[] { "Производительность", "Насколько быстро отвечает?", "По 10 замеров логина и списка заметок плюс загрузка страницы в браузере" }
    }));
body.Append(Note("Почему границы — это важно. Ошибки чаще всего живут не в середине диапазона, а на краях: «до 100 символов» проверяют на 100 и на 101. Именно так мы нашли, что заголовок заметки ограничен сотней символов, а не двумястами, как можно было предположить."));

body.Append(H1("5. Тест-кейс: что это и из чего состоит"));
body.Append(P("Тест-кейс — это заранее описанная проверка: при таких-то условиях сделать такие-то шаги и получить такой-то результат. Он нужен, чтобы проверку можно было повторить — тобой завтра, коллегой или программой."));
body.Append(P("Хороший тест-кейс состоит из полей:"));
body.Append(Bullet("ID — номер, по которому на кейс ссылаются баг-репорты и отчёт;"));
body.Append(Bullet("Название — одно предложение: что и при каких условиях проверяем;"));
body.Append(Bullet("Предусловие — что должно быть готово до начала, например пользователь зарегистрирован;"));
body.Append(Bullet("Шаги — последовательность действий;"));
body.Append(Bullet("Ожидаемый результат — что должно произойти по требованиям;"));
body.Append(Bullet("Фактический результат и статус — что произошло на самом деле: пройден или нет."));
body.Append(P("Пример из нашей работы:"));
body.Append(Table(
    new[] { "Поле", "Значение" },
    new[]
    {
        new[] { "ID", "TC-25" },
        new[] { "Название", "Создание заметки с заголовком длиннее 100 символов" },
        new[] { "Предусловие", "Пользователь авторизован, токен получен" },
        new[] { "Шаги", "1. Отправить POST /notes с заголовком из 101 символа. 2. Посмотреть код ответа и сообщение" },
        new[] { "Ожидаемый результат", "Ответ 400, заметка не создана, в сообщении указано допустимое ограничение" },
        new[] { "Фактический результат", "Ответ 400, сообщение «Title must be between 4 and 100 characters» — совпадает с ожиданием" },
        new[] { "Статус", "Пройден" }
    }));
body.Append(P("Чем тест-кейс отличается от чек-листа: чек-лист — это список «что проверить» без деталей, тест-кейс — инструкция «как проверить и что должно получиться». Чек-лист быстрее писать, тест-кейс легче передать другому человеку."));

body.Append(H1("6. Тестовое покрытие и как мы его считали"));
body.Append(P("Покрытие отвечает на вопрос: какую долю функциональности мы вообще проверили. Это не «покрытие кода» (сколько строк программы выполнилось), а покрытие требований и функций."));
body.Append(P("Считается просто: количество функций, для которых есть хотя бы один тест-кейс, делится на общее количество выявленных функций. У нас в приложении нашлось 16 функций — от регистрации до удаления аккаунта, — и на каждую есть тест-кейсы. Получается 16 из 16, то есть 100% по функциям. При этом глубина разная: где-то один кейс, где-то пять, потому что функция сложнее."));
body.Append(P("Чтобы это не осталось словами, строится матрица трассируемости — таблица «функция → тест-кейсы → результат». По ней видно, что ни одна функция не осталась без проверки, и это и есть доказательство покрытия."));
body.Append(Note("Почему 80% — не самоцель. Полное покрытие по строкам кода недостижимо и не нужно: часть кода — обработка редких сбоев. Для задания порог 80% означает другое: чтобы не забыли целые куски продукта, например «а как же сброс пароля?»."));

body.Append(H1("7. Баг-репорт: как описать дефект так, чтобы его починили"));
body.Append(P("Баг-репорт — описание дефекта, по которому разработчик может его воспроизвести. Минимальный набор: заголовок, окружение, шаги, ожидаемый результат, фактический результат, важность, вложения."));
body.Append(P("Два поля, которые постоянно путают:"));
body.Append(Bullet("Severity (серьёзность) — насколько сильно дефект ломает продукт: блокирующий, критический, серьёзный, мелкий;"));
body.Append(Bullet("Priority (приоритет) — насколько срочно это чинить: дефект может быть серьёзным, но встречаться у одного пользователя из тысячи."));
body.Append(P("Пример реального дефекта из нашей работы:"));
body.Append(Table(
    new[] { "Поле", "Значение" },
    new[]
    {
        new[] { "Заголовок", "Время создания заметки показывается в UTC без указания часового пояса" },
        new[] { "Окружение", "Windows 11, Chrome, часовой пояс UTC+3, аккаунт qa.notes.2026@example.com" },
        new[] { "Шаги", "1. Войти в приложение. 2. Создать заметку в 13:25 по местному времени. 3. Посмотреть дату на карточке" },
        new[] { "Ожидаемый результат", "Время показано в часовом поясе пользователя либо с явной пометкой UTC" },
        new[] { "Фактический результат", "На карточке «November 27, 2026 at 10:25:31», разница с местным временем 3 часа, пометки о зоне нет" },
        new[] { "Severity / Priority", "Мелкий / низкий: данные не теряются, но время можно понять неправильно" }
    }));
body.Append(P("Отдельно про «ложные баги». Пока мы работали, две гипотезы о дефектах не подтвердились: пустое тело ответа при ошибке 400 (тело было, его не показывал PowerShell 5.1) и «профиль не сохраняет телефон» (сохраняет, просто формат телефона был неверный). Вывод: прежде чем писать баг-репорт, дефект нужно воспроизвести дважды и разными инструментами."));

body.Append(H1("8. Метрики: что мы измеряли и что эти числа значат"));
body.Append(P("Для времени отклика есть несколько разных величин, и путать их нельзя:"));
body.Append(Table(
    new[] { "Метрика", "Что означает" },
    new[]
    {
        new[] { "TTFB", "время до первого байта ответа сервера — насколько быстро сервер начал отвечать" },
        new[] { "DOMContentLoaded", "когда браузер разобрал HTML и построил структуру страницы" },
        new[] { "load", "когда догрузились картинки, стили и скрипты — страница полностью готова" },
        new[] { "Время ответа API", "сколько миллисекунд сервер отвечает на конкретный запрос" }
    }));
body.Append(P("Одно измерение ничего не говорит: сеть нестабильна. Поэтому мы делали по 10 замеров и смотрели на медиану и p95. Медиана — типичное значение. p95 — значение, ниже которого уложились 95% запросов; это честный ответ на вопрос «как будет в плохой день». Среднее арифметическое для скорости плохо: один медленный запрос его испортит."));
body.Append(Table(
    new[] { "Операция", "Среднее", "Медиана", "p95", "Минимум", "Максимум" },
    new[]
    {
        new[] { "POST /users/login", "330,6 мс", "276,3 мс", "776,5 мс", "258,7 мс", "776,5 мс" },
        new[] { "GET /notes", "182,7 мс", "180,8 мс", "217,0 мс", "171,4 мс", "217,0 мс" }
    }));
body.Append(P("Читать это надо так: обычный вход занимает около 276 мс, список заметок — около 181 мс. Выброс 776 мс у логина — это первый, «холодный» запрос, когда сервер прогревает кеш. Именно поэтому одного замера недостаточно: он показал бы 776 мс, и мы решили бы, что вход медленный."));

body.Append(H1("9. Автотесты на C#: зачем они, если есть ручное тестирование"));
body.Append(P("Ручное тестирование хорошо тем, что человек замечает неожиданное. Плохо тем, что повторять 30 проверок после каждой правки долго и скучно, а на пятом прогоне начинаются ошибки по невнимательности. Автотесты берут на себя повторяемое, оставляя человеку исследование."));
body.Append(P("Тесты бывают разного уровня: юнит-тесты проверяют отдельную функцию, API-тесты — сервер целиком через его интерфейс, UI-тесты водят мышкой по экрану. Мы сделали API-уровень: он в десятки раз быстрее UI и не зависит от вёрстки, а проверяет ту же бизнес-логику."));

body.Append(H2("9.1. Как устроен проект тестов"));
body.Append(Table(
    new[] { "Папка или файл", "Зачем" },
    new[]
    {
        new[] { "Infrastructure/NotesApiClient.cs", "обёртка над HTTP-клиентом: login, getNotes, createNote и остальные" },
        new[] { "Infrastructure/TestUserFactory.cs", "создаёт уникальных пользователей, чтобы тесты не мешали друг другу" },
        new[] { "Models/", "классы, в которые превращается JSON из ответов сервера" },
        new[] { "Fixtures/ApiFixture.cs", "один раз логинится и передаёт токен всем тестам коллекции" },
        new[] { "Tests/", "проверки по смыслу: авторизация, заметки, валидация, профиль, безопасность, производительность" }
    }));
body.Append(P("Отдельно про фикстуру: логиниться в каждом тесте медленно и создаёт лишнюю нагрузку, поэтому это делается один раз на группу тестов. Важный нюанс, который мы поймали на практике: выход из аккаунта убивает токен, поэтому тест на выход нельзя запускать на общем аккаунте — он сломает остальные тесты. Такой тест создаёт временного пользователя."));

body.Append(H2("9.2. Как выглядит тест"));
body.Append(P("Любой тест состоит из трёх частей: подготовка, действие, проверка."));
body.Append(Code("[Fact]"));
body.Append(Code("public async Task Login_WithValidCredentials_ReturnsToken()"));
body.Append(Code("{"));
body.Append(Code("    var response = await _api.Client.LoginAsync("));
body.Append(Code("        TestUserFactory.DefaultEmail, TestUserFactory.DefaultPassword);"));
body.Append(Code(""));
body.Append(Code("    Assert.Equal(HttpStatusCode.OK, response.StatusCode);"));
body.Append(Code("    Assert.False(string.IsNullOrWhiteSpace(response.Data!.Data!.Token));"));
body.Append(Code("    Assert.Equal(64, response.Data.Data.Token.Length);"));
body.Append(Code("}"));
body.Append(P("Имя теста — это уже утверждение: «вход с верными данными возвращает токен». Через месяц по списку имён можно понять, что проверяется, не открывая код. Внутри нет комментариев: если приходится объяснять строку, значит имя переменной или метода выбрано плохо."));

body.Append(H2("9.3. Как запустить"));
body.Append(Code("dotnet test tests/ApiTests/ApiTests.csproj"));
body.Append(P("В конце прогона видно, сколько тестов прошло и сколько упало. Упавший тест показывает ожидаемое и фактическое значение — с этого и начинают разбор. У нас проходят все 30 тестов; один замер производительности к тому же пишет результаты в файл api/metrics-api.csv."));

body.Append(H1("10. Итоги и оценка качества"));
body.Append(P("Приложение выполняет обещанное: регистрация, вход, работа с заметками, профиль. Токен выдаётся и корректно отзывается при выходе, данные пользователей изолированы — чужую заметку получить нельзя. Валидация на сервере есть и работает: пустые поля и превышение длины отклоняются с понятным сообщением."));
body.Append(P("Слабые места нашлись в мелочах: время создания заметки показывается в UTC без пометки, сообщение о телефоне описывает правило неточно, в счётчике заметок грамматическая ошибка. Ни одно из этих замечаний не мешает пользоваться продуктом, поэтому общая оценка — работоспособный учебный продукт с косметическими дефектами."));

body.Append(H1("11. Словарь терминов"));
body.Append(Table(
    new[] { "Термин", "Значение" },
    new[]
    {
        new[] { "SUT", "System Under Test — система, которую тестируют" },
        new[] { "Smoke-тест", "короткая проверка, что продукт вообще работает" },
        new[] { "Тест-кейс", "описанная проверка с шагами и ожидаемым результатом" },
        new[] { "Чек-лист", "список того, что нужно проверить, без деталей" },
        new[] { "Покрытие", "доля функциональности, охваченная проверками" },
        new[] { "Трассируемость", "связь «требование → тест → результат»" },
        new[] { "Баг-репорт", "описание дефекта для разработчика" },
        new[] { "Severity / Priority", "серьёзность дефекта и срочность исправления" },
        new[] { "Регрессия", "поломка того, что раньше работало" },
        new[] { "Токен", "строка, которой сервер узнаёт пользователя вместо пароля" },
        new[] { "REST API", "способ общения программ по HTTP с понятными адресами и методами" },
        new[] { "p95", "значение, ниже которого уложились 95% запросов" }
    }));

body.Append(new SectionProperties(
    new PageSize { Width = 11906, Height = 16838 },
    new PageMargin { Top = 1134, Right = 850, Bottom = 1134, Left = 1701, Header = 708, Footer = 708, Gutter = 0 }));

package.Save();
Console.WriteLine("saved: " + Path.GetFullPath(outputPath));

static Paragraph Title(string text) => new(
    new ParagraphProperties(new SpacingBetweenLines { After = "60" }, new BottomBorder { Val = BorderValues.Single, Size = 12, Color = "17365D", Space = 4 }),
    new Run(new RunProperties(new Bold(), new FontSize { Val = "40" }, new Color { Val = "17365D" }), new Text(text)));

static Paragraph Lead(string text) => new(
    new ParagraphProperties(new SpacingBetweenLines { Before = "120", After = "240" }),
    new Run(new RunProperties(new FontSize { Val = "23" }, new Color { Val = "555555" }), new Text(text)));

static Paragraph H1(string text) => new(
    new ParagraphProperties(new SpacingBetweenLines { Before = "360", After = "140" }, new KeepNext()),
    new Run(new RunProperties(new Bold(), new FontSize { Val = "30" }, new Color { Val = "1F4E79" }), new Text(text)));

static Paragraph H2(string text) => new(
    new ParagraphProperties(new SpacingBetweenLines { Before = "240", After = "100" }, new KeepNext()),
    new Run(new RunProperties(new Bold(), new FontSize { Val = "24" }, new Color { Val = "2E5C8A" }), new Text(text)));

static Paragraph P(string text) => new(
    new ParagraphProperties(new SpacingBetweenLines { After = "120", Line = "276", LineRule = LineSpacingRuleValues.Auto }, new Justification { Val = JustificationValues.Both }),
    new Run(new RunProperties(new FontSize { Val = "22" }), new Text(text) { Space = SpaceProcessingModeValues.Preserve }));

static Paragraph Bullet(string text) => new(
    new ParagraphProperties(new SpacingBetweenLines { After = "60", Line = "276", LineRule = LineSpacingRuleValues.Auto }, new Indentation { Left = "420", Hanging = "180" }),
    new Run(new RunProperties(new FontSize { Val = "22" }), new Text("• " + text) { Space = SpaceProcessingModeValues.Preserve }));

static Paragraph Code(string text) => new(
    new ParagraphProperties(
        new SpacingBetweenLines { After = "0", Before = "0", Line = "240", LineRule = LineSpacingRuleValues.Auto },
        new Shading { Val = ShadingPatternValues.Clear, Fill = "F4F5F7" },
        new Indentation { Left = "240" }),
    new Run(new RunProperties(new RunFonts { Ascii = "Consolas", HighAnsi = "Consolas" }, new FontSize { Val = "18" }, new Color { Val = "1A1A1A" }), new Text(text) { Space = SpaceProcessingModeValues.Preserve }));

static Paragraph Note(string text) => new(
    new ParagraphProperties(
        new SpacingBetweenLines { Before = "120", After = "160", Line = "268", LineRule = LineSpacingRuleValues.Auto },
        new Shading { Val = ShadingPatternValues.Clear, Fill = "EAF1F8" },
        new ParagraphBorders(new LeftBorder { Val = BorderValues.Single, Size = 18, Color = "2E5C8A", Space = 6 }),
        new Indentation { Left = "240" }),
    new Run(new RunProperties(new FontSize { Val = "21" }), new Text(text) { Space = SpaceProcessingModeValues.Preserve }));

static Table Table(string[] header, string[][] rows)
{
    var table = new Table();
    table.Append(new TableProperties(
        new TableWidth { Width = "5000", Type = TableWidthUnitValues.Pct },
        new TableBorders(
            new TopBorder { Val = BorderValues.Single, Size = 4, Color = "B6C7D6" },
            new BottomBorder { Val = BorderValues.Single, Size = 4, Color = "B6C7D6" },
            new LeftBorder { Val = BorderValues.Single, Size = 4, Color = "B6C7D6" },
            new RightBorder { Val = BorderValues.Single, Size = 4, Color = "B6C7D6" },
            new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4, Color = "B6C7D6" },
            new InsideVerticalBorder { Val = BorderValues.Single, Size = 4, Color = "B6C7D6" }),
        new TableCellMarginDefault(
            new TopMargin { Width = "60", Type = TableWidthUnitValues.Dxa },
            new BottomMargin { Width = "60", Type = TableWidthUnitValues.Dxa },
            new LeftMargin { Width = "100", Type = TableWidthUnitValues.Dxa },
            new RightMargin { Width = "100", Type = TableWidthUnitValues.Dxa })));

    var headerRow = new TableRow();
    foreach (var cell in header)
    {
        headerRow.Append(Cell(cell, true));
    }
    table.Append(headerRow);

    foreach (var row in rows)
    {
        var tableRow = new TableRow();
        foreach (var cell in row)
        {
            tableRow.Append(Cell(cell, false));
        }
        table.Append(tableRow);
    }

    return table;
}

static TableCell Cell(string text, bool isHeader) => new(
    new TableCellProperties(
        new Shading { Val = ShadingPatternValues.Clear, Fill = isHeader ? "DBE5F1" : "FFFFFF" },
        new TableCellVerticalAlignment { Val = TableVerticalAlignmentValues.Top }),
    new Paragraph(
        new ParagraphProperties(new SpacingBetweenLines { After = "0", Line = "240", LineRule = LineSpacingRuleValues.Auto }),
        new Run(
            new RunProperties(new FontSize { Val = "19" }, new Bold { Val = isHeader }),
            new Text(text) { Space = SpaceProcessingModeValues.Preserve })));
