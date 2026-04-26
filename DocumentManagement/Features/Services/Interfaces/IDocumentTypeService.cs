using DocumentManagement.Features.Data.Models;

namespace DocumentManagement.Features.Services.Interfaces;

public interface IDocumentTypeService
{
    Task<IEnumerable<DocumentType>> GetAllDocumentTypesAsync();
    Task<DocumentType?> GetDocumentTypeByIdAsync(int id);
    Task<DocumentType> CreateDocumentTypeAsync(DocumentType documentType);
    Task<DocumentType> UpdateDocumentTypeAsync(DocumentType documentType);
    Task DeleteDocumentTypeAsync(int id);
    Task<bool> DocumentTypeNameExistsAsync(string name, int? excludeId = null);
}
