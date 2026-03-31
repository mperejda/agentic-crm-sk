
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using Microsoft.SemanticKernel;

public class Contact
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
}

public class CrmService
{
    private const string FilePath = "contacts.json";
    private List<Contact> _contacts;

    public CrmService()
    {
        if (File.Exists(FilePath))
        {
            var json = File.ReadAllText(FilePath);
            _contacts = JsonSerializer.Deserialize<List<Contact>>(json) ?? new List<Contact>();
        }
        else
        {
            _contacts = new List<Contact>();
        }
    }

    private void Save()
    {
        var json = JsonSerializer.Serialize(_contacts);
        File.WriteAllText(FilePath, json);
    }

    [KernelFunction]
    [Description("Creates a new contact with name and notes")]
    public string CreateContact(
        [Description("The name of the contact")] string name,
        [Description("Notes about the contact")] string notes)
    {
        var contact = new Contact { Name = name, Notes = notes };
        _contacts.Add(contact);
        Save();
        return $"Created contact {name}";
    }

    [KernelFunction]
    [Description("Updates an existing contact's notes. Use this when the contact already exists.")]
    public string UpdateContact(
        [Description("The exact name of the contact to update")] string name,
        [Description("The new or additional notes for the contact")] string newNotes)
    {
        var contact = _contacts.FirstOrDefault(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        if (contact == null) return $"Contact {name} not found. Use CreateContact instead.";

        contact.Notes = newNotes;
        Save();
        return $"Updated notes for {name}.";
    }

    [KernelFunction]
    [Description("Searches for contacts matching a query string in name or notes")]
    public List<Contact> SearchContacts(
        [Description("The text to search for")] string query)
    {
        return _contacts.Where(c => c.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
            || c.Notes.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
    }
}
