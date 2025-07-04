using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using Amazon.S3.Transfer;
using Amazon.Util;
using EFO.LD.Core.Interfaces;
using EFO.LD.Core.Models;
using System.Text;

namespace EFO.LD.Repositories.S3
{
    public class S3Repository : IFileRepository
    {
        IS3Settings _s3Settings;

        public S3Repository
            (
            IS3Settings s3Settings
            )
        {
            _s3Settings = s3Settings;
        }

        private IAmazonS3 CreateS3Client()
        {
            Console.WriteLine($"Settings:{_s3Settings.AWSRegion}");
            RegionEndpoint region = RegionEndpoint.GetBySystemName(_s3Settings.AWSRegion);
            IAmazonS3 client = null;

            if (!string.IsNullOrWhiteSpace(_s3Settings.AWSAccessKey) &&
                !string.IsNullOrWhiteSpace(_s3Settings.AWSSecretKey) &&
                !string.IsNullOrWhiteSpace(_s3Settings.AWSSessionToken))
            {
                client = new AmazonS3Client(_s3Settings.AWSAccessKey, _s3Settings.AWSSecretKey, _s3Settings.AWSSessionToken, region);
            }
            else
            {
                client = new AmazonS3Client(region);
            }

            return client;
        }

        private async Task EnsureBucket(IAmazonS3 s3client, string bucketName)
        {
            // NOTE: regions other than east-1 will throw an error if an attempt to recreate existing bucket
            // https://stackoverflow.com/questions/35356838/getting-error-bucketalreadyownedbyyou-your-previous-request-to-create-the-nam
            // https://docs.aws.amazon.com/AmazonS3/latest/API/ErrorResponses.html            
            if (!await s3client.DoesS3BucketExistAsync(bucketName))
            {
                await s3client.PutBucketAsync(bucketName);
            }
        }

        public async Task UploadFile(string directory, string externalKey, byte[] buffer)
        {
            try
            {
                var request = new TransferUtilityUploadRequest
                {
                    BucketName = $"{_s3Settings.BucketName}",
                    Key = $"{directory}/{externalKey}",
                    InputStream = new MemoryStream(buffer)
                };

                IAmazonS3 client = CreateS3Client();
                TransferUtility utility = new TransferUtility(client);
                await EnsureBucket(utility.S3Client, _s3Settings.BucketName);
                await utility.UploadAsync(request);
            }
            catch (AmazonS3Exception amazonS3Exception)
            {
                if
                    (
                        amazonS3Exception.ErrorCode != null &&
                        (
                            amazonS3Exception.ErrorCode.Equals("InvalidAccessKeyId") ||
                            amazonS3Exception.ErrorCode.Equals("InvalidSecurity")
                        )
                    )
                {
                    throw new Exception("Please check the provided AWS Credentials.");
                }
                else
                {
                    throw new Exception("An error occurred with the message " + amazonS3Exception.Message + " when writing an object");
                }
            }
            catch
            {
                throw;
            }
        }

        public async Task UploadFile(string bucketName, string directory, string externalKey, byte[] buffer)
        {
            try
            {
                string key = string.Empty;

                if(!string.IsNullOrWhiteSpace(directory))
                {
                    key = $"{directory}/{externalKey}";
                }
                else
                {
                    key = $"{externalKey}";
                }

                var request = new TransferUtilityUploadRequest
                {
                    BucketName = $"{bucketName}",
                    Key = key,
                    InputStream = new MemoryStream(buffer)
                };

                IAmazonS3 client = CreateS3Client();
                TransferUtility utility = new TransferUtility(client);
                await EnsureBucket(utility.S3Client, bucketName);
                await utility.UploadAsync(request);
            }
            catch (AmazonS3Exception amazonS3Exception)
            {
                if
                    (
                        amazonS3Exception.ErrorCode != null &&
                        (
                            amazonS3Exception.ErrorCode.Equals("InvalidAccessKeyId") ||
                            amazonS3Exception.ErrorCode.Equals("InvalidSecurity")
                        )
                    )
                {
                    throw new Exception("Please check the provided AWS Credentials.");
                }
                else
                {
                    throw new Exception("An error occurred with the message " + amazonS3Exception.Message + " when writing an object");
                }
            }
            catch
            {
                throw;
            }
        }

        public async Task<byte[]> DownloadFile(string externalKey)
        {
            return await DownloadFile(_s3Settings.BucketName, externalKey);
        }

