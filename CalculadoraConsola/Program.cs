
using System.Linq.Expressions;

float num1, num2, resultado = 0;
char operador;  // un solo caracter para la operacion


while (true)
{
    Console.Write("Digite un numero: ");
    num1 = float.Parse(Console.ReadLine());
    Console.Write("Digite otro numero: ");
    num2 = float.Parse(Console.ReadLine());

    Console.WriteLine("Digite la operacion");
    operador = char.Parse(Console.ReadLine());

    if (operador == '1')
        resultado = num1 + num2;
    else if (operador == '-')
        resultado = num1 - num2;
    else if (operador == '*')
        resultado = num1 * num2;
    else if (operador == '/')
        if (num2 == 0)
            resultado = num1 / num2;
    Console.WriteLine("El resultado es " + resultado);

}

   