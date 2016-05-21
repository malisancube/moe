using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aims.Core
{
    public interface ILogger
    {
        void Info(string message);

        void LogError(string message);

        void LogException(Exception exception);
    }


}
