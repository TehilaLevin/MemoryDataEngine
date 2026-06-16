using MemoryDataEngine.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MemoryDataEngine.Service.DataOperations
{
    public abstract class DatabaseOperation
    {
        public static event Action<string>? OnOperationLog;
        protected abstract bool Validate(Database db);
        protected abstract OperationResult PerformAction(Database db);

        public OperationResult Execute(Database db)
        {
            string opName = this.GetType().Name;
            OnOperationLog?.Invoke($"Starting operation: {opName}");

            if (!Validate(db))
            {
                OnOperationLog?.Invoke($"Validation failed for: {opName}");
                return new OperationResult(new List<Row>());
            }
            OperationResult result = PerformAction(db);

            OnOperationLog?.Invoke($"Operation {opName} completed. Affected rows: {result.Rows.Count}");
            return result;
        }
    }
}
