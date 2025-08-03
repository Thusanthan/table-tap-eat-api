using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace table_tap_eat_api.Models;

public partial class Category
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
}
