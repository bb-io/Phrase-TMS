using Apps.PhraseTMS.DataSourceHandlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Files;


namespace Apps.PhraseTMS.Models.TranslationMemories.Requests;

public class ImportTmFileRequest
{
    [Display("Translation memory ID")]
    [DataSource(typeof(TmDataHandler))]
    public string TranslationMemoryUId { get; set; }

    [Display("File", Description = "TMX, XLIFF, MXLIFF or Excel (XLSX/XLS) file")]
    public FileReference File { get; set; }
}