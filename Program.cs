using ListaEnlazada_DianaEvelin.Logica;

internal class Program
{
    private static void Main(string[] args)
    {
        MiListaEnlazada lista = new MiListaEnlazada();
        Console.WriteLine("Lista creada. Cantidad: " + lista.Cantidad);
        Console.ReadKey();
    }
}
