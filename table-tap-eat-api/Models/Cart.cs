using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace table_tap_eat_api.Models;

public partial class Cart
{
    public int CartId { get; set; }

    public int TableId { get; set; }

    public int MenuItemId { get; set; }

    public int Quantity { get; set; }

    public DateTime? CreatedAt { get; set; }

    [JsonIgnore]
    public virtual MenuItem MenuItem { get; set; } = null!;

    [JsonIgnore]
    public virtual Table Table { get; set; } = null!;
}
