using DocumentManagement.Features.Data.Models;
using DocumentManagement.Features.Repositories.Interfaces;
using DocumentManagement.Features.Services.Interfaces;
using Microsoft.AspNetCore.Components.Forms;

namespace DocumentManagement.Features.Services.Implementations;

public class DocumentService : IDocumentService
{
    private readonly IDocumentRepository _documentRepository;
    private readonly string _uploadPath;

    public DocumentService(IDocumentRepository documentRepository)
    {
        _documentRepository = documentRepository;
        _uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
        
        if (!Directory.Exists(_uploadPath))
        {
            Directory.CreateDirectory(_uploadPath);
        }
    }

    public async Task<IEnumerable<Document>> GetAllDocumentsAsync()
    {
        return await _documentRepository.GetAllAsync();
    }

    public async Task<IEnumerable<Document>> GetUserDocumentsAsync(int userId)
    {
        return await _documentRepository.GetByUserIdAsync(userId);
    }

    public async Task<Document?> GetDocumentByIdAsync(int id)
    {
        return await _documentRepository.GetByIdAsync(id);
    }

    public async Task<Document> CreateDocumentAsync(Document document, string filePath)
    {
        document.FilePath = filePath;
        return await _documentRepository.CreateAsync(document);
    }

    public async Task<Document> UpdateDocumentAsync(Document document)
    {
        return await _documentRepository.UpdateAsync(document);
    }

    public async Task DeleteDocumentAsync(int id)
    {
        var document = await _documentRepository.GetByIdAsync(id);
        if (document != null)
        {
            // Delete physical file
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", document.FilePath.TrimStart('/'));
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
            
            await _documentRepository.DeleteAsync(id);
        }
    }

    public async Task<string> UploadFileAsync(IBrowserFile file)
    {
        var fileName = $"{Guid.NewGuid()}_{file.Name}";
        var filePath = Path.Combine(_uploadPath, fileName);
        
        await using var fileStream = new FileStream(filePath, FileMode.Create);
        await file.OpenReadStream(maxAllowedSize: 100 * 1024 * 1024).CopyToAsync(fileStream);
        
        return $"/uploads/{fileName}";
    }

    public async Task<byte[]> DownloadFileAsync(string filePath)
    {
        var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", filePath.TrimStart('/'));
        if (File.Exists(fullPath))
        {
            return await File.ReadAllBytesAsync(fullPath);
        }
        return Array.Empty<byte>();
    }
}
