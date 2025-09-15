using desafio_di.Models;
using desafio_di.Services;

namespace desafio_di
{
    public class Etapa1Preparacao
    {
        private readonly ServicoSimulacao servicoSimulacao;

        public Etapa1Preparacao(ServicoSimulacao servicoSimulacao)
        {
            this.servicoSimulacao = servicoSimulacao;
        }

        public void Executar(SolicitacaoSimulacao solicitacaoSimulacao)
        {
            servicoSimulacao.ResultadoSimulacao.Nome = solicitacaoSimulacao.Nome;
            servicoSimulacao.ResultadoSimulacao.Idade = solicitacaoSimulacao.Idade;
            servicoSimulacao.ResultadoSimulacao.Emprego = solicitacaoSimulacao.Emprego;
            servicoSimulacao.ResultadoSimulacao.Renda = solicitacaoSimulacao.Renda;
            servicoSimulacao.ResultadoSimulacao.Tipo = solicitacaoSimulacao.Tipo;
            servicoSimulacao.ResultadoSimulacao.ValorDesejado = solicitacaoSimulacao.ValorDesejado;
        }
    }
}
