using desafio_di.Services;

namespace desafio_di
{
    public class Etapa4Conclusao
    {
        private readonly ServicoSimulacao servicoSimulacao;
        private readonly IEnumerable<ICalculadorEmprestimo> calculadorEmprestimo;
        private readonly RepositorioSimulacoes repositorioSimulacoes;

        public Etapa4Conclusao(
          ServicoSimulacao servicoSimulacao,
          IEnumerable<ICalculadorEmprestimo> calculadorEmprestimo,
          RepositorioSimulacoes repositorioSimulacoes
        )
        {
            this.servicoSimulacao = servicoSimulacao;
            this.calculadorEmprestimo = calculadorEmprestimo;
            this.repositorioSimulacoes = repositorioSimulacoes;
        }

        public void Executar()
        {
            if (servicoSimulacao.ResultadoSimulacao.ResultadoAnaliseDeRisco == SituacaoAnalise.Aprovado)
            {
                var tipo = servicoSimulacao.ResultadoSimulacao.Tipo;
                ICalculadorEmprestimo calculador = tipo switch
                {
                    TipoEmprestimo.Pessoal => calculadorEmprestimo.OfType<CalculadorEmprestimoPessoal>().First(),
                    TipoEmprestimo.Aposentado => calculadorEmprestimo.OfType<CalculadorEmprestimoAposentado>().First(),
                    _ => throw new InvalidOperationException("Tipo de empréstimo inválido")
                };

                (int numeroParcelas, decimal valorParcela) = calculador.Calcular(servicoSimulacao.ResultadoSimulacao.ValorDesejado);

                servicoSimulacao.ResultadoSimulacao.NumeroParcelas = numeroParcelas;
                servicoSimulacao.ResultadoSimulacao.ValorParcela = valorParcela;
            }

            repositorioSimulacoes.Salvar(servicoSimulacao.ResultadoSimulacao);
        }
    }
}
