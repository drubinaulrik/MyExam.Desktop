using System;
using System.Collections.Generic;

namespace MyExam.Desktop.Models.DbSqliteModels;

public partial class Restaurant
{
    public int Id { get; set; }

    public string Name { get; set; }

    public string Owner { get; set; }

    public int Income { get; set; }
}
