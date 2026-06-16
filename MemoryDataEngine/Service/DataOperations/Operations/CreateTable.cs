using MemoryDataEngine.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MemoryDataEngine.Service.DataOperations.Operations
{
    public class CreateTable : DatabaseOperation
    {
        private string tableName;
        private Schema tableSchema;
        public CreateTable(string tableName, Schema schema)
        {
            this.tableName = tableName;
            this.tableSchema = schema;
        }
        protected override bool Validate(Database db)
        {
            if (db == null)
            {
                return false;
            }
            if (db.GetTable(tableName) != null)
            {
                return false;
            }
            if (tableSchema == null)
            {
                return false;
            }
            return true;

        }
        protected override OperationResult PerformAction(Database db)
        {
            Table newTable = new Table(tableName, tableSchema);

            db.AddTable(newTable);

            return new OperationResult(new List<Row>());
        }
    }
}
