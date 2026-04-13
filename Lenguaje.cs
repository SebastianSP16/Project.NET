class lenguaje
{
    private string nombre;
    private int año;

    public lenguaje(string nombre, int año)
    {
        this.nombre = nombre;
        this.año = año;
    }

    public void descripcion()
    {
        Console.WriteLine("{0} fue creado en {1}", this.nombre, this.año);
    }
}