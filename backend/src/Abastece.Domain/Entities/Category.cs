namespace Abastece.Domain.Entities;

public class Category
{
    public int Id { get; private  set; }
    public string Name { get; private set; }
    public bool IsActive { get; private set; }

    //Contruir una categoría válida
    public Category(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "El nombre de la categoría es obligatorio",
                nameof(name));
        }

        //Trim elimina espacios extremos
        var normalizedName = name.Trim(); 

        if (normalizedName.Length > 100)
        {
            throw new ArgumentException(
                "El nombre de la categoría no puede superar 100 caracteres",
                nameof(name));
        }

        Name = normalizedName;
        IsActive = true;
    }
    
    //Cambiar el nombre de una categoría existente
    //Void porque el método modifica la categoría y no necdesita devolver un valor
    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            //throw irrumpe la ejecución y evita llegar a la asignación
            throw new ArgumentException(
                "El nombre de la categoría es obligatorio", nameof(name));
        }
        
        //Quitar espacios en los extremos
        var  trimName = name.Trim();
        if (trimName.Length > 100)
        {
            throw new ArgumentException(
                "El nombre de la categoría no puede superar 100 caracteres", nameof(name));
        }
        
        Name = trimName;
    }
}