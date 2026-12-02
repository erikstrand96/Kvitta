using Infrastructure.Database.Models;

namespace Kvitta.Validation;

public interface IValuableValidator
{
    Dictionary<string, string[]> Validate(Valuable valuable);
}

public sealed class ValuableValidator : IValuableValidator
{
    public Dictionary<string, string[]> Validate(Valuable valuable)
    {
        var validationErrors = new Dictionary<string, string[]>();

        if (string.IsNullOrEmpty(valuable.Name))
        {
            validationErrors.Add(nameof(valuable.Name), ["Name is required."]);
        }
        else if (valuable.Name.Length > 25)
        {
            validationErrors.Add(nameof(valuable.Name), ["Name must be 25 characters or fewer."]);
        }

        if (valuable.Description?.Length > 255)
        {
            validationErrors.Add(nameof(valuable.Description), ["Description must be 255 characters or fewer."]);
        }

        return validationErrors;
    }
}