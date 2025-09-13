using System;
using System.ComponentModel.DataAnnotations;

namespace api.Dto.Category;

public class CreateCategoryDto
{
  [Required, MaxLength(50)]
  public string Name { get; set; } = string.Empty;
  [Required, MaxLength(100)]
  public string Description { get; set; } = string.Empty;
  [Required]
  public int NumberOfProducts { get; set; }
  [Required]
  public string CreatedBy { get; set; } = string.Empty;
}
