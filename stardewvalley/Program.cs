using System;

class SV
{

    static void Main(string[] args)
    {
        int espaço = 0, quantidade, tamanho = 0;
        string tipo, pergunta, fruta;
        


        //PREÇOS
        double carambola = 400.00, oxicoco = 240.00, mirtilo = 80.00, morango = 100.00, abobora = 100;

        {

            Console.WriteLine("o que voce deseja calcular: plantação, lucro ou frutas?");
            pergunta = Console.ReadLine();

            //CALCULO DE ESPAÇO DA PLANTAÇÃO

            if (pergunta == "plantação")
            {

                Console.WriteLine("Por favor, informe quantos irrigadores você irá utilizar:");
                quantidade = int.Parse(Console.ReadLine());

                Console.WriteLine("Qualidade ou iridio?");
                tipo = Console.ReadLine().ToLower();

                if (tipo == "iridio")
                {
                    espaço = quantidade * 24;
                }
                else if (tipo == "qualidade")
                {
                    espaço = quantidade * 8;
                }
                else
                {
                    Console.WriteLine("Tipo inválido informado.");
                }

                Console.WriteLine("o espaço para plantação é de:" + espaço);
            }

            //LUCRO DAS FRUTAS

            else if (pergunta == "frutas")
            {
                Console.WriteLine("qual o tamanho da sua plantação?");
                tamanho = int.Parse(Console.ReadLine());
                Console.WriteLine("qual fruta voce irá plantar: oxicoco ou carambola?");
                fruta = Console.ReadLine().ToLower();

                if (fruta == "oxicoco")
                {

                    Console.WriteLine("a quantidade aproximada de oxicoco produzido nesta estação será de: " + tamanho * 10);

                }

                else if (fruta == "carambola")
                {

                    Console.WriteLine("a quantidade maxima de carambola que podera ser produzida na estação sera de: " + tamanho * 2);
                }


            }



            if (pergunta == "lucro")
            {
                Console.WriteLine("qual foi a fruta plantada? (serão calculados o lucro do maximo de colheitas " +
                    "no mês");
                fruta = Console.ReadLine();
                Console.WriteLine("qual foi a quantidade de frutas compradas?");
                quantidade = int.Parse(Console.ReadLine());

                if (fruta == "carambola")
                {
                    double lucro1 = (double)quantidade * 750.00 - quantidade * carambola;
                    double lucro2 = (quantidade * 2) * 750.00 - quantidade * carambola;
                    double gasto = quantidade * carambola;
                    double ganhoBruto = (quantidade * 2) * 720;

                    Console.WriteLine("com o gasto de: " + gasto.ToString("N2") + "R$" + " e um ganho bruto de: " + ganhoBruto.ToString("N2"));
                    Console.WriteLine("o lucro aproximado de uma colheita é de: " + lucro1.ToString("N2") + "R$");
                    Console.WriteLine("o lucro aproximado de duas colheitas são de: " + lucro2.ToString("N2") + "R$");

                }
                else if (fruta == "oxicoco")
                {

                    double lucro1 = quantidade * 2 * 75 - quantidade * oxicoco;
                    double lucro2 = ((quantidade * 2) * 2) * 75 - quantidade * oxicoco;
                    double lucro3 = ((quantidade * 3) * 2) * 75 - quantidade * oxicoco;
                    double lucro4 = ((quantidade * 4) * 2) * 75 - quantidade * oxicoco;
                    double lucro5 = (quantidade * 10) * 75 - quantidade * oxicoco;
                    double gasto = quantidade * oxicoco;
                    double ganhoBruto = (quantidade * 5) * 75;

                    Console.WriteLine("com o gasto de: " + gasto.ToString("N2") + "R$" + " e um ganho bruto de: " + ganhoBruto.ToString("N2"));

                    Console.WriteLine("o lucro aproximado de uma colheita é de: " + lucro1.ToString("N2") + "R$");
                    Console.WriteLine("o lucro aproximado de duas colheitas são de: " + lucro2.ToString("N2") + "R$");
                    Console.WriteLine("o lucro aproximado de tres colheitas são de: " + lucro3.ToString("N2") + "R$");
                    Console.WriteLine("o lucro aproximado de quatro colheitas são de: " + lucro4.ToString("N2") + "R$");
                    Console.WriteLine("o lucro aproximado de cinco colheitas são de: " + lucro5.ToString("N2") + "R$");
                }
                else if (fruta == "mirtilo")
                {
                    double lucro1 = quantidade * 2 * 50 - quantidade * mirtilo;
                    double lucro2 = ((quantidade * 2) * 2) * 50 - quantidade * mirtilo;
                    double lucro3 = ((quantidade * 3) * 2) * 50 - quantidade * mirtilo;
                    double lucro4 = ((quantidade * 4) * 2) * 50 - quantidade * mirtilo;
                    double gasto = quantidade * mirtilo;
                    double ganhoBruto = (quantidade * 4) * 50;

                    Console.WriteLine("com o gasto de: " + gasto.ToString("N2") + "R$" + " e um ganho bruto de: " + ganhoBruto.ToString("N2"));

                    Console.WriteLine("o lucro aproximado de uma colheita é de: " + lucro1.ToString("N2") + "R$");
                    Console.WriteLine("o lucro aproximado de duas colheitas são de: " + lucro2.ToString("N2") + "R$");
                    Console.WriteLine("o lucro aproximado de tres colheitas são de: " + lucro3.ToString("N2") + "R$");
                    Console.WriteLine("o lucro aproximado de quatro colheitas são de: " + lucro4.ToString("N2") + "R$");
                }
                else if (fruta == "morango")
                {
                    double lucro1 = (quantidade * 120) - quantidade * morango;
                    double lucro2 = ((quantidade * 120) * 2) - quantidade * morango;
                    double lucro3 = ((quantidade * 120) * 3) - quantidade * morango;
                    double lucro4 = ((quantidade * 120) * 4) - quantidade * morango;
                    double lucro5 = ((quantidade * 120) * 5) - quantidade * morango;
                    double gasto = quantidade * morango;
                    double ganhoBruto = (quantidade * 120) * 5;

                    Console.WriteLine("com o gasto de: " + gasto.ToString("N2") + "R$" + " e um ganho bruto de: " + ganhoBruto.ToString("N2"));
                    Console.WriteLine("o lucro aproximado de uma colheita é de: " + lucro1.ToString("N2") + "R$");
                    Console.WriteLine("o lucro aproximado de duas colheitas são de: " + lucro2.ToString("N2") + "R$");
                    Console.WriteLine("o lucro aproximado de tres colheitas são de: " + lucro3.ToString("N2") + "R$");
                    Console.WriteLine("o lucro aproximado de quatro colheitas são de: " + lucro4.ToString("N2") + "R$");
                    Console.WriteLine("o lucro aproximado de cinco colheitas são de: " + lucro5.ToString("N2") + "R$");
                }
                else if (fruta == "abobora")
                {
                    double lucro1 = (double)quantidade * 320 - quantidade * abobora;
                    double lucro2 = (quantidade * 2) * 320 - quantidade * abobora;
                    double gasto = quantidade * abobora;
                    double ganhoBruto = (quantidade * 2) * 320;

                    Console.WriteLine("com o gasto de: " + gasto.ToString("N2") + "R$" + " e um ganho bruto de: " + ganhoBruto.ToString("N2"));
                    Console.WriteLine("o lucro aproximado de uma colheita é de: " + lucro1.ToString("N2") + "R$");
                    Console.WriteLine("o lucro aproximado de duas colheitas são de: " + lucro2.ToString("N2") + "R$");
                }


            }

           

        }
    }

}
