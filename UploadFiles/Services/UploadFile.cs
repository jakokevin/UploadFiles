using UploadFiles.Models;
using UploadFiles.Services.Interfaces;

namespace UploadFiles.Services
{
    public class UploadFile : IUploadFile
    {
        private readonly FilestoreContext _context;
        private readonly MemoryStream _stream;

        public UploadFile(FilestoreContext context, MemoryStream stream)
        {
            _context = context;
            _stream = stream;
        }

        public async Task<object> DownloadAsync(Guid id)
        {
            try
            {
                var file = await _context.Files.FindAsync(id);

                if (file is null) 
                {
                    return new { message = "Sikertelen lekérés" };
                }

                return file;
            }
            catch (Exception ex)
            {
                return new { message = ex.Message };
            }
        }

        public async Task<object> UploadAsync(IFormFile formFile)
        {
            try
            {
                if (formFile != null || formFile.Length != 0)
                {
                    await formFile.CopyToAsync(_stream);

                    var file = new UploadFiles.Models.File 
                    { 
                        Id = Guid.NewGuid(),
                        FileData = _stream.ToArray(),
                        FileName = formFile.FileName,
                        ContentType = formFile.ContentType,
                        RegTime = DateTime.Now
                       
                    };

                    await _context.Files.AddAsync(file);
                    await _context.SaveChangesAsync();

                    return new { message = "Sikeres feltöltés"};
                }

                return new { message = "Sikertelen feltöltés" };
            }
            catch (Exception ex)
            {
                return new { message = ex.Message };
            }
        }
    }
}
