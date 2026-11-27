using System;
using System.Collections.Generic;
using NUnit.Framework;

namespace QuestToolkit.Tests
{
    public sealed class QuestProgressTests
    {
        private static List<QuestObjective> CreateObjectives()
        {
            return new List<QuestObjective>
            {
                new QuestObjective("coins", "Collect coins", 3),
                new QuestObjective("door", "Open the door", 1)
            };
        }

        [Test]
        public void Report_IncreasesCount()
        {
            QuestProgress progress = new("q1", CreateObjectives());

            bool changed = progress.Report("coins");

            Assert.IsTrue(changed);
            Assert.AreEqual(1, progress.GetCount("coins"));
        }

        [Test]
        public void Report_DoesNotExceedRequiredCount()
        {
            QuestProgress progress = new("q1", CreateObjectives());

            progress.Report("coins", 10);

            Assert.AreEqual(3, progress.GetCount("coins"));
            Assert.IsFalse(progress.Report("coins"));
        }

        [Test]
        public void Report_IgnoresUnknownObjective()
        {
            QuestProgress progress = new("q1", CreateObjectives());

            Assert.IsFalse(progress.Report("unknown"));
        }

        [Test]
        public void Report_IgnoresNonPositiveAmount()
        {
            QuestProgress progress = new("q1", CreateObjectives());

            Assert.IsFalse(progress.Report("coins", 0));
            Assert.IsFalse(progress.Report("coins", -2));
            Assert.AreEqual(0, progress.GetCount("coins"));
        }

        [Test]
        public void Completed_RaisedOnceWhenAllObjectivesAreDone()
        {
            QuestProgress progress = new("q1", CreateObjectives());
            int completedCount = 0;
            progress.Completed += () => completedCount++;

            progress.Report("coins", 3);
            Assert.IsFalse(progress.IsCompleted);

            progress.Report("door");
            progress.Report("door");

            Assert.IsTrue(progress.IsCompleted);
            Assert.AreEqual(1, completedCount);
        }

        [Test]
        public void ObjectiveChanged_ReportsCurrentAndRequired()
        {
            QuestProgress progress = new("q1", CreateObjectives());
            string lastId = null;
            int lastCurrent = -1;
            int lastRequired = -1;
            progress.ObjectiveChanged += (id, current, required) =>
            {
                lastId = id;
                lastCurrent = current;
                lastRequired = required;
            };

            progress.Report("coins", 2);

            Assert.AreEqual("coins", lastId);
            Assert.AreEqual(2, lastCurrent);
            Assert.AreEqual(3, lastRequired);
        }

        [Test]
        public void Constructor_ThrowsOnDuplicateObjectiveIds()
        {
            List<QuestObjective> objectives = new()
            {
                new QuestObjective("coins", "A", 1),
                new QuestObjective("coins", "B", 1)
            };

            Assert.Throws<ArgumentException>(() => new QuestProgress("q1", objectives));
        }

        [Test]
        public void Constructor_ThrowsOnEmptyQuestId()
        {
            Assert.Throws<ArgumentException>(() => new QuestProgress("", CreateObjectives()));
        }

        [Test]
        public void Constructor_ThrowsWhenThereAreNoObjectives()
        {
            Assert.Throws<ArgumentException>(() => new QuestProgress("q1", new List<QuestObjective>()));
        }
    }
}
