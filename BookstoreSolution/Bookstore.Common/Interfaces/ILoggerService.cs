using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bookstore.Common.Interfaces
{
    /// <summary>
    /// Simple logging interface for writing log messages (Info/Error).
    /// Can be implemented by FileLogger, ConsoleLogger, etc.
    /// </summary>
    public interface ILoggerService
    {
        void LogInfo(string message);
        void LogError(string message, Exception ex);
    }
}
