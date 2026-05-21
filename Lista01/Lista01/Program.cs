//Exercício 1
Console.Write("Digite a base do retângulo: ");
double b = double.Parse(Console.ReadLine());
Console.Write("Digite a altura do retângulo: ");
double h = double.Parse(Console.ReadLine());
double area = b * h;
Console.WriteLine("A área do retângulo é: {0}", area);

//Exercício 2
Console.Write("Digite o lado do quadrado: ");
double l = double.Parse(Console.ReadLine());
double area2 = l * l;
Console.WriteLine("A área do quadrado é: {0}", area2);

//Exercício 3
Console.Write("Digite a diagonal do quadrado: ");
double d = double.Parse(Console.ReadLine());
double area3 = (d * d) / 2;
Console.WriteLine("A área do quadrado é: {0}", area3);

//Exercício 4
Console.Write("Digite a base do triângulo: ");
double b4 = double.Parse(Console.ReadLine());
Console.Write("Digite a altura do triângulo: ");
double h4 = double.Parse(Console.ReadLine());
double area4 = (b4 * h4) / 2;
Console.WriteLine("A área do triângulo é: {0}", area4);

//Exercício 5
Console.Write("Digite o primeiro valor: ");
int v1 = int.Parse(Console.ReadLine());
Console.Write("Digite o segundo valor: ");
int v2 = int.Parse(Console.ReadLine());
Console.Write("Digite o terceiro valor: ");
int v3 = int.Parse(Console.ReadLine());
Console.Write("Digite o quarto valor: ");
int v4 = int.Parse(Console.ReadLine());
int media = (v1 + v2 + v3 + v4) / 4;
Console.WriteLine("A média aritmética dos quatro valores é: {0}", media);

//Exercício 6
Console.Write("Digite o primeiro valor: ");
int v5 = int.Parse(Console.ReadLine());
Console.Write("Digite o segundo valor: ");
int v6 = int.Parse(Console.ReadLine());
double mediaGeo = Math.Sqrt(v5 * v6);
Console.WriteLine("A média geométrica dos dois valores é: {0}", mediaGeo);

//Exercício 7
Console.Write("Digite o valor em milhas marítimas: ");
double milhas = double.Parse(Console.ReadLine());
double quilometros = milhas * 1.852;
Console.WriteLine("O valor em quilômetros é: {0}", quilometros);

//Exercício 8
Console.Write("Digite o valor em graus Celsius: ");
double celsius = double.Parse(Console.ReadLine());
double fahrenheit = ((celsius * 9) / 5) + 32;
Console.WriteLine("O valor em graus Fahrenheit é: {0}", fahrenheit);

//Exercício 9
Console.Write("Digite o diâmetro do círculo: ");
double d9 = double.Parse(Console.ReadLine());
double raio = d9 / 2;
double area9 = Math.PI * raio * raio;
Console.WriteLine("A área do círculo é: {0}", area9);

//Exercício 10
Console.Write("Digite a cotação do dólar: ");
double cotacao = double.Parse(Console.ReadLine());
Console.Write("Digite a quantia em dólares: ");
double quantia = double.Parse(Console.ReadLine());
double valorReais = cotacao * quantia;
Console.WriteLine("O valor proporcional em reais é: {0}", valorReais);

//Exercício 11
Console.Write("Digite o primeiro valor: ");
double n1 = double.Parse(Console.ReadLine());
Console.Write("Digite o segundo valor: ");
double n2 = double.Parse(Console.ReadLine());
double resultado = Math.Pow(n1, n2);
Console.WriteLine("O valor de {0} elevado a {1} é: {2}", n1, n2, resultado);

//Exercício 12
Console.Write("Digite o valor do primeiro produto: ");
double p1 = double.Parse(Console.ReadLine());
Console.Write("Digite o valor do segundo produto: ");
double p2 = double.Parse(Console.ReadLine());
Console.Write("Digite o valor do terceiro produto: ");
double p3 = double.Parse(Console.ReadLine());
Console.Write("Digite o valor do quarto produto: ");
double p4 = double.Parse(Console.ReadLine());
Console.Write("Digite o valor do quinto produto: ");
double p5 = double.Parse(Console.ReadLine());
Console.Write("Digite o valor do pagamento: ");
double pagamento = double.Parse(Console.ReadLine());
double total = p1 + p2 + p3 + p4 + p5;
double troco = pagamento - total;
Console.WriteLine("O troco é: {0}", troco);