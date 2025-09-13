using System;
using api.Dto.Category;
using api.Infrastructure.Model;

namespace api.Infrastructure.Interfaces;

public interface ICategoryRepository
{
  Category? GetCategory(int categoryId);
  IEnumerable<Category> GetAllCategory(CategoryQueryDto category);
  void CreateCategory(CreateCategoryDto category);
  bool UpdateCategory(UpdateCategoryDto category);
  bool DeleteCategory(int categoryId);
}
