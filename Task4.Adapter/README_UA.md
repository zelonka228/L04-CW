Опис проблеми
- Клієнт залежить від двох різних API парсерів; треба уніфікувати контракт через адаптер.

Архітектурні рішення
- Введено IAstProvider та ExternalParserAdapter; адаптер мапить зовнішнє дерево до внутрішнього AstDocument.
- Тепер клієнт використовує один контракт IAstProvider незалежно від джерела.

Інструкція запуску
- Стартер: dotnet run --project Task4.Adapter/Task4.Adapter.csproj
- Рішення: dotnet run --project Task4.Adapter.sol/Task4.Adapter.sol.csproj

Самоперевірка
- Клієнт отримує Ast через IAstProvider; обидва джерела працюють через один контракт.
