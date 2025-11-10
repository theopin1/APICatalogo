using System.ComponentModel.DataAnnotations;

namespace APICatalogo.DTOs
{
    public class ProdutoDTOUpdateRequest : IValidatableObject
    {

        public float Estoque { get; set; }
        public DateTime DataCadastro { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (DataCadastro <= DateTime.Now.Date)
            {
                yield return new ValidationResult(
                    "A data de cadastro não pode ser menor ou igual a data atual",
                    new[] { nameof(DataCadastro) });
            }
        }
    }
}
