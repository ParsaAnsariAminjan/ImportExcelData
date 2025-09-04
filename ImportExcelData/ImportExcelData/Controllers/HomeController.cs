using Microsoft.AspNetCore.Mvc;
using ImportExcelData.Models;
using ExcelDataReader;

using System.Text;

namespace ImportExcelData.Controllers;

public class HomeController : Controller
{

    [HttpGet]
    public IActionResult Index(List<Student> students = null)
    {
        if (students == null)
        {
            students = new List<Student>();
        }

        return View(students);
    }

    [HttpPost]
    public IActionResult Index(IFormFile excelFile)
    {
          //گرفتن مسیر ذخیره سازی
            string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", excelFile.FileName);
            //ذخیره کردن فایل
            using (var stream = System.IO.File.Create(path))
            {
                excelFile.CopyTo(stream);
                stream.Close();
                var data = ReadData(excelFile.FileName);

                return View(data);

            }




    }

    //خوندن دیتا از فایل ذخیره شده
    private List<Student> ReadData(string fName)
    {
        string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", fName);
        using (var stream = System.IO.File.Open(path, FileMode.Open, FileAccess.Read))
        {
            //انکد کردن فایل برای خوندن
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            List<Student> resualt = new List<Student>();
            using (var reader = ExcelReaderFactory.CreateReader(stream))
            {
                reader.Read();
                //چک کردن ستون منحصر بفرد فایل مثل آیدی
                if (reader.GetValue(0).ToString() == "Student ID")
                {
                    while (reader.Read())
                    {
                        resualt.Add(new Student()
                        {
                            StudentId = int.Parse(reader.GetValue(0).ToString()),
                            Name = reader.GetValue(1).ToString(),
                            Grade = int.Parse(reader.GetValue(2).ToString()),
                        });

                    }
                }
                return resualt;
            }
        }
    }

}

