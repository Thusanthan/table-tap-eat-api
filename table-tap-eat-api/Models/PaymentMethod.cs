using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace table_tap_eat_api.Models;

public partial class PaymentMethod
{
    public int PaymentMethodId { get; set; }

    public string MethodName { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
