Опис проблеми
- В початковому коді адаптер не використовується, клієнт знає про два API парсерів.

Архітектурні рішення
- Додано IAstProvider та ExternalParserAdapter; зовнішній парсер мапиться до внутрішнього формату через адаптер.
- Всі виклики до парсерів йдуть через загальний контракт.

Інструкція запуску
- Стартер: dotnet run --project Task4.Adapter/Task4.Adapter.csproj
- Рішення: dotnet run --project Task4.Adapter.sol/Task4.Adapter.sol.csproj

Самоперевірка
- Один контракт IAstProvider використовується для обох джерел.
