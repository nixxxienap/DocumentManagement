using DocumentManagement.Features.Data;
using DocumentManagement.Features.Data.Models;
using DocumentManagement.Features.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DocumentManagement.Features.Repositories.Implementations;

public class DocumentTypeRepository : IDocumentTypeRepository
{
    private readonly AppDbContext _context;

    public DocumentTypeRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<DocumentType>> GetAllAsync()
    {
        return await _context.DocumentTypes
            .Where(dt => !dt.IsDeleted)
            .OrderBy(dt => dt.Name)
            .ToListAsync();
    }

    public async Task<DocumentType?> GetByIdAsync(int id)
    {
        return await _context.DocumentTypes
            .Include(dt => dt.Documents)
            .FirstOrDefaultAsync(dt => dt.Id == id && !dt.IsDeleted);
    }

    public async Task<DocumentType> CreateAsync(DocumentType documentType)
    {
        documentType.CreatedAt = DateTime.UtcNow;
        documentType.IsDeleted = false;
        _context.DocumentTypes.Add(documentType);
        await _context.SaveChangesAsync();
        return documentType;
    }

    public async Task<DocumentType> UpdateAsync(DocumentType documentType)
    {
        documentType.UpdatedAt = DateTime.UtcNow;
        _context.DocumentTypes.Update(documentType);
        await _context.SaveChangesAsync();
        return documentType;
    }

    public async Task DeleteAsync(int id)
    {
        var documentType = await _context.DocumentTypes.FindAsync(id);
        if (documentType != null)
        {
            documentType.IsDeleted = true;
            documentType.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.DocumentTypes.AnyAsync(dt => dt.Id == id && !dt.IsDeleted);
    }

    public async Task<bool> NameExistsAsync(string name, int? excludeId = null)
    {
        if (excludeId.HasValue)
        {
            return await _context.DocumentTypes
                .AnyAsync(dt => dt.Name == name && dt.Id != excludeId.Value && !dt.IsDeleted);
        }
        return await _context.DocumentTypes
            .AnyAsync(dt => dt.Name == name && !dt.IsDeleted);
    }
}
