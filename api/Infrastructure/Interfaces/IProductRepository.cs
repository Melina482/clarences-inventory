using System;
using api.Dto.Products;
using api.Infrastructure.Model;

namespace api.Infrastructure.Interfaces;

public interface IProductRepository
{
  Product? GetProduct(int productId);
  IEnumerable<Product> GetAllProducts(ProductQueryDto prod);
  void CreateProduct(CreateProductDto product);
  bool UpdateProduct(UpdateProductDto product);
  bool DeleteProduct(int productId);
}
