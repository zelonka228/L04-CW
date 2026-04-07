Опис проблеми
- Прямий виклик сервісів в клієнтському коді; потрібно зробити фасад та командний транспорт.

Архітектурні рішення
- Імплементовано дві команди: InlineConstantCommand та RenameSymbolCommand, CommandBus з журналом.
- AnalyzerFacade запускає пайплайн через один публічний метод.

Інструкція запуску
- Стартер: dotnet run --project Task5.CommandFacade/Task5.CommandFacade.csproj
- Рішення: dotnet run --project Task5.CommandFacade.sol/Task5.CommandFacade.sol.csproj

Самоперевірка
- Клієнт взаємодіє лише через фасад; журнал команд демонструє трансформації.
