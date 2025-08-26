class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Ingresa la longitud del rectangulo: ");
        double longitud =
            Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Ingrese el ancho del rectangulo: ");
        double ancho =
            Convert.ToDouble(Console.ReadLine());
        double area = longitud * ancho;
        Console.WriteLine("El area del rectangulo es: " + area);
    }
}