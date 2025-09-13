using System;
using api.Dto.Category;
using api.Infrastructure.Interfaces;
using api.Infrastructure.Model;

namespace api.Infrastructure.Repository;

public class CategoryRepository : ICategoryRepository
{
  private readonly ClarenceDbContext _db;

  public CategoryRepository(ClarenceDbContext db)
  {
    _db = db;
  }

  public Category? GetCategory(int categoryId) 
  {
    return _db.Category
      .FirstOrDefault(x => x.Id == categoryId);
  }

  public IEnumerable<Category> GetAllCategory(CategoryQueryDto category) 
  {
    return _db.Category
      .ToList();
  }

  public void CreateCategory(CreateCategoryDto product) 
  {
    Category newCategory = new()
    {
      Name = product.Name,
      Description = product.Description,
      NumberOfProducts = product.NumberOfProducts,
      CreatedBy = product.CreatedBy
    };

    _db.Add(newCategory);
    _db.SaveChanges();
  }

  public bool UpdateCategory(UpdateCategoryDto category) 
  {
    var currentCategory = GetCategory(category.CategoryId);

    if(currentCategory == null) return false;

    if(!string.IsNullOrWhiteSpace(category.Name)) currentCategory.Name = category.Name;
    if(!string.IsNullOrWhiteSpace(category.Description)) currentCategory.Description = category.Description;
    
    if(category.NumberOfProducts.HasValue) currentCategory.NumberOfProducts = category.NumberOfProducts.Value;

    return true;
  }
  
  public bool DeleteCategory(int categoryId)
  {
    var categ = GetCategory(categoryId);

    if(categ == null) 
    {
      return false;
    }

    _db.Remove(categ);
    _db.SaveChanges();

    return true;
  }

}
