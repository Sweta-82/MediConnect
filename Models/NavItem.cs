namespace MediConnect.Models;

public record NavItem(string Label, string Href, bool IsEmergency = false, bool IsPill = false);
