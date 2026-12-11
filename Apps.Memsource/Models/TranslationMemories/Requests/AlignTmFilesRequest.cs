using Apps.PhraseTMS.DataSourceHandlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Files;

namespace Apps.PhraseTMS.Models.TranslationMemories.Requests;

public class AlignTmFilesRequest
{
    [Display("Translation memory ID")]
    [DataSource(typeof(TmDataHandler))]
    public string TranslationMemoryUId { get; set; } = string.Empty;

    [Display("Source file", Description = "File in the source language of the translation memory")]
    public FileReference SourceFile { get; set; } = null!;

    [Display("Target file", Description = "Translation of the source file")]
    public FileReference TargetFile { get; set; } = null!;

    [Display("Target language", Description = "Language of the target file, e.g. de or fr-FR")]
    [DataSource(typeof(LanguageDataHandler))]
    public string TargetLanguage { get; set; } = string.Empty;

    [Display("Source segmentation rule ID", Description = "Optional segmentation rule UID for the source file")]
    public string? SourceSegmentationRuleUId { get; set; }

    [Display("Target segmentation rule ID", Description = "Optional segmentation rule UID for the target file")]
    public string? TargetSegmentationRuleUId { get; set; }
}
