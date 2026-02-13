// Lista de exercicio de Lógica C#
// Nivel 1 Variaveis e Operaçoes Básicos
#region
using System.Runtime.Serialization;
using System.Security.Cryptography.X509Certificates;

//Console.WriteLine("Digite sua primeira Nota:");
//double nota1 = Convert.ToDouble(Console.ReadLine());

//Console.Write("Digite sua segunda Nota:");
//double nota2 = Convert.ToDouble(Console.ReadLine());

//Console.Write("Digite sua terceira Nota:");
//double nota3 = Convert.ToDouble(Console.ReadLine());

//Console.Write("Digite sua quarta Nota:");
//double nota4 = Convert.ToDouble(Console.ReadLine());

//double media = (nota1 + nota2 + nota3 + nota4) / 4;

//Console.Write("A sua média é ");
//Console.Write(media);

#endregion

#region 2. Converesor de Idade
//Console.WriteLine("Digite sua Idade: ");
//int idade = Convert.ToInt32(Console.ReadLine());

//int converter = idade * 365;

//Console.WriteLine("Sua idade é ");
//Console.Write(converter);
#endregion

#region 3. TRoca de Valores

//int variavelA = 15;
//int variavelB = 25;
//int variavelC = 0;

//Console.WriteLine($"A primeira variavel {variavelA} A segunda variavel {variavelB }");

//variavelC = variavelB;
//variavelB = variavelA;
//variavelA = variavelC;

//Console.WriteLine($"primeira variavel {variavelA} segunda variavel {variavelB} ");

#endregion

//Nivel 2: Estruturas Condicionais(if, else if, else)

#region 1. Verificador de Maioridade

// Console.WriteLine("Digite sua Idade: ");
//int idade = Convert.ToInt32(Console.ReadLine());


//if (idade >= 18) {
//    Console.WriteLine("Maior de idade");
//}

//else

//{ 

//Console.WriteLine("Menor de idade");

//}

#endregion

#region 2. Classificador de Numero

Console.Write("Digiter um numero inteiro");
int numero  = Convert.ToInt32(Console.ReadLine());

if(numero%2==0)
{

    Console.WriteLine("par é positivo");
}

else if(numero%2!=0)
 
{
    Console.WriteLine("Ímpar é Positivo");    
}

else if (numero % 2 < 0)

{
    Console.WriteLine("Negativo");
}
else
{
    Console.WriteLine("Este numero é zero");
}


#endregion
























