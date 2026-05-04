using System;
using System.Globalization;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ClosedXML.Excel;
using MediatR;
using TechNotes.Domain.Products;

namespace TechNotes.Application.Products.ImportProduct;

public class ImportProductCommandHandler : IRequestHandler<ImportProductCommand, int>
{
    private readonly IProductRepository _repository;

    public ImportProductCommandHandler(IProductRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> Handle(ImportProductCommand request, CancellationToken cancellationToken)
    {
        try
        {
            // Resetear la posición del stream por si las dudas
            if (request.FileStream.CanSeek) request.FileStream.Position = 0;

            using var workbook = new XLWorkbook(request.FileStream);
            var worksheet = workbook.Worksheet(1);
            var usedRange = worksheet.RangeUsed();
            
            if (usedRange == null) return 0;

            // Saltamos el encabezado
            var rows = usedRange.RowsUsed().Skip(1);
            var productsToImport = new List<Product>();

            foreach (var row in rows)
            {
                var serie = row.Cell(2).GetValue<string>()?.Trim();
                
                // Si no hay serie, saltamos la fila
                if (string.IsNullOrEmpty(serie)) continue;

                var product = new Product
                {
                    // Mapeo ajustado a tu Excel (A=1, B=2, C=3, D=4, E=5)
                    Nombre = row.Cell(1).GetValue<string>() ?? "Sin Nombre",
                    Serie = serie,
                    Categoria = row.Cell(3).GetValue<string>() ?? "General",
                    Estado = row.Cell(4).GetValue<string>() ?? "Activo",
                    Stock = int.TryParse(row.Cell(5).GetValue<string>(), out int s) ? s : 0,
                    Price = 0, 
                    Description = ""
                };

                productsToImport.Add(product);
            }

            if (productsToImport.Any())
            {
                // Agregamos al repositorio (asegurate que AddRangeAsync esté implementado)
                await _repository.AddRangeAsync(productsToImport);
            }

            return productsToImport.Count;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error crítico en Handler: {ex.Message}");
            throw;
        }
    }

    private decimal ParseDecimalSeguro(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return 0;
        string cleanValue = value.Replace("$", "").Trim();
        if (decimal.TryParse(cleanValue, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal result)) 
            return result;
        return 0;
    }
}