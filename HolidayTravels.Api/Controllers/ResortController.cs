using HolidayTravels.Api.Models;
using HolidayTravels.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HolidayTravels.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ResortController : ControllerBase
{
    private readonly IResortService _resortService;
    private readonly IRoomService _roomService;
    private readonly IResortImageService _imageService;
    private readonly ILogger<ResortController> _logger;

    public ResortController(
        IResortService resortService,
        IRoomService roomService,
        IResortImageService imageService,
        ILogger<ResortController> logger)
    {
        _resortService = resortService;
        _roomService = roomService;
        _imageService = imageService;
        _logger = logger;
    }

    /// <summary>
    /// Create a new resort
    /// </summary>
    [HttpPost]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> CreateResort([FromBody] CreateResortRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<object>.ErrorResponse(
                "Invalid request",
                ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));
        }

        var result = await _resortService.CreateResortAsync(request);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return CreatedAtAction(nameof(GetResortById), new { id = result.Data!.Id }, result);
    }

    /// <summary>
    /// Get a resort by ID
    /// </summary>
    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetResortById(Guid id)
    {
        var result = await _resortService.GetResortByIdAsync(id);

        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Get all resorts
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAllResorts()
    {
        var result = await _resortService.GetAllResortsAsync();
        return Ok(result);
    }

    /// <summary>
    /// Search resorts by name, description, city, or country
    /// </summary>
    [HttpGet("search")]
    [AllowAnonymous]
    public async Task<IActionResult> SearchResorts([FromQuery] string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return BadRequest(ApiResponse<object>.ErrorResponse(
                "Search term is required",
                new List<string> { "Please provide a search term" }));
        }

        var result = await _resortService.SearchResortsAsync(searchTerm);
        return Ok(result);
    }

    /// <summary>
    /// Update a resort
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> UpdateResort(Guid id, [FromBody] UpdateResortRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<object>.ErrorResponse(
                "Invalid request",
                ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));
        }

        var result = await _resortService.UpdateResortAsync(id, request);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Delete a resort
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteResort(Guid id)
    {
        var result = await _resortService.DeleteResortAsync(id);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    // ========== ROOM ENDPOINTS ==========

    /// <summary>
    /// Create a new room for a resort
    /// </summary>
    [HttpPost("{resortId}/rooms")]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> CreateRoom(Guid resortId, [FromBody] CreateRoomRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<object>.ErrorResponse(
                "Invalid request",
                ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));
        }

        var result = await _roomService.CreateRoomAsync(resortId, request);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return CreatedAtAction(nameof(GetRoomById), new { resortId, roomId = result.Data!.Id }, result);
    }

    /// <summary>
    /// Get all rooms for a resort
    /// </summary>
    [HttpGet("{resortId}/rooms")]
    [AllowAnonymous]
    public async Task<IActionResult> GetRoomsByResortId(Guid resortId)
    {
        var result = await _roomService.GetRoomsByResortIdAsync(resortId);
        return Ok(result);
    }

    /// <summary>
    /// Get a specific room
    /// </summary>
    [HttpGet("{resortId}/rooms/{roomId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetRoomById(Guid resortId, Guid roomId)
    {
        var result = await _roomService.GetRoomByIdAsync(roomId);

        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Update a room
    /// </summary>
    [HttpPut("{resortId}/rooms/{roomId}")]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> UpdateRoom(Guid resortId, Guid roomId, [FromBody] UpdateRoomRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<object>.ErrorResponse(
                "Invalid request",
                ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));
        }

        var result = await _roomService.UpdateRoomAsync(roomId, request);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Delete a room
    /// </summary>
    [HttpDelete("{resortId}/rooms/{roomId}")]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> DeleteRoom(Guid resortId, Guid roomId)
    {
        var result = await _roomService.DeleteRoomAsync(roomId);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    // ========== IMAGE ENDPOINTS ==========

    /// <summary>
    /// Upload an image for a resort
    /// </summary>
    [HttpPost("{resortId}/images")]
    [Authorize(Roles = "Admin,Staff")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> UploadImage(Guid resortId, [FromForm] UploadResortImageRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<object>.ErrorResponse(
                "Invalid request",
                ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));
        }

        var result = await _imageService.UploadImageAsync(resortId, request);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return CreatedAtAction(nameof(GetImageById), new { resortId, imageId = result.Data!.Id }, result);
    }

    /// <summary>
    /// Get all images for a resort
    /// </summary>
    [HttpGet("{resortId}/images")]
    [AllowAnonymous]
    public async Task<IActionResult> GetImagesByResortId(Guid resortId)
    {
        var result = await _imageService.GetImagesByResortIdAsync(resortId);
        return Ok(result);
    }

    /// <summary>
    /// Get a specific image
    /// </summary>
    [HttpGet("{resortId}/images/{imageId}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetImageById(Guid resortId, Guid imageId)
    {
        var result = await _imageService.GetImageByIdAsync(imageId);

        if (!result.Success)
        {
            return NotFound(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Update image metadata
    /// </summary>
    [HttpPut("{resortId}/images/{imageId}")]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> UpdateImage(Guid resortId, Guid imageId, [FromBody] UpdateResortImageRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ApiResponse<object>.ErrorResponse(
                "Invalid request",
                ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList()));
        }

        var result = await _imageService.UpdateImageAsync(imageId, request);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Set an image as the primary image
    /// </summary>
    [HttpPut("{resortId}/images/{imageId}/set-primary")]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> SetPrimaryImage(Guid resortId, Guid imageId)
    {
        var result = await _imageService.SetPrimaryImageAsync(imageId);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Delete an image
    /// </summary>
    [HttpDelete("{resortId}/images/{imageId}")]
    [Authorize(Roles = "Admin,Staff")]
    public async Task<IActionResult> DeleteImage(Guid resortId, Guid imageId)
    {
        var result = await _imageService.DeleteImageAsync(imageId);

        if (!result.Success)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }
}
