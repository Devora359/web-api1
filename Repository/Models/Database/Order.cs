using System;
using System.Collections.Generic;

namespace MyWebApi.Models.Database;

public partial class Order
{
    public int OrderId { get; set; }

    public string? OrderDate { get; set; }

    public string? OrderSum { get; set; }

    public int? UserId { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual User? User { get; set; }
}
