using System;
using System.Collections.Generic;

namespace Calculadora.Services;

public class CalculoService
{
    private decimal Truncar(decimal valor, int casas)
    {
        decimal multiplicador = (decimal)Math.Pow(10, casas);
        return Math.Truncate(valor * multiplicador) / multiplicador;
    }

    public (decimal fatorAcumulado, decimal valorFinal) ExecutarCalculo(decimal valorInvestido, List<decimal> taxasAnuais)
    {
        decimal acumulado = 1.0m;

        foreach (var taxaAnual in taxasAnuais)
        {
            // 1. Fator Diário: (1 + taxa/100)^(1/252)
            double taxaBase = 1.0 + ((double)taxaAnual / 100.0);
            double fatorDiarioBruto = Math.Pow(taxaBase, 1.0 / 252.0);

            // REGRA: Arredondar na 8ª casa
            decimal fatorDiario = Math.Round((decimal)fatorDiarioBruto, 8);

            // REGRA: Multiplicar e TRUNCAR o acumulado na 16ª casa
            acumulado *= fatorDiario;
            acumulado = Truncar(acumulado, 16);
        }

        // REGRA: Valor final TRUNCADO na 8ª casa
        decimal valorFinal = Truncar(valorInvestido * acumulado, 8);

        return (acumulado, valorFinal);
    }
}