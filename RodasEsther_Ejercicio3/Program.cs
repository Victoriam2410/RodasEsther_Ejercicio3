Console.WriteLine("seleccione una de las opcciones: Tipo de cliente\r\n1.Estudiante\r\n2.Docente\r\n3.Administrativo\r\n4.Externo");
int option = int .Parse(Console.ReadLine());
Console.WriteLine("Ingrese monto base: ");
double montoBase = double.Parse(Console.ReadLine());
Console.WriteLine("Cual es su metodo de pago? 1. Efectivo\r\n2. Tarjeta\r\n3. Transferencia");
int metodo = int .Parse(Console.ReadLine());
Console.WriteLine("tiene cupo de desucento? (S/N):");
string cupon = Console.ReadLine();


