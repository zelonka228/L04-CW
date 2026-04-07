Опис проблеми
- Прямі виклики сервісів; потрібно створити фасад та командну систему.

Архітектурні рішення
- Реалізовано дві команди та CommandBus з журналом; створено AnalyzerFacade з одним методом запуску пайплайна.

Інструкція запуску
- Стартер: dotnet run --project Task5.CommandFacade/Task5.CommandFacade.csproj
- Рішення: dotnet run --project Task5.CommandFacade.sol/Task5.CommandFacade.sol.csproj

Самоперевірка
- Взаємодія через фасад; журнал відображає трансформації.
