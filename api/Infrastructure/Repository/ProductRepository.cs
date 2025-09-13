using System;
using System.Security.Cryptography.X509Certificates;
using api.Dto.Products;
using api.Infrastructure.Interfaces;
using api.Infrastructure.Model;
using Microsoft.EntityFrameworkCore;

namespace api.Infrastructure.Repository;

public class ProductRepository : IProductRepository
{
  private readonly ClarenceDbContext _db;

  public ProductRepository(ClarenceDbContext db)
  {
    this._db = db;
  } 
  
  public Product? GetProduct(int productId) 
  {
    return _db.Products
      .Include(e => e.Category)
      .FirstOrDefault(x => x.Id == productId);
  }

  public IEnumerable<Product> GetAllProducts(ProductQueryDto query) 
  {
    var allProducts = _db.Products.Include(p => p.Category).AsQueryable();

    // if(string.IsNullOrEmpty(query.Description))
    // {
    //   allProducts.Where(p => p.Description)
    // }

    return allProducts.ToList();
  }

  public void CreateProduct(CreateProductDto product) 
  {
    Product newProduct = new()
    {
      Name = product.Name,
      Description = product.Description,
      Price = product.Price,
      Quantity = product.Quantity,
      Image = product.Image,
      CreatedBy = product.CreatedBy,
      CategoryId = product.CategoryId
    };

    _db.Add(newProduct);
    _db.SaveChanges();
  }

  public bool UpdateProduct(UpdateProductDto product) 
  {
    var currentProduct = GetProduct(product.ProductId);

    if(currentProduct == null) return false;

    if(!string.IsNullOrWhiteSpace(product.Name)) currentProduct.Name = product.Name;
    if(!string.IsNullOrWhiteSpace(product.Image)) currentProduct.Image = product.Image; 
    if(!string.IsNullOrWhiteSpace(product.Description)) currentProduct.Description = product.Description;
    
    if(product.Price.HasValue) currentProduct.Price = product.Price.Value;
    if(product.Quantity.HasValue) currentProduct.Quantity = product.Quantity.Value;
    if(product.CategoryId.HasValue) currentProduct.CategoryId = product.CategoryId.Value;

    return true;
  }
  
  public bool DeleteProduct(int productId)
  {
    var prod = GetProduct(productId);

    if(prod == null) 
    {
      return false;
    }

    _db.Remove(prod);
    _db.SaveChanges();

    return true;
  }
}
