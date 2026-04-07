Опис проблеми
- Стартовий код обходу AST має вкладені умови в одному методі; потребує патерну Visitor.

Архітектурні рішення
- Додано інтерфейси IAstNode, IAstVisitor та новий MetricsVisitor.
- Вузли FunctionNode, CallNode, LiteralNode залишаються без змін; Accept(visitor) делегує обробку.

Інструкція запуску
- Запуск через стартер: dotnet run --project Task1.Visitor/Task1.Visitor.csproj
- А також через рішення: dotnet run --project Task1.Visitor.sol/Task1.Visitor.sol.csproj

Самоперевірка
- Новий visitor реалізує обхід без змін вузлів; збирає метрики через Visit-методи.
