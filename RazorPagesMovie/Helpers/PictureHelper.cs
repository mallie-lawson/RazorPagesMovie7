namespace RazorPagesMovie.Helpers
{
    public class PictureHelper
    {
        public static string UploadNewImage(IWebHostEnvironment env, IFormFile file)
        {
            string guid = Guid.NewGuid().ToString();
            string ext = Path.GetExtension(file.FileName);
            string shortPath = Path.Combine("images\\Items", guid + ext);
            string path = Path.Combine(env.WebRootPath, shortPath);
            var dir = Path.GetDirectoryName(path);
            if (!Directory.Exists(dir))
            {
                _ = Directory.CreateDirectory(dir);
            }
            using (var fs = new FileStream(path, FileMode.Create))
            {
                file.CopyTo(fs);
            }
            shortPath = Path.Combine("\\", shortPath);
            return shortPath;
        }
    }
}
