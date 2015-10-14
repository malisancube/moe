
namespace Aims.Jobs
{
    using System;
    using System.Diagnostics;
    using System.Threading;
    using System.Threading.Tasks;

    using Aims.Utility;

    using NLog;
    using NLog.Fluent;

    public abstract class JobBase : IDisposable
    {
        protected virtual IDisposable GetJobLock()
        {
            return Disposable.Empty;
        }

        public Task<JobResult> RunAsync(CancellationToken cancellationToken = default(CancellationToken))
        {
            try
            {
                IDisposable lockValue = this.GetJobLock();
                if (lockValue == null)
                {
                    Log.Info().Message("Unable to acquire job lock").Write();
                    return Task.FromResult(JobResult.FailedWithMessage("Unable to acquire job lock."));
                }

                using (lockValue) return this.TryRunAsync(cancellationToken);
            }
            catch (TimeoutException)
            {
                return Task.FromResult(JobResult.FailedWithMessage("Timeout attempting to acquire lock."));
            }
        }

        private Task<JobResult> TryRunAsync(CancellationToken token)
        {
            try
            {
                return this.RunInternalAsync(token);
            }
            catch (Exception ex)
            {
                Log.Error().Exception(ex).Message("Job raised and exception: {0}", ex.Message).Write();
                return Task.FromResult(JobResult.FromException(ex));
            }
        }

        protected abstract Task<JobResult> RunInternalAsync(CancellationToken token);

        public JobResult Run(CancellationToken token = default(CancellationToken))
        {
            return this.RunAsync(token).Result;
        }

        public async Task RunContinuousAsync(TimeSpan? interval = null, int iterationLimit = -1, CancellationToken cancellationToken = default(CancellationToken))
        {
            GlobalDiagnosticsContext.Set("job", GetType().FullName);
            int iterations = 0;
            while (!cancellationToken.IsCancellationRequested && (iterationLimit < 0 || iterations < iterationLimit))
            {
                Log.Info().Message("Job \"{0}\" starting...", GetType().Name).Write();
                JobResult result = await this.RunAsync(cancellationToken);
                if (result != null)
                {
                    if (!result.IsSuccess)
                        Log.Error().Message("Job \"{0}\" failed: {1}", GetType().Name, result.Message).Exception(result.Error).Write();
                    else if (!String.IsNullOrEmpty(result.Message))
                        Log.Info().Message("Job \"{0}\" succeeded: {1}", GetType().Name, result.Message).Write();
                    else
                        Log.Info().Message("Job \"{0}\" succeeded", GetType().Name).Write();
                }
                else
                {
                    Log.Info().Message("Null job result for \"{0}\".", this.GetType().Name);
                }

                iterations++;
                if (interval.HasValue && interval.Value > TimeSpan.Zero)
                {
                    await Task.Delay(interval.Value, cancellationToken);
                }
            }
        }

        public void RunContinuous(TimeSpan? delay = null, int iterationLimit = -1, CancellationToken token = default(CancellationToken))
        {
            this.RunContinuousAsync(delay, iterationLimit, token).Wait(token);
        }

        public virtual void Dispose()
        {
        }
    }
}