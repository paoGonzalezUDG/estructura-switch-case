namespace EstructuraSwitchCase2025B
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string mes;

            Console.WriteLine("Ingresa un mes del año");

            mes = Console.ReadLine().ToLower();

            switch(mes)
                {
                case "enero":
                case "marzo":
                case "mayo":
                case "julio":
                case "agosto":
                case "octubre":
                case "diciembre":
                    Console.WriteLine("Tiene 31 días");
                    break;
                case "febrero":
                    Console.WriteLine("Tiene 28 días");
                    break;
                default:
                    Console.WriteLine("Tiene 30 días");
                    break;
            }
        }
    }
}
