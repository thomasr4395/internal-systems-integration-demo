using System;
using System.Collections.Generic;
using System.Text;

namespace IntegrationDemo.Data.Entities;

public class Invoice
{
    public int Id { get; set; }  // Internal primary key

    public string ExternalId { get; set; } = null!;  // Unique ID from external system

    // Relationship
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;

    // Invoice fields
    public DateTime InvoiceDate { get; set; }

    public decimal TotalAmount { get; set; }

    public string Status { get; set; } = null!;

    public DateTime CreatedUtc { get; set; }

    public DateTime LastModifiedUtc { get; set; }
}
