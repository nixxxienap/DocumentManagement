using DocumentManagement.Features.Data.Models;
using DocumentManagement.Features.Repositories.Interfaces;
using DocumentManagement.Features.Services.Interfaces;

namespace DocumentManagement.Features.Services.Implementations;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
    {
        return await _categoryRepository.GetAllAsync();
    }

    public async Task<Category?> GetCategoryByIdAsync(int id)
    {
        return await _categoryRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<Category>> GetRootCategoriesAsync()
    {
        return await _categoryRepository.GetByParentCategoryIdAsync(null);
    }

    public async Task<IEnumerable<Category>> GetSubCategoriesAsync(int parentCategoryId)
    {
        return await _categoryRepository.GetByParentCategoryIdAsync(parentCategoryId);
    }

    public async Task<Category> CreateCategoryAsync(Category category)
    {
        if (await _categoryRepository.NameExistsAsync(category.Name))
        {
            throw new InvalidOperationException($"Category with name '{category.Name}' already exists.");
        }
        return await _categoryRepository.CreateAsync(category);
    }

    public async Task<Category> UpdateCategoryAsync(Category category)
    {
        if (await _categoryRepository.NameExistsAsync(category.Name, category.Id))
        {
            throw new InvalidOperationException($"Category with name '{category.Name}' already exists.");
        }
        return await _categoryRepository.UpdateAsync(category);
    }

    public async Task DeleteCategoryAsync(int id)
    {
        var subCategories = await _categoryRepository.GetByParentCategoryIdAsync(id);
        if (subCategories.Any())
        {
            throw new InvalidOperationException("Cannot delete category with subcategories. Please delete or reassign subcategories first.");
        }
        await _categoryRepository.DeleteAsync(id);
    }

    public async Task<bool> CategoryNameExistsAsync(string name, int? excludeId = null)
    {
        return await _categoryRepository.NameExistsAsync(name, excludeId);
    }
}
