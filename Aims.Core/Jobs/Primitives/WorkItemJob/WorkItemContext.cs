
namespace Aims.Jobs
{
    using System;

    public class WorkItemContext
    {
        private readonly Action<int, string> _progressCallback;

        public WorkItemContext(object data, Action<int, string> progressCallback)
        {
            this.Data = data;
            this._progressCallback = progressCallback;
        }

        public object Data { get; private set; }

        public void ReportProgress(int progress, string message = null)
        {
            this._progressCallback(progress, message);
        }

        public T GetData<T>() where T : class
        {
            return this.Data as T;
        }
    }
}