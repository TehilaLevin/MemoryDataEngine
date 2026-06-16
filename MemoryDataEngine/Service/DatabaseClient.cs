using MemoryDataEngine.Models;
using MemoryDataEngine.Service.DataOperations;
using MemoryDataEngine.Service.DataOperations.Operations;
using System;
using System.Collections.Generic;
using System.Text;
using MemoryDataEngine.Service.QuerySystem;

namespace MemoryDataEngine.Service
{
    public class DatabaseClient
    {
        private readonly Database db;
        public DatabaseClient(Database db)
        {
            this.db = db;
        }
        public OperationResult CreateTable(string tableName, Schema tableSchema)
        {
            var operation = new CreateTable(tableName, tableSchema);
            return operation.Execute(this.db);
        }
        public OperationResult DeleteRows(string tableName, ICondition condition)
        {
            var operation = new DeleteRows(tableName, condition);
            return operation.Execute(this.db);
        }
        public OperationResult InsertRow(string tableName, Row rowToInsert)
        {
            var operation = new InsertRow(tableName, rowToInsert);
            return operation.Execute(this.db);
        }
        public OperationResult QueryRows(string tableName, ICondition condition)
        {
            var operation = new QueryRows(tableName, condition);
            return operation.Execute(this.db);
        }
        public OperationResult RemoveTable(string tableName)
        {
            var operation = new RemoveTable(tableName);
            return operation.Execute(this.db);
        }
        public OperationResult UpdateRows(string tableName, ICondition condition, Dictionary<string, object> newValues)
        {
            var operation = new UpdateRows(tableName, condition, newValues);
            return operation.Execute(this.db);
        }
    }
}
