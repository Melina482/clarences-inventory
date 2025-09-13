using System;

namespace api.Dto.Category;

public class UpdateCategoryDto
{
  public int CategoryId { get; set; }
  public string? Name { get; set; }
  public string? Description { get; set; }
  public int? NumberOfProducts { get; set; }
}
