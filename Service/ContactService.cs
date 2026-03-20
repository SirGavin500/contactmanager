using isaiahwalkthrough.Context;
using isaiahwalkthrough.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace isaiahwalkthrough.Service;

public class ContactService
{
    private readonly DataContext _dataContext;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ContactService(DataContext dataContext, IHttpContextAccessor httpContextAccessor)
    {
        _dataContext = dataContext;
        _httpContextAccessor = httpContextAccessor;
    }

    private int GetUserIdFromToken()
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User.Claims
            .FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

        if (userIdClaim == null) throw new Exception("User ID not found in token");

        return int.Parse(userIdClaim.Value);
    }

    // CREATE
    public async Task<bool> AddContact(Contact newContact)
    {
        newContact.UserId = GetUserIdFromToken();
        await _dataContext.Contact.AddAsync(newContact);
        return await _dataContext.SaveChangesAsync() > 0;
    }

    // READ
    public async Task<List<Contact>> GetAllContacts()
    {
        int userId = GetUserIdFromToken();
        return await _dataContext.Contact
            .Where(c => c.UserId == userId)
            .ToListAsync();
    }

    // UPDATE
    public async Task<bool> UpdateContact(int id, Contact updatedContact)
    {
        int userId = GetUserIdFromToken();
        var existing = await _dataContext.Contact
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

        if (existing == null) return false;

        existing.Name = updatedContact.Name;
        existing.Email = updatedContact.Email;
        existing.PhoneNumber = updatedContact.PhoneNumber;

        return await _dataContext.SaveChangesAsync() > 0;
    }

    // DELETE
    public async Task<bool> DeleteContact(int id)
    {
        int userId = GetUserIdFromToken();
        var contact = await _dataContext.Contact
            .FirstOrDefaultAsync(c => c.Id == id && c.UserId == userId);

        if (contact == null) return false;

        _dataContext.Contact.Remove(contact);
        return await _dataContext.SaveChangesAsync() > 0;
    }
}