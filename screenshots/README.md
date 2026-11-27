# Скриншоты

Сюда кладём скриншоты, на которые ссылаются баг-репорты и отчёт. Имена файлов — как в списке ниже, формат PNG.

## Обязательные

| Файл | Что должно быть видно | Как снять |
|---|---|---|
| `01-token-localstorage.png` | DevTools → Application → Local Storage → ключ `token` со значением | Открыть сайт, войти, F12, вкладка Application, слева Local Storage → https://practice.expandtesting.com |
| `02-token-login-response.png` | Ответ `POST /users/login` с полем `token` | F12 → Network → ввести email и пароль → выбрать запрос `login` → вкладка Response или Preview |
| `03-notes-list.png` | Список заметок целиком: счётчик, фильтры, карточки | Главный экран после входа |
| `04-bug1-time.png` | Карточка заметки с датой и временем | Крупно, чтобы читалась строка «November 27, 2026 at 10:25:31» |
| `05-bug1-clock.png` | Часы Windows и время на карточке в одном кадре | Скриншот всего экрана, не окна: тогда видно и время в трее, и карточку |
| `06-bug3-counter.png` | Строка «You have 0/1 notes completed in the all categories» | Крупно, под фильтрами |
| `07-tests-run.png` | Успешный прогон автотестов | В PowerShell: `cd C:\Users\ellst\Desktop\TestingKT9`, затем `dotnet test tests\ApiTests\ApiTests.csproj` |

## Желательные

| Файл | Что должно быть видно | Как снять |
|---|---|---|
| `08-swagger.png` | Страница документации API со списком эндпоинтов | https://practice.expandtesting.com/notes/api/api-docs/ |
| `09-profile.png` | Экран профиля с вкладками и полями | Ссылка Profile в шапке |
| `10-register-success.png` | Сообщение «User account created successfully» | Зарегистрировать новый аккаунт |
| `11-validation-error.png` | Красные сообщения «Title is required» и «Description is required» | Нажать + Add Note, сразу нажать Create |

## Как делать

1. Windows: `Win + Shift + S`, выделить область, затем сохранить.
2. Или `Alt + PrtScr` — копирует активное окно, вставить в Paint и сохранить.
3. Для кадра с часами (файл 05) нужен скриншот всего экрана, иначе время в трее не попадёт.
4. Класть файлы прямо в эту папку `C:\Users\ellst\Desktop\TestingKT9\screenshots`.

Когда файлы появятся — сообщи, я вставлю ссылки на них в баг-репорты и README.
