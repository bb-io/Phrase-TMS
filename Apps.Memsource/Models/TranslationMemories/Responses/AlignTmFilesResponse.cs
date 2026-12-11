using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Files;

namespace Apps.PhraseTMS.Models.TranslationMemories.Responses;

public class AlignTmFilesResponse
{
    [Display("Aligned file", Description = "XLSX file with aligned segments. Use 'Import file into TM' to import it into a translation memory")]
    public FileReference File { get; set; } = null!;
}
