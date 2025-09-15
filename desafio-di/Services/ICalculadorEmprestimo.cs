namespace desafio_di.Services
{
    public interface ICalculadorEmprestimo
    {
        (int, decimal) Calcular(decimal valorDesejado);
    }
}
