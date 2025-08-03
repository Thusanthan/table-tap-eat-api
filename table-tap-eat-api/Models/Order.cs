using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace table_tap_eat_api.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public int TableId { get; set; }

    public DateTime? OrderTime { get; set; }

    public decimal? ServiceFee { get; set; }

    public decimal? TotalAmount { get; set; }

    public string? Status { get; set; }

    public int? PaymentMethodId { get; set; }

    [JsonIgnore]
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    [JsonIgnore]
    public virtual PaymentMethod? PaymentMethod { get; set; }

    [JsonIgnore]
    public virtual Table Table { get; set; } = null!;
}
