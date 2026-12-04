using Blackbird.Applications.Sdk.Common;
using Newtonsoft.Json;

namespace Apps.PhraseTMS.Dtos.Analysis;

public class Matches
{
    [Display("Match 0")]
    [JsonProperty("match0", NullValueHandling = NullValueHandling.Ignore)]
    public Match Match0 { get; set; } = new();

    [Display("Match 50")]
    [JsonProperty("match50", NullValueHandling = NullValueHandling.Ignore)]
    public Match Match50 { get; set; } = new();

    [Display("Match 75")]
    [JsonProperty("match75", NullValueHandling = NullValueHandling.Ignore)]
    public Match Match75 { get; set; } = new();

    [Display("Match 85")]
    [JsonProperty("match85", NullValueHandling = NullValueHandling.Ignore)]
    public Match Match85 { get; set; } = new();

    [Display("Match 95")]
    [JsonProperty("match95", NullValueHandling = NullValueHandling.Ignore)]
    public Match Match95 { get; set; } = new();

    [Display("Match 100")]
    [JsonProperty("match100", NullValueHandling = NullValueHandling.Ignore)]
    public Match Match100 { get; set; } = new();
}