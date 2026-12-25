using System;
using System.Collections.Generic;

namespace EstrelaMarket.Models;

public partial class Order
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int AuthorizedById { get; set; }

    public decimal TotalAmount { get; set; }

    public virtual User? AuthorizingUser { get; set; } = null!;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
