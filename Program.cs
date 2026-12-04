using ListaEnlazada_DianaEvelin.Logica;

internal class Program
{
    static MiListaEnlazada lista = new MiListaEnlazada();

    private static void Main(string[] args)
    {
        int opcion = 0;

        while (opcion != 15)
        {
            MostrarMenu();
            opcion = LeerEntero("Elige una opcion: ");

            try
            {
                switch (opcion)
                {
                    case 1:
                        {
                            int numero = LeerEntero("Numero: ");
                            lista.Agregar(numero);
                            Console.WriteLine("Agregado");
                            break;
                        }
                    case 2:
                        {
                            int numero = LeerEntero("Numero: ");
                            int posicion = LeerEntero("Posicion: ");
                            lista.Insertar(numero, posicion);
                            Console.WriteLine("Insertado");
                            break;
                        }
                    case 3:
                        {
                            int tipo = LeerEntero("1. Por posicion  2. Por valor: ");
                            if (tipo == 1)
                            {
                                int posicion = LeerEntero("Posicion: ");
                                lista.EliminarPosicion(posicion);
                                Console.WriteLine("Eliminado");
                            }
                            else
                            {
                                int valor = LeerEntero("Valor: ");
                                if (lista.EliminarValor(valor))
                                {
                                    Console.WriteLine("Eliminado");
                                }
                                else
                                {
                                    Console.WriteLine("No se encontro el valor");
                                }
                            }
                            break;
                        }
                    case 4:
                        {
                            int posicion = LeerEntero("Posicion: ");
                            int nuevo = LeerEntero("Nuevo valor: ");
                            lista.Cambiar(posicion, nuevo);
                            Console.WriteLine("Cambiado");
                            break;
                        }
                    case 5:
                        {
                            Console.WriteLine(lista);
                            break;
                        }
                    case 6:
                        {
                            int cantidad = LeerEntero("Cuantos numeros: ");
                            int minimo = LeerEntero("Minimo: ");
                            int maximo = LeerEntero("Maximo: ");
                            lista.Llenar(cantidad, minimo, maximo);
                            Console.WriteLine("Lista llenada");
                            break;
                        }
                    case 7:
                        {
                            MiListaEnlazada pares = lista.ObtenerPares();
                            Console.WriteLine(pares);
                            break;
                        }
                    case 8:
                        {
                            MiListaEnlazada primos = lista.ObtenerPrimos();
                            Console.WriteLine(primos);
                            break;
                        }
                    case 15:
                        {
                            Console.WriteLine("Adios");
                            break;
                        }

                    default:
                        {
                            Console.WriteLine("Opcion no disponible todavia");
                            break;
                        }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            Console.WriteLine("\nPresiona una tecla...");
            Console.ReadKey();
        }
    }

    static void MostrarMenu()
    {
        Console.Clear();
        Console.WriteLine("===== MENU =====");
        Console.WriteLine("1. Agregar");
        Console.WriteLine("2. Insertar");
        Console.WriteLine("3. Eliminar");
        Console.WriteLine("4. Cambiar");
        Console.WriteLine("5. Mostrar Lista");
        Console.WriteLine("6. Llenar Aleatoriamente");
        Console.WriteLine("7. Obtener Pares");
        Console.WriteLine("8. Obtener Primos");
        Console.WriteLine("9. Busqueda Secuencial");
        Console.WriteLine("10. Busqueda Mejorada");
        Console.WriteLine("11. Buscar Todos");
        Console.WriteLine("12. Ordenamiento Burbuja");
        Console.WriteLine("13. Ordenamiento Seleccion");
        Console.WriteLine("14. Ordenamiento Insercion");
        Console.WriteLine("15. Salir");
    }

    // Pide un numero y repite hasta que escriban uno valido
    static int LeerEntero(string mensaje)
    {
        int numero;
        Console.Write(mensaje);
        while (!int.TryParse(Console.ReadLine(), out numero))
        {
            Console.Write("Escribe un numero valido: ");
        }
        return numero;


    }


}
