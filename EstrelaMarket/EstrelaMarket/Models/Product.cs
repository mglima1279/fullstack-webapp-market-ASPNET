using System;
using System.Collections.Generic;

namespace EstrelaMarket.Models;

public partial class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public DateOnly LastRestockedAt { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);

    public bool IsActive { get; set; } = true;

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
