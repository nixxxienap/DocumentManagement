using DocumentManagement.Features.Data.Models;
using Microsoft.AspNetCore.Components.Forms;

namespace DocumentManagement.Features.Services.Interfaces;

public interface IDocumentService
{
    Task<IEnumerable<Document>> GetAllDocumentsAsync();
    Task<IEnumerable<Document>> GetUserDocumentsAsync(int userId);
    Task<Document?> GetDocumentByIdAsync(int id);
    Task<Document> CreateDocumentAsync(Document document, string filePath);
    Task<Document> UpdateDocumentAsync(Document document);
    Task DeleteDocumentAsync(int id);
    Task<string> UploadFileAsync(IBrowserFile file);
    Task<byte[]> DownloadFileAsync(string filePath);
}
