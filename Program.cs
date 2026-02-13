internal class Program
{
    
    private static void Main(string[] args)
    {
       //Dados Prefeitura
       double caixaPrefeitura = 54900000.00;
       int funcionariosPrefeitura = 125;
       double salarioFuncionarioPrefeitura = 20000.00;
       int assistidosSocial = 1200;
       double bolsaAuxilio = 793.33;

        //Dados Industria
        double caixaIndustria = 500000000.00;
        int funcionariosIndustria = 625;
        double salarioFuncionarioIndustria = 10000.00;
        double custoProducaoItem = 42.75;
        double precoVendaItem = 75.00;

        //Dados Comercio
        double caixaComercio = 100000000.00;
        int funcionarioComercio = 250;
        double salarioFuncionarioComercio = 7500.00;
        double custoReposicaoEstoque = 75.00;
        double precoVendaItemComercio = 203.00;

        //VAriaveis de controle de tempo
        int totalMeses = 0;
        int cicloGestao =  0;
        bool simulacaoAtiva = true;

        while (caixaComercio > 0 && caixaIndustria > 0)
        {
            totalMeses++;

            //Industria
            double brutoInd = funcionariosIndustria * salarioFuncionarioIndustria;
            double encargoInd = brutoInd * 0.61;
            double retencaoInd = brutoInd * 0.25;
            caixaIndustria -= (brutoInd + encargoInd);

            //Comercio
            double brutoCom = funcionarioComercio * salarioFuncionarioComercio;
            double encargosCom = brutoCom * 0.61;
            double retencaoCom = brutoCom * 0.25;
            caixaComercio -= (brutoCom + encargosCom);

            //Prefeitura (Paga e bolsas)
            double brutoPref = funcionariosPrefeitura * salarioFuncionarioPrefeitura;
            double totalBolsas = assistidosSocial * bolsaAuxilio;
            caixaPrefeitura -= (brutoPref + totalBolsas);

            //Consumo no comercio
            double sobraPopulacao = (brutoInd * 0.75) + (brutoInd * 0.75) + (brutoPref * 0.75) + totalBolsas;
            double impostoVendaCom = sobraPopulacao * 0.38;
            double receitaLiquidaCom = sobraPopulacao * 0.62;

            caixaComercio += receitaLiquidaCom;
            caixaPrefeitura += impostoVendaCom;

            //Resposição do estoque
            int totalItens = 2200;
            double custoCompraComercio = totalItens * 75.00;

            //Comercio compra da industria
            caixaComercio -= custoCompraComercio;

            //Industria produz e vende
            double impostoVendaInd = custoCompraComercio * 0.18;
            caixaIndustria += (custoCompraComercio - impostoVendaInd);
            caixaIndustria -= (totalItens * custoProducaoItem);
            caixaPrefeitura += impostoVendaInd;

            // Relatorio Mensal
            Console.WriteLine($"--- {totalMeses}---");
            Console.WriteLine($"Caixa Industria: {caixaIndustria:C}");
            Console.WriteLine($"Caixa Comércio: {caixaComercio:C}");
            Console.WriteLine($"Caixa Prefeitura: {caixaPrefeitura:C}");

            //Verificação de Interrupção
            if(caixaIndustria < (brutoInd + encargoInd) || caixaComercio < custoCompraComercio)
            {
                Console.WriteLine("\nSIMULAÇÃO INTERROMPIDA por falta de recursos operacionais.");
                break;
            }

            //Controle de gestao
            if (totalMeses % 48 == 0) cicloGestao++;
        
        }

        //relatorio final
        Console.WriteLine($"\nTotal de Meses: {totalMeses}");
        Console.WriteLine($"\nCiclos de Gestão: {cicloGestao}");
    }
}