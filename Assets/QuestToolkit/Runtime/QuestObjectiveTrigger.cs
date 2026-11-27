using UnityEngine;

namespace QuestToolkit
{
    /// <summary>
    /// Reports progress to the QuestLog when the player enters this trigger zone.
    /// Add a Collider with "Is Trigger" enabled to the same object.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public sealed class QuestObjectiveTrigger : MonoBehaviour
    {
        [SerializeField] private QuestLog questLog;
        [SerializeField] private string objectiveId;
        [SerializeField, Min(1)] private int amount = 1;
        [SerializeField] private string requiredTag = "Player";
        [SerializeField] private bool triggerOnce = true;

        private bool _used;

        private void OnTriggerEnter(Collider other)
        {
            if (triggerOnce && _used)
                return;
            if (!other.CompareTag(requiredTag))
                return;

            if (questLog == null)
            {
                Debug.LogError("QuestObjectiveTrigger: assign a QuestLog in the Inspector.", this);
                return;
            }

            _used = true;
            questLog.ReportProgress(objectiveId, amount);
        }
    }
}
