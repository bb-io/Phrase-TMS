using Blackbird.Applications.Sdk.Common;

namespace Apps.PhraseTMS.Models.TranslationMemories.Requests;

public class ImportTmFileQuery
{
    [Display("Strict language matching")] public bool? StrictLangMatching { get; set; }

    [Display("Strip native codes")] public bool? StripNativeCodes { get; set; }

    [Display("Exclude not confirmed segments")] public bool? ExcludeNotConfirmedSegments { get; set; }
}