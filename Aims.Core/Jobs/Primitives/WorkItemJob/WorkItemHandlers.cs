
using Aims.Core;

namespace Aims.Jobs
{
    using System;
    using System.Collections.Concurrent;
    using System.Threading.Tasks;

    public class WorkItemHandlers
    {
        private readonly ConcurrentDictionary<Type, Lazy<IWorkItemHandler>> _handlers;

        public WorkItemHandlers()
        {
            this._handlers = new ConcurrentDictionary<Type, Lazy<IWorkItemHandler>>();
        }

        public void Register<TWorkItem, THandler>() where TWorkItem : class where THandler : IWorkItemHandler
        {
            this._handlers.TryAdd(typeof(TWorkItem), new Lazy<IWorkItemHandler>(() => ServiceProvider.Current.GetService(typeof(THandler)) as IWorkItemHandler));
        }

        public void Register<T>(IWorkItemHandler handler)
        {
            this._handlers.TryAdd(typeof(T), new Lazy<IWorkItemHandler>(() => handler));
        }

        public void Register<T>(Func<WorkItemContext, Task> handler) where T : class
        {
            this._handlers.TryAdd(typeof(T), new Lazy<IWorkItemHandler>(() => new DelegateWorkItemHandler(handler)));
        }

        public void Register<T>(Func<WorkItemContext> handler) where T : class
        {
            this.Register<T>(
                ctx =>
                    {
                        handler();
                        return TaskHelper.Completed();
                    });
        }

        public IWorkItemHandler GetHandler(Type jobDataType)
        {
            Lazy<IWorkItemHandler> handler;
            if (!this._handlers.TryGetValue(jobDataType, out handler))
            {
                return null;
            }

            return handler.Value;
        }
    }

    public interface IWorkItemHandler
    {
        Task HandleItem(WorkItemContext context);
    }

    public class DelegateWorkItemHandler : IWorkItemHandler
    {
        private readonly Func<WorkItemContext, Task> _handler;

        public DelegateWorkItemHandler(Func<WorkItemContext, Task> handler)
        {
            this._handler = handler;
        }

        public Task HandleItem(WorkItemContext context)
        {
            if (this._handler == null)
            {
                return TaskHelper.Completed();
            }

            return this._handler(context);
        }
    }
}