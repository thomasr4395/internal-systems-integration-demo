using System;
using System.Collections.Generic;
using System.Text;

namespace IntegrationDemo.Data.Entities;

public class Customer
{
    public int Id { get; set; }  // Internal primary key

    public string ExternalId { get; set; } = null!;  // Unique ID from external system

    public string Name { get; set; } = null!;

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public DateTime CreatedUtc { get; set; }

    public DateTime LastModifiedUtc { get; set; }
    public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
}
