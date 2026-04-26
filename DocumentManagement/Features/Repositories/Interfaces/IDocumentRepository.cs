using DocumentManagement.Features.Data.Models;

namespace DocumentManagement.Features.Repositories.Interfaces;

public interface IDocumentRepository
{
    Task<IEnumerable<Document>> GetAllAsync();
    Task<IEnumerable<Document>> GetByUserIdAsync(int userId);
    Task<Document?> GetByIdAsync(int id);
    Task<IEnumerable<Document>> GetByCategoryIdAsync(int categoryId);
    Task<IEnumerable<Document>> GetByDocumentTypeIdAsync(int documentTypeId);
    Task<Document> CreateAsync(Document document);
    Task<Document> UpdateAsync(Document document);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
