
using CMaps.Data;
using Microsoft.EntityFrameworkCore;

using var ctx = new CMapsContext();

ctx.Database.EnsureDeleted();
ctx.Database.EnsureCreated();

var connection = ctx.Database.GetDbConnection();
connection.Open();

Console.WriteLine("_____________________________________SQLite Test________________________________________________________");


foreach (var table in new[] { "Zones", "Llocs" })
{
    using var command = connection.CreateCommand();
    command.CommandText = $"PRAGMA table_info('{table}')";

    using var reader = command.ExecuteReader();

    while (reader.Read())
    {
        string column = reader.GetString(1);
        string type = reader.GetString(2);

        if (column == "Tipus" || column == "Estat")
            Console.WriteLine($"{table}.{column}: {type}");
    }
}


using (var command = connection.CreateCommand())
{
    command.CommandText = "SELECT name, tbl_name, sql FROM sqlite_master WHERE type = 'index' AND sql IS NOT NULL; ";

    using var reader = command.ExecuteReader();

    Console.WriteLine("____________________________________");

    while (reader.Read())
    {
        Console.WriteLine($"{reader.GetString(1)}: {reader.GetString(0)}");
        Console.WriteLine(reader.GetString(2));
    }
}

connection.Close();

Console.WriteLine("_____________________________________SQLite Test Completed ________________________________________________________");
Console.ReadLine();
