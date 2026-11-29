using Cars.Application.Features.Cars.AddCar;
using Cars.Application.Features.Cars.CarDetails;
using Cars.Application.Features.Cars.ListCars;
using Cars.Application.Features.Cars.RemoveCar;
using Cars.Application.Features.Cars.RemovePhoto;
using Cars.Application.Features.Cars.UpdateCar;
using Cars.Application.Features.Cars.UpdateFeatures;
using Cars.Application.Features.Cars.UploadPhoto;
using Cars.Contracts.Cars;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using IMediator = Cars.Application.Abstractions.Messaging.IMediator;

namespace Cars.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CarsController : ControllerBase
{
    private readonly IWebHostEnvironment _environment;

    private readonly ISender _mediator;
    
    public CarsController(ISender mediator, IWebHostEnvironment environment)
    {
        _mediator = mediator;
        _environment = environment;
    }
    
    [HttpGet]
    public async Task<IActionResult> GetCars()
    {
        var query = new ListCarsQuery();
        var response = await _mediator.Send(query);
        if (response.IsSuccess)
        {
            return Ok(response.Value);
        }
        else
        {
            return StatusCode(StatusCodes.Status500InternalServerError, response.Error);
        }
    }
    
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetCarById([FromRoute] string id)
    {
        var query = new GetCarDetailsQuery(Guid.Parse(id));
        var response = await _mediator.Send(query);
        if (response.IsSuccess)
        {
            return Ok(response.Value);
        }
        else
        {
            return NotFound(response.Error);
        }
    }
    
    [HttpPost]
    public async Task<IActionResult> AddCar([FromBody] AddCarRequest request)
    {
        var addCarCommand = new AddCarCommand(
            request.Brand,
            request.Model,
            request.DoorsNumber,
            request.LuggageCapacity,
            request.EngineCapacity,
            request.FuelType,
            request.ProductionDate,
            request.AverageFuelConsumption
        );
        var response = await _mediator.Send(addCarCommand);
        if (response.IsSuccess)
        {
            var createdCar = response.Value
                ?? throw new InvalidOperationException("Dodany samochód nie zawiera identyfikatora.");
            return CreatedAtAction(
                nameof(GetCarById),
                new { id = createdCar.id },
                createdCar
            );
        }
        else
        {
            return StatusCode(StatusCodes.Status500InternalServerError, response.Error);
        }
    }
    
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateCar([FromRoute] string id, [FromBody] UpdateCarRequest request)
    {
        var updateCarCommand = new UpdateCarCommand(
            Guid.Parse(id),
            request.Brand,
            request.Model,
            request.DoorsNumber,
            request.LuggageCapacity,
            request.EngineCapacity,
            request.FuelType,
            request.ProductionDate,
            request.AverageFuelConsumption
        );
            
        var response = await _mediator.Send(updateCarCommand);
        if (response.IsSuccess)
        {
            return NoContent();
        }
        else
        {
            return StatusCode(StatusCodes.Status500InternalServerError, response.Error);
        }
    }
    
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteCar([FromRoute] string id)
    {
        var deleteCarCommand = new RemoveCarCommand(Guid.Parse(id));
        var response = await _mediator.Send(deleteCarCommand);
        if (response.IsSuccess)
        {
            return NoContent();
        }
        else
        {
            return StatusCode(StatusCodes.Status500InternalServerError, response.Error);
        }
    }
    

    [HttpPut("{id:guid}/features")]
    public async Task<IActionResult> UpdateCarFeatures([FromRoute] string id, [FromBody] UpdateFeaturesRequest request)
    {
        var updateCarFeaturesCommand = new UpdateFeaturesCommand(
            Guid.Parse(id),
            request.Features
        );
        
        var response = await _mediator.Send(updateCarFeaturesCommand);
        if (response.IsSuccess)
        {
            return NoContent();
        }
        else
        {
            return StatusCode(StatusCodes.Status500InternalServerError, response.Error);
        }
    }
    
    [HttpPost("{id:guid}/photos")]
    public async Task<IActionResult> UploadCarPhoto([FromRoute] Guid id, IFormFile file)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest("Nie przesłano pliku.");
        }
        var allowedExtensions = new[]
        {
            ".jpg",
            ".jpeg",
            ".png",
            ".webp",
        };
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!allowedExtensions.Contains(extension))
        {
            return BadRequest("Dozwolone są tylko pliki JPG, JPEG, PNG i WebP.");
        }
        var fileName = $"{Guid.NewGuid()}{extension}";
        var webRootPath = _environment.WebRootPath ?? Path.Combine(
            Directory.GetCurrentDirectory(), "wwwroot");
        var uploadDirectory = Path.Combine(webRootPath, "uploads", "cars");
        Directory.CreateDirectory(uploadDirectory);
        var filePath = Path.Combine(uploadDirectory, fileName);
        await using (var stream = System.IO.File.Create(filePath))
        {
            await file.CopyToAsync(stream);
        }
        var url = $"{Request.Scheme}://{Request.Host}/uploads/cars/{fileName}";
        
        var command = new UploadPhotoCommand(
            id,
            fileName,
            url
        );
        
        var result = await _mediator.Send(command);
        if (result.IsSuccess)
        {
            return Created(result.Value.Url, result.Value);
        }
        else
        {
            System.IO.File.Delete(filePath);
            return NotFound();
        }
    }
    
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:guid}/photos/{photoId:guid}")]
    public async Task<IActionResult> DeletePhoto([FromRoute] Guid id, [FromRoute] Guid photoId)
    {
        var command = new RemovePhotoCommand(id, photoId);
        var result = await _mediator.Send(command);
        if (!result.IsSuccess)
        {
            return NotFound();
        }

        var fileName = result.Value.fileName;
        
        var webRootPath = _environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory
            (), "wwwroot");
        var filePath = Path.Combine( webRootPath, "uploads", "cars", fileName);
        if (System.IO.File.Exists(filePath))
        {
            System.IO.File.Delete(filePath);
        }
        return NoContent();
    }
}