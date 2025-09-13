using System;

namespace api.Dto.Category;

public class CategoryQueryDto
{
  public string? NumberOfProducts { get; set; }
  public bool IsDecending { get; set; } = false;
  public int PageNum { get; set; } = 1;
  public int TakeRecords { get; set; } = 10;
}
