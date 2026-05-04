using System;
using TechNotes.Domain.Abstractions;
using TechNotes.Domain.User; // <--- Importamos la interfaz del dominio

namespace TechNotes.Domain.Tickects;

public class Ticket : Entity 
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "Pendiente"; 
    
    
    public string UserId { get; set; } = string.Empty;
    
    // USAMOS LA INTERFAZ: Aquí no hay error porque IUser vive en el Dominio
    public string? User { get; set; }
    public string? SignatureBase64 { get; set; }
    public bool IsInsumoRequest { get; set; } 
}