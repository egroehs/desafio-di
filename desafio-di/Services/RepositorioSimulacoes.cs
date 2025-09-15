using desafio_di.Models;

namespace desafio_di.Services
{
    public class RepositorioSimulacoes
    {
        public List<Simulacao> Simulacoes { get; private set; } = new List<Simulacao>();

        public void Salvar(Simulacao simulacao)
        {
            Simulacoes.Add(simulacao);
        }
    }
}