        public async Task<byte[]> DownloadFile(string directory, string externalKey)
        {
            try
            {
                GetObjectRequest request = new GetObjectRequest
                {
                    BucketName = _s3Settings.BucketName,
                    Key = $"{directory}/{externalKey}"
                };

                IAmazonS3 client = CreateS3Client();
                GetObjectResponse response = await client.GetObjectAsync(request);

                using Stream responseStream = response.ResponseStream;
                byte[] buffer = new byte[16 * 1024];

                using MemoryStream ms = new MemoryStream();
                int read;
                while ((read = responseStream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    ms.Write(buffer, 0, read);
                }

                return ms.ToArray();
            }
            catch (AmazonS3Exception amazonS3Exception)
            {
                if
                    (
                        amazonS3Exception.ErrorCode != null &&
                        (
                            amazonS3Exception.ErrorCode.Equals("InvalidAccessKeyId") ||
                            amazonS3Exception.ErrorCode.Equals("InvalidSecurity")
                        )
                    )
                {
                    throw new Exception("Please check the provided AWS Credentials.");
                }
                else
                {
                    throw new Exception("An error occurred with the message " + amazonS3Exception.Message + " when writing an object");
                }
            }
        }

        public async Task<byte[]> DownloadFile(string bucketName, string key, bool isDynamicBucket)
        {
            try
            {
                GetObjectRequest request = new GetObjectRequest
                {
                    BucketName = bucketName,
                    Key = key
                };

                IAmazonS3 client = CreateS3Client();
                GetObjectResponse response = await client.GetObjectAsync(request);

                using Stream responseStream = response.ResponseStream;
                byte[] buffer = new byte[16 * 1024];

                using MemoryStream ms = new MemoryStream();
                int read;
                while ((read = responseStream.Read(buffer, 0, buffer.Length)) > 0)
                {
                    ms.Write(buffer, 0, read);
                }

                return ms.ToArray();
            }
            catch (AmazonS3Exception amazonS3Exception)
            {
                if
                    (
                        amazonS3Exception.ErrorCode != null &&
                        (
                            amazonS3Exception.ErrorCode.Equals("InvalidAccessKeyId") ||
                            amazonS3Exception.ErrorCode.Equals("InvalidSecurity")
                        )
                    )
                {
                    throw new Exception("Please check the provided AWS Credentials.");
                }
                else
                {
                    throw new Exception("An error occurred with the message " + amazonS3Exception.Message + " when writing an object");
                }
            }
        }

        private static readonly Encoding ContentDispositionHeaderEncoding = Encoding.GetEncoding("ISO-8859-1");

        public static string GetWebSafeFileName(string fileName)
        {
            fileName = AWSSDKUtils.UrlEncode(fileName, false);
            // We need to convert the file name to ISO-8859-1 due to browser compatibility problems with the Content-Disposition Header (see: https://stackoverflow.com/a/216777/1038611)
            var webSafeFileName = Encoding.Convert(Encoding.Unicode, ContentDispositionHeaderEncoding, Encoding.Unicode.GetBytes(fileName));

            // Furthermore, any characters not supported by ISO-8859-1 will be replaced by « ? », which is not an acceptable file name character. So we replace these as well.
            return ContentDispositionHeaderEncoding.GetString(webSafeFileName).Replace('?', '-');
        }

        public string GetPreSignedUrl(string s3Bucket, string directory, string externalKey, string contentType, string fileName, DateTime expiry)
        {
            try
            {
                string safeFileName = GetWebSafeFileName(fileName);

                var request = new GetPreSignedUrlRequest
                {
                    BucketName = $"{s3Bucket}",
                    Key = $"{directory}/{externalKey}"
                };
                request.ResponseHeaderOverrides.ContentType = contentType;
                request.ResponseHeaderOverrides.ContentDisposition = $"attachment; filename={safeFileName}";
                request.Expires = expiry;
             
                IAmazonS3 client = CreateS3Client();
                string url = client.GetPreSignedURL(request);
                return url;
            }
            catch (AmazonS3Exception amazonS3Exception)
            {
                if
                    (
                        amazonS3Exception.ErrorCode != null &&
                        (
                            amazonS3Exception.ErrorCode.Equals("InvalidAccessKeyId") ||
                            amazonS3Exception.ErrorCode.Equals("InvalidSecurity")
                        )
                    )
                {
                    throw new Exception("Please check the provided AWS Credentials.");
                }
                else
                {
                    throw new Exception("An error occurred with the message " + amazonS3Exception.Message + " when writing an object");
                }
            }
            catch
            {
                throw;
            }
        }

        public string GetPreSignedUrl(string directory, string externalKey, string contentType, string fileName, DateTime expiry)
        {
            return GetPreSignedUrl(_s3Settings.BucketName, directory, externalKey, contentType, fileName, expiry);
        }

        public async Task<string> UploadMultipart(string directory, string externalKey, string uploadId, int chunkIndex, int chunkMax, Stream stream, string prevETags)
        {
            var response = string.Empty;

            try
            {
                // Retreiving Previous ETags
                var eTags = new List<PartETag>();
                if (!string.IsNullOrEmpty(prevETags))
                    eTags = SetAllETags(prevETags).ToList();

                var _s3Client = CreateS3Client();
                var lastPart = ((chunkMax - chunkIndex) == 0);
                var partNumber = chunkIndex + 1;
                var bucketName = $"{_s3Settings.BucketName}{directory}";
                //using (var ms = new MemoryStream())
                //{
                stream.Position = 0;


                //Step 1: build and send a multi upload request
                if (chunkIndex == 0)
                {
                    var initiateRequest = new InitiateMultipartUploadRequest
                    {
                        BucketName = bucketName,
                        Key = externalKey
                    };

                    var initResponse = await _s3Client.InitiateMultipartUploadAsync(initiateRequest);
                    uploadId = initResponse.UploadId;
                }

                //Step 2: upload each chunk (this is run for every chunk unlike the other steps which are run once)
                var uploadRequest = new UploadPartRequest
                {
                    BucketName = bucketName,
                    Key = externalKey,
                    UploadId = uploadId,
                    PartNumber = partNumber,
                    InputStream = stream,
                    IsLastPart = lastPart,
                    PartSize = stream.Length
                };

                var uploadResponse = await _s3Client.UploadPartAsync(uploadRequest);


                //Step 3: build and send the multipart complete request
                if (lastPart)
                {
                    eTags.Add(new PartETag
                    {
                        PartNumber = partNumber,
                        ETag = uploadResponse.ETag
                    });

                    var completeRequest = new CompleteMultipartUploadRequest
                    {
                        BucketName = bucketName,
                        Key = externalKey,
                        UploadId = uploadId,
                        PartETags = eTags
                    };

                    var result = await _s3Client.CompleteMultipartUploadAsync(completeRequest);
                    //Set the uploadId and fileURLs with the response.
                    response = uploadRequest.UploadId + "|success|" + result.Location + "|";

                }
                else
                {
                    eTags.Add(new PartETag
                    {
                        PartNumber = partNumber,
                        ETag = uploadResponse.ETag
                    });

                    //Set the uploadId and eTags with the response
                    response = uploadRequest.UploadId + "|" + GetAllETags(eTags);
                }

                //}

            }
            catch (AmazonS3Exception amazonS3Exception)
            {
                if
                    (
                        amazonS3Exception.ErrorCode != null &&
                        (
                            amazonS3Exception.ErrorCode.Equals("InvalidAccessKeyId") ||
                            amazonS3Exception.ErrorCode.Equals("InvalidSecurity")
                        )
                    )
                {
                    throw new Exception("Please check the provided AWS Credentials.");
                }
                else
                {
                    throw new Exception("An error occurred with the message " + amazonS3Exception.Message + " when writing an object");
                }
            }
            catch (Exception ex)
            {
                throw (ex);
            }

            return response;
        }

        public async Task<List<FilesModel>> ListDirectoryObjects(string directory)
        {
            string bucketName = _s3Settings.BucketName;
            // to list out all the elements inside of a director [To know more][1]
            // string prefix = "testDirectory/";
            var _s3Client = CreateS3Client();

            ListObjectsV2Request request = new ListObjectsV2Request
            {
                BucketName = bucketName,
                Prefix = directory,
                StartAfter = directory
            };
            ListObjectsV2Response response = await _s3Client.ListObjectsV2Async(request);
            Console.WriteLine($"Bucket[{bucketName}], directory[{directory}]");

            var s3Objects = response.S3Objects.OrderByDescending(x => x.LastModified);
            var fileList = new List<FilesModel>();
            foreach (S3Object itemsInsideDirectory in s3Objects)
            {
                fileList.Add(new FilesModel
                {
                    Name = itemsInsideDirectory.Key,
                    CreatedDate = itemsInsideDirectory.LastModified
                });
            }
            return fileList;

        }

        private IList<PartETag> SetAllETags(string prevETags)
        {
            var partETags = new List<PartETag>();
            var splittedPrevETags = prevETags.Split(',');

            for (int i = 0; i < splittedPrevETags.Length; i++)
            {
                partETags.Add(new PartETag
                {
                    PartNumber = Int32.Parse(splittedPrevETags[i]),
                    ETag = splittedPrevETags[i + 1]
                });

                i += 1;
            }

            return partETags;
        }

        private static string GetAllETags(List<PartETag> newETags)
        {
            var newPartETags = "";
            var isNotFirstTag = false;

            foreach (var eTag in newETags)
            {
                newPartETags += ((isNotFirstTag) ? "," : "") + (eTag.PartNumber.ToString() + ',' + eTag.ETag);
                isNotFirstTag = true;
            }

            return newPartETags;
        }

        Task<List<FilesModel>> IFileRepository.ListDirectoryObjects(string directory)
        {
            throw new NotImplementedException();
        }
    }
}
