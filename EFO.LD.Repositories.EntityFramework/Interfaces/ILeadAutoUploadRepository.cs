using EFO.LD.Core.Dto;
using EFO.LD.Core.Enums;
using EFO.LD.Repositories.EntityFramework.Entities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;


namespace EFO.LD.Repositories.EntityFramework.Interfaces
{
    public interface ILeadAutoUploadRepository
    {
        LeadAutoUploadDto UpsertUploadHeader(LeadAutoUploadDto dto);
        void AddUploadRecord(LeadAutoUploadRecordsDto dto);        
        
        LeadAutoUploadDto GetUpload(int id);
        List<LeadAutoUploadRecordsDto> GetUploadRecords(Expression<Func<LeadAutoUploadRecords, bool>> exppression);
        List<LeadAutoUploadDto> GetUploadHeaderRecords(Expression<Func<LeadAutoUpload, bool>> exppression);
        
        List<UploadedConvertrFileRecordsDto> GetConvertrFileRecords(Expression<Func<UploadedConvertrFileRecords, bool>> exppression);      
    }
}
