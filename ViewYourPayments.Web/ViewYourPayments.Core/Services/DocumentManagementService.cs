using CsvHelper.Linq;
using ViewYourPayments.Core.Interfaces.Services;

namespace ViewYourPayments.Core.Services
{
    public class DocumentManagementService : IDocumentManagementService
    {
        public byte[] TransformRecordsToCsvBytes<T>(IEnumerable<T> records)
        {
            if (records == null) return [];
            using var memoryStream = new MemoryStream();
            records.WriteCsv(memoryStream);

            return memoryStream.ToArray();
        }
    }
}
