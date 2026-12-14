namespace Abastece.Domain.Tests;
using Abastece.Domain.Entities;

public class CategoryTests
{
    [Fact]
    public void Constructor_WithValidName_TrimsNameAndStartsActive()
    {
        var category = new Category("  Bebidas  ");
        Assert.Equal("Bebidas", category.Name); //Propiedad del nombre
        Assert.True(category.IsActive); //Propiedad del estado
    }
}
