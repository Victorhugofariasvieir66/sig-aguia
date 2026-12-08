
namespace SigAguia.Application.Cargos.ListarCargos
{
    public class CargoDto
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
    }
}
