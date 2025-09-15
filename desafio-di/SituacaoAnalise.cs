using System.ComponentModel;
using System.Text.Json.Serialization;

namespace desafio_di
{
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum SituacaoAnalise
    {
        [Description("Aprovado")]
        Aprovado,
        [Description("Reprovado")]
        Reprovado,
    }
}
