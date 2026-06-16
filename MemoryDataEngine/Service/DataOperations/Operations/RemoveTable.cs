using MemoryDataEngine.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MemoryDataEngine.Service.DataOperations.Operations
{
    public class RemoveTable : DatabaseOperation
    {
        private string tableName;

        public RemoveTable(string tableName)
        {
            this.tableName = tableName;
        }
        protected override bool Validate(Database db)
        {
            if (db == null || db.GetTable(tableName) == null || string.IsNullOrEmpty(tableName))
            {
                return false;
            }
            return true;
        }

        protected override OperationResult PerformAction(Database db)
        {
            db.RemoveTable(tableName);
            return new OperationResult(new List<Row>());
        }
    }
}
