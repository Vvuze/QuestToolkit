# Quest Toolkit

Небольшая система квестов для Unity. Квесты настраиваются в инспекторе через ScriptableObject, а интерфейс и триггеры общаются с ними через события и не держат прямых ссылок друг на друга.

Учебный проект: я писал его, чтобы отработать ScriptableObject-конфигурации, событийную модель и юнит-тесты логики на чистом C#.

## Возможности

- Квест описывается ассетом `QuestData` (название, описание, список целей со счётчиками).
- Цели с количеством: «собрать 3 монеты», «открыть дверь».
- События `QuestStarted`, `ProgressChanged`, `QuestCompleted` в `QuestLog`.
- Триггер-зона `QuestObjectiveTrigger`, которая засчитывает прогресс при входе игрока.
- Готовый HUD на TextMeshPro: подписывается в `OnEnable`, отписывается в `OnDisable`.
- Логика квеста (`QuestProgress`) вынесена в обычный C#-класс и покрыта EditMode-тестами.

## Установка

1. Скопируй папку `Assets/QuestToolkit` в свой Unity-проект.
2. В Unity: **Assets → Create → Quest Toolkit → Quest**. Заполни `Id`, название и цели (у каждой цели свой `Id` и нужное количество).
3. Создай пустой объект на сцене и добавь на него `QuestLog`.
4. Добавь `QuestStarter`, укажи в нём `QuestLog` и список квестов, которые должны стартовать вместе со сценой.
5. Для зоны с целью: объект с коллайдером (включи **Is Trigger**), компонент `QuestObjectiveTrigger`, укажи `QuestLog` и `Id` цели. У игрока должен быть тег `Player`.
6. Для интерфейса: объект с `TMP_Text` и компонент `QuestHud`, укажи `QuestLog` и текстовое поле.

Из своего кода прогресс можно засчитать так:

```csharp
questLog.ReportProgress("coins");      // +1
questLog.ReportProgress("coins", 5);   // +5
```

## Тесты

Window → General → Test Runner → вкладка **EditMode** → Run All.

Тесты лежат в `Assets/QuestToolkit/Tests/EditMode` и проверяют счётчики, единственный вызов `Completed`, игнорирование неизвестных целей и ошибки при неверных данных.

## Структура

```
Assets/QuestToolkit/
├── Runtime/
│   ├── QuestObjective.cs         цель квеста (сериализуемый класс)
│   ├── QuestData.cs              ScriptableObject с описанием квеста
│   ├── QuestProgress.cs          состояние квеста, чистый C#, без зависимостей от сцены
│   ├── QuestLog.cs               запуск квестов и события для остального кода
│   ├── QuestStarter.cs           запускает квесты при старте сцены
│   ├── QuestObjectiveTrigger.cs  триггер-зона
│   └── QuestHud.cs               вывод квестов в TextMeshPro
└── Tests/EditMode/
    └── QuestProgressTests.cs
```

## Требования

- Unity: _впиши версию, на которой ты проверил проект_
- Пакет TextMeshPro (входит в стандартные пакеты Unity)

## Что можно добавить

- Цепочки квестов и условия запуска.
- Сохранение прогресса.
- Playmode-тесты для триггера и HUD.

## Лицензия

MIT, см. файл `LICENSE`.
