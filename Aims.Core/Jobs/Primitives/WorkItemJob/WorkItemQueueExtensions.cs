namespace Aims.Jobs
{
    #region References

    using System;
    using Queues;
    using Serializer;

    #endregion

    public static class WorkItemQueueExtensions
    {
        public static string Enqueue<T>(this IQueue<WorkItemData> queue, T workItemData,
            bool includeProgressReporting = false)
        {
            var id = Guid.NewGuid().ToString("N");
            var json = queue.Serializer.SerializeToString(workItemData);
            queue.Enqueue(new WorkItemData
            {
                Data = json,
                WorkItemId = id,
                Type = typeof (T).AssemblyQualifiedName,
                SendProgressReports = includeProgressReporting
            });

            return id;
        }
    }
}