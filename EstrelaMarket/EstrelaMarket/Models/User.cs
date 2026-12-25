using System;
using System.Collections.Generic;

namespace EstrelaMarket.Models;

public partial class User
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Login { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public bool IsActive { get; set; } = true;

    public bool IsAdmin { get; set; } = false;

    public bool IsOwner { get; set; } = false;

    public DateOnly CreatedAt { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);

    public DateOnly UpdatedAt { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
