namespace Sim_MaquinaExpendedora
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Porque estos datos?, Estos datos los puse porque se encuentran en cualquier maquina expendedora y el precio es porque comunmente se encuentran a este precio.
            Producto Gansito = new Producto("Gansito", 15, 15);
            Producto Sabritas = new Producto("Sabritas", 20, 15);
            Producto Pepsi = new Producto("Pepsi", 25, 10);
            Producto Galletas = new Producto("Galletas", 28, 10);
            Producto Nito = new Producto("Nito", 15, 23);
            Producto Takis = new Producto("Takis", 16, 14);
            Producto Gomitas = new Producto("Gomitas ", 18, 20);

            int opcion;
            do
            {
                Console.WriteLine("(1) menu");
                Console.WriteLine("(2) comprar");
                Console.WriteLine("(3) abastecer");
                Console.WriteLine("(4) salir");
                Console.WriteLine("Seleccione una opcion");
                opcion = int.Parse(Console.ReadLine());
                switch (opcion)
                {
                    case 1:
                        {
                            Gansito.mostrarResultados();
                            Sabritas.mostrarResultados();
                            Pepsi.mostrarResultados();
                            Galletas.mostrarResultados();
                            Nito.mostrarResultados();
                            Takis.mostrarResultados();
                            Gomitas.mostrarResultados();

                        }
                        break;
                    case 2:
                        {
                            Console.WriteLine("(1) Gansito\n" + "(2)Sabritas\n" + "(3)Pepsi\n" + "(4)Galletas\n" + "(5)Nito\n" + "(6)Takis\n" + "(7)Marias");
                            int producto;
                            producto = int.Parse(Console.ReadLine());
                            Console.WriteLine("cantidad que desea llevarse");
                            int cantidad;
                            cantidad = int.Parse(Console.ReadLine());
                            switch (producto)
                            {

                                case 1:
                                    {
                                        Gansito.comprar(cantidad);
                                        break;
                                    }
                                case 2:
                                    {
                                        Sabritas.comprar(cantidad);
                                        break;
                                    }
                                case 3:
                                    {
                                        Pepsi.comprar(cantidad);
                                        break;
                                    }
                                case 4:
                                    {
                                        Galletas.comprar(cantidad);
                                        break;
                                    }
                                case 5:
                                    {
                                        Nito.comprar(cantidad);
                                        break;
                                    }
                                case 6:
                                    {
                                        Takis.comprar(cantidad);
                                        break;
                                    }
                                case 7:
                                    {
                                        Gomitas.comprar(cantidad);
                                        break;
                                    }

                            }

                            Console.WriteLine("PRESIONE CUALQUIER TECLA PARA CONTINUAR");
                            Console.ReadKey();
                            Console.Clear();
                        }
                        break;
                    case 3:
                        {
                            Console.WriteLine("ingrese la opcion del producto que dese reabasteser");
                            Console.WriteLine("(1) jarritos\n" + "(2)cocacola\n" + "(3)pepsi\n" + "(4)sabritas\n" + "(5)doritos\n" + "(6)packetazo\n" + "(7)gamesas");
                            int producto;
                            producto = int.Parse(Console.ReadLine());
                            Console.WriteLine("cantidad");
                            int cantidad;
                            cantidad = int.Parse(Console.ReadLine());
                            switch (producto)
                            {

                                case 1:
                                    {
                                        Gansito.abastecer(cantidad);
                                        break;
                                    }
                                case 2:
                                    {
                                        Sabritas.abastecer(cantidad);
                                        break;
                                    }
                                case 3:
                                    {
                                        Pepsi.abastecer(cantidad);
                                        break;
                                    }
                                case 4:
                                    {
                                        Galletas.abastecer(cantidad);
                                        break;
                                    }
                                case 5:
                                    {
                                        Nito.abastecer(cantidad);
                                        break;
                                    }
                                case 6:
                                    {
                                        Takis.abastecer(cantidad);
                                        break;
                                    }
                                case 7:
                                    {
                                        Gomitas.abastecer(cantidad);
                                        break;
                                    }
                            }
                        }
                        break;
                    case 4:
                        {
                            Console.WriteLine("usted esta saliendo. Muchas grasias por usar la maquina expendedora");
                        }
                        break;
                }
            }
            while (opcion != 4);
        }
    }
}
