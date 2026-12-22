using System.ComponentModel.DataAnnotations;

public class SalesOrderItemEditViewModel
{
    public int Id { get; set; }

    [Required]
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public decimal SellingPrice { get; set; }

    [Required]
    [Range(typeof(decimal), "0.001", "9999999999999999")]
    public decimal Quantity { get; set; }

    [Range(typeof(decimal), "0", "9999999999999999")]
    public decimal Discount { get; set; }
}