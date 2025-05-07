using Amazon.Lambda.Core;
using Amazon.Lambda.S3Events;
using AutoMapper;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using EFO.LD.Core.Dto;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Settings;
using EFO.LD.Lambda.Base;
using Stripe.Tax;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static Amazon.Lambda.SQSEvents.SQSEvent;

namespace EFO.LD.Handlers.LeadReprocessed.Handlers
{

    public interface ILeadReprocessingHandler : IHandler
    {
        Task Handle(S3Event.S3EventNotificationRecord record, ILambdaContext context, Func<string, string> resetAlarm);
    }

    public class LeadReprocessingHandler : ILeadReprocessingHandler
    {
        IMapper _mapper;
        EfoSettings _efoSettings;

        private readonly IFileRepository _s3Repository;
        private readonly ILeadReprocessingRepository _leadReprocessingRepository;
        public LeadReprocessingHandler(
            IMapper mapper, 
            EfoSettings efoSettings,
            IFileRepository s3Repository,
            ILeadReprocessingRepository leadReprocessingRepository)
        {
            _mapper = mapper;
            _efoSettings = efoSettings;
            _s3Repository = s3Repository;
            _leadReprocessingRepository = leadReprocessingRepository;
        }

        public Task Handle(S3Event.S3EventNotificationRecord record, ILambdaContext context, Func<string, string> resetAlarm)
        {
            Console.WriteLine($"{MethodBase.GetCurrentMethod().Name} - Start processing records.");

            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();

            var bucketName = record.S3.Bucket.Name;
            var key = record.S3.Object.Key;

            try
            {
                var file = _s3Repository.DownloadFile(bucketName, key, true).GetAwaiter().GetResult();

                //var file = File.ReadAllBytes("C:\\Users\\Ryan.Juanir\\Desktop\\test.xlsx");

                if (file != null && file.Length > 0)
                {
                    var reportFileStream = new MemoryStream(0);
                    reportFileStream.Write(file, 0, file.Length);

                    Console.WriteLine($"{MethodBase.GetCurrentMethod().Name} - Start mapping records.");

                    var records = this.MapFileRecords(bucketName, key, reportFileStream);

                    reportFileStream.Flush();
                    reportFileStream.Close();
                    reportFileStream.Dispose();

                    if (records.Any())
                    {
                        var leads = _leadReprocessingRepository.AddRecords(records);

                        if (leads.Any())
                        {
                            Console.WriteLine($"{MethodBase.GetCurrentMethod().Name} - Successfully added total records: {leads.Count()}");
                        }
                        else
                        {
                            Console.WriteLine($"{MethodBase.GetCurrentMethod().Name} - Error on adding records.");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"{MethodBase.GetCurrentMethod().Name} - No records map.");
                    }
                }
                else
                {
                    Console.WriteLine($"{MethodBase.GetCurrentMethod().Name} - File don't exist. Filename: {key}");
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine($"{MethodBase.GetCurrentMethod().Name} - Error: {ex}");
            }

            TimeSpan ts = stopWatch.Elapsed;

            stopWatch.Stop();

            // Format and display the TimeSpan value
            string elapsedTime = String.Format("{0:00}:{1:00}:{2:00}.{3:00}", ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds / 10);

            Console.WriteLine($"{MethodBase.GetCurrentMethod().Name} - Done Processing Lead Reprocessing: {elapsedTime}");

            return Task.CompletedTask;
        }

        public IEnumerable<LeadReprocessingDto> MapFileRecords(string bucketName, string fileName, MemoryStream reportFileStream)
        {
            IEnumerable<LeadReprocessingDto> response = Enumerable.Empty<LeadReprocessingDto>();

            // Open Default Template
            using (SpreadsheetDocument document = SpreadsheetDocument.Open(reportFileStream, true))
            {
                WorkbookPart wbPart = document.WorkbookPart;

                // Get the sheet name 
                var sheetName = wbPart.Workbook.Descendants<Sheet>().FirstOrDefault();

                // Find the sheet with the supplied name, and then use that 
                // Sheet object to retrieve a reference to the first worksheet.
                Sheet theSheet = wbPart.Workbook.Descendants<Sheet>().Where(s => s.Name.InnerText == sheetName.Name).FirstOrDefault();

                // Throw an exception if there is no sheet.
                if (theSheet == null)
                {
                    Console.WriteLine($"{MethodBase.GetCurrentMethod().Name} - Sheet name don't exist: in the Default Template");
                }

                // Retrieve a reference to the worksheet part.
                WorksheetPart wsPart = (WorksheetPart)(wbPart.GetPartById(theSheet.Id));

                var rows = wsPart.Worksheet.Descendants<Row>().ToList();

                string cellValue = string.Empty;

                SharedStringTable sharedStringTable = document.WorkbookPart.SharedStringTablePart.SharedStringTable;

                IEnumerable<SheetData> sheetData = wsPart.Worksheet.Elements<SheetData>();

                int rowCounter = 1;

                var headerList = new Dictionary<string, string>();

                var leadReprocessingList = new List<LeadReprocessingDto>();

                // Read each row
                foreach (Row row in rows)
                {

                    int columnCounter = 1;

                    int totalCellCount = row.Elements<Cell>().Count() + 1;

                    var columnContent = new Dictionary<int, object>();

                    var record = new LeadReprocessingDto();

                    // Read each cell
                    foreach (Cell cell in row.Elements<Cell>())
                    {

                        string headerReference = string.Empty;

                        string cellConvertedValue = string.Empty;

                        var stringTable = wbPart.GetPartsOfType<SharedStringTablePart>().FirstOrDefault();

                        cellConvertedValue = GetSharedTableCellValue(stringTable, cell);

                        if (rowCounter == 1)
                        {
                            // for header mapping

                            headerReference = cell.CellReference.InnerText;

                            headerList.Add(string.Concat(headerReference.Where(char.IsLetter)), cellConvertedValue);
                        }
                        else
                        {
                            var headerMapping = string.Concat(cell.CellReference.InnerText.Where(char.IsLetter));

                            var recordDataMap = headerList[headerMapping];

                            if ("email" == recordDataMap.ToLower())
                            {

                                record.Email = cellConvertedValue;
                            }

                            else if ("campaign_id" == recordDataMap.ToLower())
                            {

                                record.CampaignId = Int32.Parse(cellConvertedValue);
                            }

                            else if ("form_id" == recordDataMap.ToLower())
                            {

                                record.FormId = Int32.Parse(cellConvertedValue);
                            }

                            else if ("publisher_created_date__c" == recordDataMap.ToLower())
                            {
                                var theDate = DateTime.FromOADate(Double.Parse(cellConvertedValue));

                                record.PublisherCreatedDate = theDate;
                            }

                            else if ("link_url" == recordDataMap.ToLower())
                            {

                                record.LinkUrl = cellConvertedValue;
                            }

                            else if ("cq1_response" == recordDataMap.ToLower())
                            {

                                record.Cq1Response = cellConvertedValue;
                            }

                            else if ("cq2_response" == recordDataMap.ToLower())
                            {

                                record.Cq2Response = cellConvertedValue;
                            }

                            else if ("is_wordpress_record" == recordDataMap.ToLower())
                            {

                                record.IsWordpressRecord = cellConvertedValue == "0" ? false : true;
                            }

                            else
                            {
                                Console.WriteLine($"{MethodBase.GetCurrentMethod().Name} - Header don't exist in the Default Template. HeaderName: {recordDataMap}");

                            }

                            columnCounter++;

                            if (columnCounter == totalCellCount)
                            {
                                record.IsDeleted = false;
                                record.IsReprocessed = false;
                                record.CreatedBy = 1;
                                record.CreatedOn = DateTime.UtcNow;
                                record.UpdatedBy = 1;
                                record.UpdatedOn = DateTime.UtcNow;
                                record.FilePath = fileName;
                            }
                        }
                    }

                    if (rowCounter > 1)
                    {
                        // skip adding the header
                        leadReprocessingList.Add(record);
                    }

                    rowCounter++;
                }

                response = leadReprocessingList;

                Console.WriteLine($"{MethodBase.GetCurrentMethod().Name} - Done processing all records. Filename: {fileName}");
            }

            return response;
        }

        public string GetSharedTableCellValue(SharedStringTablePart sharedStringTable, Cell cell)
        {
            if (!string.IsNullOrEmpty(cell.InnerText))
            {
                string value = cell.CellValue == null ? cell.InnerText : cell.CellValue.InnerText;

                if (cell.DataType != null && cell.DataType.Value == CellValues.SharedString)
                {
                    return sharedStringTable.SharedStringTable.ElementAt(int.Parse(value)).InnerText;
                }
                else
                {
                    return value;
                }
            }
            else
            {
                return string.Empty;
            }

        }
    }
}
