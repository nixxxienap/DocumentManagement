using DocumentManagement.Features.Data.Models;
using DocumentManagement.Features.Repositories.Interfaces;
using DocumentManagement.Features.Services.Interfaces;

namespace DocumentManagement.Features.Services.Implementations;

public class DocumentTypeService : IDocumentTypeService
{
    private readonly IDocumentTypeRepository _documentTypeRepository;

    public DocumentTypeService(IDocumentTypeRepository documentTypeRepository)
    {
        _documentTypeRepository = documentTypeRepository;
    }

    public async Task<IEnumerable<DocumentType>> GetAllDocumentTypesAsync()
    {
        return await _documentTypeRepository.GetAllAsync();
    }

    public async Task<DocumentType?> GetDocumentTypeByIdAsync(int id)
    {
        return await _documentTypeRepository.GetByIdAsync(id);
    }

    public async Task<DocumentType> CreateDocumentTypeAsync(DocumentType documentType)
    {
        if (await _documentTypeRepository.NameExistsAsync(documentType.Name))
        {
            throw new InvalidOperationException($"Document type with name '{documentType.Name}' already exists.");
        }
        return await _documentTypeRepository.CreateAsync(documentType);
    }

    public async Task<DocumentType> UpdateDocumentTypeAsync(DocumentType documentType)
    {
        if (await _documentTypeRepository.NameExistsAsync(documentType.Name, documentType.Id))
        {
            throw new InvalidOperationException($"Document type with name '{documentType.Name}' already exists.");
        }
        return await _documentTypeRepository.UpdateAsync(documentType);
    }

    public async Task DeleteDocumentTypeAsync(int id)
    {
        var documentType = await _documentTypeRepository.GetByIdAsync(id);
        if (documentType != null && documentType.Documents != null && documentType.Documents.Any())
        {
            throw new InvalidOperationException("Cannot delete document type with existing documents. Please reassign or delete documents first.");
        }
        await _documentTypeRepository.DeleteAsync(id);
    }

    public async Task<bool> DocumentTypeNameExistsAsync(string name, int? excludeId = null)
    {
        return await _documentTypeRepository.NameExistsAsync(name, excludeId);
    }
}
