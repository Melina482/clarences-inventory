using System;

namespace api.Dto.Products;

public class ProductQueryDto
{
  public string? Price { get; set; }
  public string? Quantity { get; set; }
  public bool IsDecending { get; set; } = false;
  public int PageNum { get; set; } = 1;
  public int TakeRecords { get; set; } = 10;
}
