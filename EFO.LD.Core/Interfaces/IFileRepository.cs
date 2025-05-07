using EFO.LD.Core.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace EFO.LD.Core.Interfaces
{
    public interface IFileRepository
    {
        Task UploadFile(string directory, string externalKey, byte[] buffer);
        Task UploadFile(string bucketName, string directory, string externalKey, byte[] buffer);
        Task<byte[]> DownloadFile(string directory, string externalKey);
        Task<byte[]> DownloadFile(string externalKey);
        Task<byte[]> DownloadFile(string bucketName, string key, bool isDynamicBucket);
        string GetPreSignedUrl(string directory, string externalKey, string contentType, string fileName, DateTime expiry);
        string GetPreSignedUrl(string s3Bucket, string directory, string externalKey, string contentType, string fileName, DateTime expiry);

        /// <summary>
        /// This is meant to be used inside a loop where the main file is also being chunked
        /// </summary>
        /// <param name="directory"></param>
        /// <param name="externalKey"></param>
        /// <param name="uploadId"></param>
        /// <param name="chunkIndex">file part index when divided</param>
        /// <param name="chunkMax">chunk count</param>
        /// <param name="stream"></param>
        /// <param name="prevETags"></param>
        /// <returns></returns>
        Task<string> UploadMultipart(string directory, string externalKey, string uploadId, int chunkIndex, int chunkMax, Stream stream, string prevETags);

        Task<List<FilesModel>> ListDirectoryObjects(string directory);
    }
}
