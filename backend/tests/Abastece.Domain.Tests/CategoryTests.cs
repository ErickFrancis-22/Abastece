namespace Abastece.Domain.Tests;
using Abastece.Domain.Entities;

public class CategoryTests
{
    //Test 1
    [Fact] //Siempre se agrega encima de cada nuevo método de prueba
    public void Constructor_WithValidName_TrimsNameAndStartsActive()
    {
        var category = new Category("  Bebidas  ");
        Assert.Equal("Bebidas", category.Name); //Propiedad del nombre
        Assert.True(category.IsActive); //Propiedad del estado
    }

    //Test 2
    [Fact]
    public void Rename_WithValidName_TrimsNameAndPreservesActiveState()
    {
        var category = new Category("Bebidas");
        category.Rename(" Lácteos ");
        Assert.Equal("Lácteos", category.Name);
        Assert.True(category.IsActive);
    }
    
    //Test 3 
    [Fact]
    public void Rename_WithWhitespaceName_ThrowsAndPreservesPreviousName()
    {
        var category = new  Category("Bebidas");
        //Assert.Throws<ArgumentException> ejecuta una operacion y comprueba que lance esa excepción
        Assert.Throws<ArgumentException>(() => category.Rename("  "));
        Assert.Equal("Bebidas", category.Name);
        Assert.True(category.IsActive);
    }
    
    //Test 4 
    [Fact]
    public void Rename_With100CharacterNameAndOuterSpaces_AcceptsAndTrimsName()
    {
        var category = new Category("Bebidas");
        var name = new string('A', 100); //Crea string de letra A repetida 100 veces
        category.Rename(" " + name + " "); //Envía 102 caracteres
        Assert.Equal(name, category.Name);
        Assert.True(category.IsActive);
    }
    
    //Test 5
    [Fact]
    public void Rename_With101CharacterNameAndOuterSpaces_ThrowsAndPreservesPreviousName()
    {
        var category = new Category("Bebidas");
        var newName = new string('A', 101);
        Assert.Throws<ArgumentException>(() => category.Rename(" " + newName + " "));
        Assert.Equal("Bebidas", category.Name);
        Assert.True(category.IsActive);
    }
}
