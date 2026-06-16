using MemoryDataEngine.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MemoryDataEngine.Service.DataOperations
{
    public class OperationResult
    {
        public List<Row> Rows { get; }
        public OperationResult(List<Row> rows)
        {
            if (rows != null)
            {
                Rows = rows;
            }
            else
            {
                Rows= new List<Row>();
            }
        }
    }
}