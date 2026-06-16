using System;
using System.Collections.Generic;
using MemoryDataEngine.Models;
using MemoryDataEngine.Service;
using MemoryDataEngine.Service.QuerySystem;

namespace MemoryDataEngine
{
    class Program
    {
        static void Main(string[] args)
        {

            //  1 - builder מימוש 
            TableBuilder builder = new TableBuilder();

            builder.createTable("Students");
            builder.AddColumn("ID", DataType.Int);
            builder.AddColumn("FullName", DataType.String);
            builder.AddColumn("City", DataType.String);

            Table myTable = builder.Build();

            // 3- composite מימוש 
            Row row1 = new Row { values = new List<object> { 1, "Tehila", "Jerusalem" } };
            Row row2 = new Row { values = new List<object> { 2, "Etty", "Tel Aviv" } };
            Row row3 = new Row { values = new List<object> { 3, "Yael", "Tel Aviv" } };

            var nameCondition = new SimpleCondition(1, "Yael", "=");

            var cityCondition = new SimpleCondition(2, "Tel Aviv", "=");

            var complexCondition = new AndCondition();
            complexCondition.Add(nameCondition);
            complexCondition.Add(cityCondition);


            Console.WriteLine($"Is row 3 matching? {complexCondition.Evaluate(row3)}"); // true
            Console.WriteLine($"Is row 2 matching? {complexCondition.Evaluate(row2)}"); // false

            // 5 - prototype מימוש 
            Table table2 = myTable.DeepCopy();

            Console.WriteLine($"Table copied successfully: {table2.Name}");

        }
    }
}




