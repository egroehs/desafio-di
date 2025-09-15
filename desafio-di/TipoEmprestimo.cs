using System.ComponentModel;
using System.Text.Json.Serialization;

namespace desafio_di
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum TipoEmprestimo
    {
        [Description("Pessoal")]
        Pessoal,
        [Description("Aposentado")]
        Aposentado,
    }
}
