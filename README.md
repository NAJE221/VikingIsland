
## Автоматический запуск (рекомендуется)

1. Перейдите в раздел **[Releases](https://github.com/NAJE221/VikingIsland/releases)** и скачайте последнюю версию:
   - `VikingIsland-Server-v1.0-Windows-x64.exe` - сервер
   - `VikingIsland-Setup-v1.0-Windows-x64.exe` - клиент (.NET MAUI)
2. **Сначала** запустите **`VikingIsland-Server-v1.0-Windows-x64.exe`**.
3. **Затем** запустите **`VikingIsland-Setup-v1.0-Windows-x64.exe`**.

## Как начать игру
В окне клиента введите **уникальное** имя пользователя и введите **IP сервера** к которому хотите подключиться. Далее нажмите кнопку Вход.
Для тестирования игры с несколькими участниками запустите ещё от 1 до 3 экземпляров клиента (игра поддерживает от 1 до 4 игроков).
В лобби нажмите кнопку Играть, чтобы начать партию.

>Ознакомиться с игрой подробнее можно [тут](./docs/GAME_INFO.md).

<br>

## Ручной запуск

### Структура проекта

* **VikingIsland.Core** - общие модели, DTO, перечисления и игровая логика.
* **VikingIsland.Server** - TCP-сервер (слушает порт `8888` на всех интерфейсах `IPAddress.Any`).
* **VikingIsland.MAUI** - клиент (подключается к IP которое ввёл пользователь в меню игры по порту `8888`).

## Требования и установка окружения

Для сборки и запуска понадобятся **.NET SDK 9** (или выше) и установленный workload **MAUI**.

### 1. Установка .NET SDK и MAUI (Windows)
Выполните в PowerShell или командной строке (желательно от имени администратора):

```powershell
winget install Microsoft.DotNet.SDK.9
dotnet workload install maui
```
*(После установки может потребоваться перезапуск терминала.)*

### 2. Проверка установки

```powershell
dotnet --info
dotnet workload list
```
В выводе `dotnet --info` должна быть версия SDK `9.x.x`, а в `dotnet workload list` — строка с `maui`.

### 3. Восстановление зависимостей и сборка

```powershell
dotnet restore
dotnet build VikingIsland.Server/VikingIsland.Server.csproj
dotnet build VikingIsland.MAUI/VikingIsland.MAUI.csproj -f net9.0-windows10.0.19041.0
```

## Запуск приложения

### 1. Запуск сервера
Откройте терминал в корневой папке решения и выполните:

```bash
dotnet run --project VikingIsland.Server
```

После успешного запуска в консоли появится сообщение:
> `Сервер запущен. Ожидание подключений...`

### 2. Запуск клиента
Откройте **второй** терминал (или запустите проект через Visual Studio / Rider) и выполните команду для вашей платформы. Например, для Windows:

```bash
dotnet run --project VikingIsland.MAUI -f net9.0-windows10.0.19041.0
```
*(Если у вас установлена другая версия SDK/таргета, укажите её вместо `net9.0-windows10.0.19041.0`.)*

### 3. [Начать игру](#как-начать-игру)

<br>
<br>

