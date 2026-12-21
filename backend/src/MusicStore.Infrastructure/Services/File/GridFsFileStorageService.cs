
using Microsoft.AspNetCore.Http;
using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Driver;
using MongoDB.Driver.GridFS;
using MusicStore.Application.Interface.File;
using MusicStore.Infrastructure.Persistence;

namespace MusicStore.Infrastructure.Services.File
{
    public class GridFsFileStorageService : IFileStorageService
    {
        private readonly GridFSBucket _bucket;

        public GridFsFileStorageService(MongoDbContext context)
        {
            _bucket = new GridFSBucket(context.Database);
        }

        public async Task DeleteAsync(string fileId)
        {
            if (!ObjectId.TryParse(fileId, out var objectId))
                throw new ArgumentException("Invalid file id.", nameof(fileId));

            await _bucket.DeleteAsync(objectId);
        }

        public async Task<(Stream Stream, string ContentType, string FileName)> GetFileAsync(string fileId)
        {
            if (!ObjectId.TryParse(fileId, out var objectId))
                throw new ArgumentException("Invalid file id.", nameof(fileId));

            var fileInfo = await _bucket.Find(
                Builders<GridFSFileInfo>.Filter.Eq(x => x.Id, objectId)
            ).FirstOrDefaultAsync();

            if (fileInfo == null)
                throw new FileNotFoundException("File not found.");

            var stream = await _bucket.OpenDownloadStreamAsync(
                objectId,
                new GridFSDownloadOptions
                {
                    Seekable = true
                }
            );

            var contentType = fileInfo.Metadata?.GetValue(
                "contentType",
                BsonValue.Create("application/octet-stream")
            ).AsString ?? "application/octet-stream";

            var fileName = fileInfo.Metadata?.GetValue(
                "fileName",
                BsonValue.Create(fileInfo.Filename)
            ).AsString ?? fileInfo.Filename;

            return (stream, contentType, fileName);
        }

        public async Task<string> UploadFileAsync(IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty.", nameof(file));

            await using var stream = file.OpenReadStream();

            var options = new GridFSUploadOptions
            {
                Metadata = new BsonDocument
                {
                    { "contentType", file.ContentType },
                    { "fileName", file.FileName }
                }
            };

            var fileId = await _bucket.UploadFromStreamAsync(
                file.FileName,
                stream,
                options
            );

            return fileId.ToString();
        }
    }
}
