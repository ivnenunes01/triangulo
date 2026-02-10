using TRIANGULO;

TrianguloAt trianguloAtUm = new TrianguloAt();

Console.WriteLine("Digite as medidas do triangulo Um");
trianguloAtUm.A = double.Parse(Console.ReadLine());
trianguloAtUm.B = double.Parse(Console.ReadLine());
trianguloAtUm.C = double.Parse(Console.ReadLine());

double AreaUm = trianguloAtUm.Area();

Console.WriteLine("Digite as medidas do triangulo Dois");
TrianguloAt trianguloAtDois = new TrianguloAt();
trianguloAtDois.A = double.Parse(Console.ReadLine());
trianguloAtDois.B = double.Parse(Console.ReadLine());
trianguloAtDois.C = double.Parse(Console.ReadLine());

double AreaDois = trianguloAtDois.Area();

Console.WriteLine($" A area do triangulo A é{AreaUm}");
Console.WriteLine($" A area do triangulo B é{AreaDois}");

if (AreaUm < AreaDois)
{
    Console.WriteLine("A área do Triângulo B é maior");
}
else if (AreaUm > AreaDois)
{
    Console.WriteLine("A área do Triângulo A é maior");
}
else
{
    Console.WriteLine("As áreas dos dois triângulos são iguais");
}

