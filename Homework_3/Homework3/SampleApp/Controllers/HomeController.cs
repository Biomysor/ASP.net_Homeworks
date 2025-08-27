using Microsoft.AspNetCore.Mvc;

namespace SampleApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }


        public async Task<IActionResult> DownloadFile()
        {
            // Посилання на файл в інтернеті
            string fileUrl = "https://lms.cbs.com.ua/pluginfile.php/18672/mod_folder/content/0/03.%20%D0%9A%D0%BE%D0%BD%D1%82%D1%80%D0%BE%D0%BB%D0%B5%D1%80%D0%B8%20%D1%82%D0%B0%20%D0%BC%D0%B5%D1%82%D0%BE%D0%B4%D0%B8%20%D0%B4%D1%96%D1%97.zip?forcedownload=1";

            using (var httpClient = new HttpClient())
            {
                // Завантажуємо файл у пам’ять
                var fileBytes = await httpClient.GetByteArrayAsync(fileUrl);

                // Ім’я файлу, яке запропонує браузер
                string fileName = "03. Контролери та методи дії.zip";

                // Повертаємо файл
                return File(fileBytes, "application/zip", fileName);
            }
        }
    }
}

