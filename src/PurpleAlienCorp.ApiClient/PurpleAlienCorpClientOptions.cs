using System.ComponentModel.DataAnnotations;
using PurpleAlienCorp.Shared;

namespace PurpleAlienCorp.ApiClient;

public sealed class PurpleAlienCorpClientOptions : IOptionsBase
{
    public static string ConfigSectionName => "PurpleAlienCorpClient";

    [Required]
    public string BaseUrl { get; set; } = null!;
}