
namespace Aims.Jobs
{
    using System;
    using System.Threading.Tasks;

    using Aims.Messaging;
    using Aims.Queues;
    using Aims.Serializer;

    public class WorkItemJob : QueueProcessorJobBase<WorkItemData>
    {
        protected readonly IMessageBus _messageBus;

        protected readonly WorkItemHandlers _handlers;

        public WorkItemJob(IQueue<WorkItemData> queue, IMessageBus messageBus, WorkItemHandlers handlers)
            : base(queue)
        {
            this._messageBus = messageBus;
            this._handlers = handlers;
        }

        protected override async Task<JobResult> ProcessQueueItem(QueueEntry<WorkItemData> queueEntry)
        {
            Type workItemDataType = Type.GetType(queueEntry.Value.Type);
            if (workItemDataType == null)
            {
                return JobResult.FailedWithMessage("Could not resolve work item data type.");
            }

            object workItemData;
            try
            {
                workItemData = this._queue.Serializer.Deserialize(queueEntry.Value.Data, workItemDataType);
            }
            catch (Exception ex)
            {
                return JobResult.FromException(ex, "Failed to parse work item data.");
            }

            IWorkItemHandler handler = this._handlers.GetHandler(workItemDataType);
            if (handler == null)
            {
                return JobResult.FailedWithMessage("Handler for type {0} not registered.", workItemDataType.Name);
            }

            var progressCallback =
                new Action<int, string>(
                    (progress, message) => this._messageBus.Publish(new WorkItemStatus { WorkItemId = queueEntry.Value.WorkItemId, Progress = progress, Message = message, Type = queueEntry.Value.Type }));

            if (queueEntry.Value.SendProgressReports)
            {
                this._messageBus.Publish(new WorkItemStatus { WorkItemId = queueEntry.Value.WorkItemId, Progress = 0, Type = queueEntry.Value.Type });
            }

            try
            {
                await handler.HandleItem(new WorkItemContext(workItemData, progressCallback));
            }
            catch (Exception ex)
            {
                return JobResult.FromException(ex, "Error in handler {0}.", workItemDataType.Name);
            }

            queueEntry.Complete();
            if (queueEntry.Value.SendProgressReports)
            {
                this._messageBus.Publish(new WorkItemStatus { WorkItemId = queueEntry.Value.WorkItemId, Progress = 100, Type = queueEntry.Value.Type });
            }

            return JobResult.Success;
        }
    }
}