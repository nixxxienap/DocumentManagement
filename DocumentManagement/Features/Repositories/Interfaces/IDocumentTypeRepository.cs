using DocumentManagement.Features.Data.Models;

namespace DocumentManagement.Features.Repositories.Interfaces;

public interface IDocumentTypeRepository
{
    Task<IEnumerable<DocumentType>> GetAllAsync();
    Task<DocumentType?> GetByIdAsync(int id);
    Task<DocumentType> CreateAsync(DocumentType documentType);
    Task<DocumentType> UpdateAsync(DocumentType documentType);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
    Task<bool> NameExistsAsync(string name, int? excludeId = null);
}
