Опис проблеми
- Дублювання логіки фаз аналізу; потрібно об'єднати в один template метод.

Архітектурні рішення
- Створили AnalyzerTemplate з Analyze() як шаблоном; Hook-методи для варіантів реалізації.
- StrictAnalyzer та RelaxedAnalyzer реалізують тільки hook-методи.

Інструкція запуску
- Стартер: dotnet run --project Task3.Template/Task3.Template.csproj
- Рішення: dotnet run --project Task3.Template.sol/Task3.Template.sol.csproj

Самоперевірка
- Фази parse → validate → report однакові для обох реалізацій, зміни в одному місці (AnalyzerTemplate.Analyze()).
