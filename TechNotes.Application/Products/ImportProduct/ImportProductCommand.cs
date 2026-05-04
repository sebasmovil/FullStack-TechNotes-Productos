using MediatR;
using System.IO;

namespace TechNotes.Application.Products.ImportProduct;

// El Command debe ser corto, solo define qué datos viajan
public record ImportProductCommand(Stream FileStream) : IRequest<int>;