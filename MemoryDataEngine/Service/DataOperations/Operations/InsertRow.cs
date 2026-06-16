using MemoryDataEngine.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MemoryDataEngine.Service.DataOperations
{
    public class InsertRow : DatabaseOperation
    {
        private string tableName;
        private Row rowToInsert;

        public InsertRow(string tableName, Row row)
        {
            this.tableName = tableName;
            this.rowToInsert = row;
        }
        protected override bool Validate(Database db)
        {
            if (db == null || db.GetTable(tableName) == null)
            {
                return false;
            }
            return true;
        }

        protected override OperationResult PerformAction(Database db)
        {
            Table table = db.GetTable(tableName)!;
            table.Rows.Add(rowToInsert);
            return new OperationResult(new List<Row> { rowToInsert });
        }
    }
}
