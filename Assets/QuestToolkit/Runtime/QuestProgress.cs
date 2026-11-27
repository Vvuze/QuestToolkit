using System;
using System.Collections.Generic;

namespace QuestToolkit
{
    /// <summary>
    /// Runtime state of one quest. Plain C# class with no Unity dependencies
    /// in its logic, so it can be covered by fast EditMode unit tests.
    /// </summary>
    public sealed class QuestProgress
    {
        private readonly Dictionary<string, int> _required = new();
        private readonly Dictionary<string, int> _current = new();

        public QuestProgress(string questId, IReadOnlyList<QuestObjective> objectives)
        {
            if (string.IsNullOrEmpty(questId))
                throw new ArgumentException("Quest id must not be empty.", nameof(questId));
            if (objectives == null)
                throw new ArgumentNullException(nameof(objectives));
            if (objectives.Count == 0)
                throw new ArgumentException("A quest needs at least one objective.", nameof(objectives));

            QuestId = questId;

            for (int i = 0; i < objectives.Count; i++)
            {
                QuestObjective objective = objectives[i];
                if (objective == null || string.IsNullOrEmpty(objective.Id))
                    throw new ArgumentException($"Objective #{i} has no id.", nameof(objectives));
                if (objective.RequiredCount < 1)
                    throw new ArgumentException($"Objective '{objective.Id}' must require at least 1.", nameof(objectives));

                // Dictionary.Add throws ArgumentException on a duplicate id.
                _required.Add(objective.Id, objective.RequiredCount);
                _current.Add(objective.Id, 0);
            }
        }

        public string QuestId { get; }
        public bool IsCompleted { get; private set; }

        /// <summary>Arguments: objective id, current count, required count.</summary>
        public event Action<string, int, int> ObjectiveChanged;

        /// <summary>Raised exactly once, when the last objective is finished.</summary>
        public event Action Completed;

        public int GetCount(string objectiveId)
        {
            return _current.TryGetValue(objectiveId, out int count) ? count : 0;
        }

        /// <summary>
        /// Adds progress to an objective. Returns true if anything changed.
        /// Unknown ids, finished objectives and non-positive amounts are ignored.
        /// </summary>
        public bool Report(string objectiveId, int amount = 1)
        {
            if (IsCompleted || amount <= 0 || objectiveId == null)
                return false;
            if (!_required.TryGetValue(objectiveId, out int required))
                return false;

            int current = _current[objectiveId];
            if (current >= required)
                return false;

            current = Math.Min(required, current + amount);
            _current[objectiveId] = current;
            ObjectiveChanged?.Invoke(objectiveId, current, required);

            if (AreAllObjectivesDone())
            {
                IsCompleted = true;
                Completed?.Invoke();
            }

            return true;
        }

        private bool AreAllObjectivesDone()
        {
            foreach (KeyValuePair<string, int> pair in _required)
            {
                if (_current[pair.Key] < pair.Value)
                    return false;
            }

            return true;
        }
    }
}
