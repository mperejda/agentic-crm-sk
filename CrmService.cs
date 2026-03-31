
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Microsoft.SemanticKernel;

public class Contact
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
}

public class CrmService
{
    private List<Contact> contacts = new List<Contact>();

    [KernelFunction]
    [Description("Creates a new contact with name and notes")]
    public string CreateContact(
        [Description("The name of the contact")] string name,
        [Description("Notes about the contact")] string notes)
    {
        var contact = new Contact
        {
            Name = name,
            Notes = notes
        };
        contacts.Add(contact);
        return $"Created contact {name}";
    }

    [KernelFunction]
    [Description("Searches for contacts matching a query string in name or notes")]
    public List<Contact> SearchContacts(
        [Description("The text to search for")] string query)
    {
        return contacts.Where(c => c.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
            || c.Notes.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
    }
}
