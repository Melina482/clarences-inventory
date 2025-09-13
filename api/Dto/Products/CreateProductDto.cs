using System;
using System.ComponentModel.DataAnnotations;

namespace api.Dto.Products;

public class CreateProductDto
{
  [Required, MaxLength(50, ErrorMessage = "Name must not exceed 50 characters.")]
  public string Name { get; set; } = string.Empty;
  [Required, MaxLength(100, ErrorMessage = "Description must not exceed 100 characters.")]
  public string Description { get; set;} = string.Empty;
  [Range(0.001, 1000)]
  public float Price { get; set; }
  [Required]
  public int Quantity { get; set; }
  [Required]
  public string Image { get; set; }  = string.Empty;
  [Required]
  public string CreatedBy { get; set; } = string.Empty;
  [Required]
  public int CategoryId { get; set; }
}
