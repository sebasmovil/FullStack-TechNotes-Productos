using System;

namespace TechNotes.Application.Products.DeleteProduct;

public record DeleteProductCommand(int ProductId) : ICommand;
