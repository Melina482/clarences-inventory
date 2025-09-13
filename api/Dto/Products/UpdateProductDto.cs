using System;
using System.ComponentModel.DataAnnotations;

namespace api.Dto.Products;

public class UpdateProductDto
{
  [Required]
  public int ProductId { get; set; }
  public string? Name { get; set; }
  public string? Description { get; set;}
  [Range(0.001, 1000)]
  public float? Price { get; set; }
  public int? Quantity { get; set; }
  public string? Image { get; set; }
  public int? CategoryId { get; set; }
}
