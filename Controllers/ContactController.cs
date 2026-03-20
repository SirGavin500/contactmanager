using isaiahwalkthrough.Models;
using isaiahwalkthrough.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace isaiahwalkthrough.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] // Require JWT token
public class ContactController : ControllerBase
{
    private readonly ContactService _contactService;

    public ContactController(ContactService contactService)
    {
        _contactService = contactService;
    }

    [HttpPost]
    public async Task<IActionResult> AddContact([FromBody] Contact contact)
    {
        var success = await _contactService.AddContact(contact);
        if (!success) return BadRequest("Failed to add contact");
        return Ok(contact);
    }

    [HttpGet]
    public async Task<IActionResult> GetContacts()
    {
        var contacts = await _contactService.GetAllContacts();
        return Ok(contacts);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateContact(int id, [FromBody] Contact contact)
    {
        var success = await _contactService.UpdateContact(id, contact);
        if (!success) return NotFound("Contact not found");
        return Ok(contact);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteContact(int id)
    {
        var success = await _contactService.DeleteContact(id);
        if (!success) return NotFound("Contact not found");
        return Ok("Deleted");
    }
}