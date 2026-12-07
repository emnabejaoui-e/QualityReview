using Microsoft.AspNetCore.Mvc;
using SixLabors.ImageSharp;
using QualityReview.Models;
namespace QualityReview.Controllers;

public class InspectionsController : Controller
{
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
                Width = decodedImage.Width,
                Height = decodedImage.Height
            };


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