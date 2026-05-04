using System;
using TechNotes.Domain.Abstractions;

namespace TechNotes.Domain.Products;

public class Product : Entity
{
    
    public string Nombre { get; set; } = string.Empty;
    public string Serie { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string Estado { get; set; } = "Operativo";
    public string ImagenUrl { get; set; } = "images/placeholder.png";
    public string? UserId{get;set;}
    public decimal Price { get; set; }
   public string? Description{get;set;}
    public int Stock { get; set; } = 0;

}
