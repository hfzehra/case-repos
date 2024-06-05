using NArchitecture.Core.Security.Attributes;

namespace Application.Features.FileDetails.Constants;

[OperationClaimConstants]
public static class FileDetailsOperationClaims
{
    private const string _section = "FileDetails";

    public const string Admin = $"{_section}.Admin";

    public const string Read = $"{_section}.Read";
    public const string Write = $"{_section}.Write";

    public const string Create = $"{_section}.Create";
    public const string Update = $"{_section}.Update";
    public const string Delete = $"{_section}.Delete";
}
