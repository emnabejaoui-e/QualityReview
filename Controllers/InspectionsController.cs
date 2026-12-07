using Microsoft.AspNetCore.Mvc;
using SixLabors.ImageSharp;
using QualityReview.Models;
using QualityReview.Data;
namespace QualityReview.Controllers;

public class InspectionsController : Controller
{
    private readonly ApplicationDbContext _dbContext;

    public InspectionsController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(IFormFile? image)
    {
        if (image == null || image.Length == 0)
        {
            ViewBag.Message = "Please select an image to upload.";
            return View();
        }

        try
        {
            using var stream = image.OpenReadStream();
            using var decodedImage = Image.Load(stream);

            var storedFileName = $"{Guid.NewGuid()}.png";
            var savePath = Path.Combine(Directory.GetCurrentDirectory(), "uploads", storedFileName);
            decodedImage.SaveAsPng(savePath);

            var inspection = new Inspection
            {
                FileName = image.FileName,
                StoredFileName = storedFileName,
                Width = decodedImage.Width,
                Height = decodedImage.Height
            };
            _dbContext.Inspections.Add(inspection);
            _dbContext.SaveChanges();


            ViewBag.Message = $"Image received: {image.FileName} ({decodedImage.Width}x{decodedImage.Height})";
        }
        catch (UnknownImageFormatException)
        {
            ViewBag.Message = "Please upload a valid image.";
        }
        catch (InvalidImageContentException)
        {
            ViewBag.Message = "Please upload a valid image.";
        }

        return View();
    }
}