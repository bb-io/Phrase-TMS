using Blackbird.Applications.Sdk.Common;
using Newtonsoft.Json;

namespace Apps.PhraseTMS.Dtos.Analysis;

public class TranslationMemoryMatches : Matches
{
    [Display("Match 101")]
    [JsonProperty("match101", NullValueHandling = NullValueHandling.Ignore)]
    public Match Match101 { get; set; } = new();
}