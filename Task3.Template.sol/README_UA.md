Опис проблеми
- Дублювання логіки фаз аналізу; потрібно об'єднати в один шаблон (template method).

Архітектурні рішення
- Аналізатор-базовий AnalyzerTemplate з Analyze() та hook-методами Prepare, Walk, Validate; Report має дефолтну реалізацію.
- StrictAnalyzer та RelaxedAnalyzer наслідують базовий клас і реалізують hooks.

Інструкція запуску
- Стартер: dotnet run --project Task3.Template/Task3.Template.csproj
- Рішення: dotnet run --project Task3.Template.sol/Task3.Template.sol.csproj

Самоперевірка
- Порядок фаз фіксований в одному місці; зміни робляться через AnalyzerTemplate.Analyze().
