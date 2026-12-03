# Avalonia UI Auth App (.NET 10)

Десктопное приложение на **Avalonia UI** и **.NET 10**, демонстрирующее реализацию паттерна MVVM, работу с REST API (авторизация, регистрация, профиль пользователя), внедрение зависимостей и навигацию без обращения к UI из кода представлений.

---

## Стек технологий и обоснование NuGet-пакетов

1. **`Avalonia` / `Avalonia.Desktop` / `Avalonia.Themes.Fluent` / `Avalonia.Fonts.Inter` / `AvaloniaUI.DiagnosticsSupport`**
   * **Обоснование:** Базовые пакеты Avalonia UI, тема Fluent, встроенный шрифт Inter для одинакового отображения текста на разных ОС и инструменты отладки UI (DevTools).
2. **`CommunityToolkit.Mvvm`**
   * **Обоснование:** Реализация MVVM с использованием атрибутов `[ObservableProperty]` и `[RelayCommand]` — избавляет от шаблонного кода при реализации `INotifyPropertyChanged` и команд.
3. **`Microsoft.Extensions.DependencyInjection`**
   * **Обоснование:** Стандартный DI-контейнер для внедрения сервисов и ViewModel через конструкторы.
4. **`Microsoft.Extensions.Http`**
   * **Обоснование:** Используется для удобной регистрации и настройки `HttpClient` (базовый адрес, таймаут, заголовки) через `IHttpClientFactory` в DI-контейнере.
5. **`Microsoft.Extensions.Configuration.Json` и `Microsoft.Extensions.Options.ConfigurationExtensions`**
   * **Обоснование:** Используются для чтения настроек API (`BaseUrl`, `TimeoutSeconds`) из внешнего файла `appsettings.json` и передачи их в сервисы через `IOptions<ApiSettings>`.

---

## Тестирование авторизации (особенности Fake API)

Используемый стенд (`fakeapifordevs.vercel.app`) работает как stateless mock-сервер:
* Эндпоинт `POST /api/auth/register` принимает любые валидные данные (`email`, `name`, `password`) и возвращает `201 Created`, но не сохраняет нового пользователя в постоянную БД.
* Для проверки прямого входа через `POST /api/auth/login` используйте тестовую учетную запись песочницы (или укажите `DemoKey` в `appsettings.json`):
  * **Email:** `dev@example.com`
  * **Password:** `supersecure`
