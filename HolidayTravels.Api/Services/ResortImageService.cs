using HolidayTravels.Api.Models;
using HolidayTravels.Data.Models;
using HolidayTravels.Data.Repositories;

namespace HolidayTravels.Api.Services;

public class ResortImageService : IResortImageService
{
    private readonly IResortImageRepository _imageRepository;
    private readonly IResortRepository _resortRepository;
    private readonly IFileStorageService _fileStorageService;
    private readonly ILogger<ResortImageService> _logger;
    private readonly long _maxFileSize = 5 * 1024 * 1024; // 5MB
    private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

    public ResortImageService(
        IResortImageRepository imageRepository,
        IResortRepository resortRepository,
        IFileStorageService fileStorageService,
        ILogger<ResortImageService> logger)
    {
        _imageRepository = imageRepository;
        _resortRepository = resortRepository;
        _fileStorageService = fileStorageService;
        _logger = logger;
    }

    public async Task<ApiResponse<ResortImageResponse>> UploadImageAsync(Guid resortId, UploadResortImageRequest request)
    {
        try
        {
            // Verify resort exists
            if (!await _resortRepository.ResortExistsAsync(resortId))
            {
                return ApiResponse<ResortImageResponse>.ErrorResponse(
                    "Resort not found",
                    new List<string> { $"No resort found with ID {resortId}" });
            }

            // Validate file
            var validationErrors = ValidateImage(request.Image);
            if (validationErrors.Any())
            {
                return ApiResponse<ResortImageResponse>.ErrorResponse(
                    "Invalid image file",
                    validationErrors);
            }

            // If this should be primary, unset other primary images
            if (request.IsPrimary)
            {
                await UnsetPrimaryImagesAsync(resortId);
            }

            // Save file
            string storagePath;
            using (var stream = request.Image.OpenReadStream())
            {
                storagePath = await _fileStorageService.SaveFileAsync(
                    stream,
                    request.Image.FileName,
                    request.Image.ContentType);
            }

            // Create database record
            var image = new ResortImage
            {
                Id = Guid.NewGuid(),
                ResortId = resortId,
                FileName = request.Image.FileName,
                ContentType = request.Image.ContentType,
                FileSize = (int)request.Image.Length,
                StoragePath = storagePath,
                IsPrimary = request.IsPrimary,
                SortOrder = request.SortOrder,
                CreatedOn = DateTime.UtcNow
            };

            await _imageRepository.AddAsync(image);

            var response = MapToImageResponse(image);
            return ApiResponse<ResortImageResponse>.SuccessResponse(response, "Image uploaded successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error uploading image for resort {ResortId}", resortId);
            return ApiResponse<ResortImageResponse>.ErrorResponse(
                "Failed to upload image",
                new List<string> { ex.Message });
        }
    }

    public async Task<ApiResponse<ResortImageResponse>> GetImageByIdAsync(Guid id)
    {
        try
        {
            var image = await _imageRepository.GetByIdAsync(id);
            
            if (image == null)
            {
                return ApiResponse<ResortImageResponse>.ErrorResponse(
                    "Image not found",
                    new List<string> { $"No image found with ID {id}" });
            }

            var response = MapToImageResponse(image);
            return ApiResponse<ResortImageResponse>.SuccessResponse(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving image {ImageId}", id);
            return ApiResponse<ResortImageResponse>.ErrorResponse(
                "Failed to retrieve image",
                new List<string> { ex.Message });
        }
    }

    public async Task<ApiResponse<List<ResortImageResponse>>> GetImagesByResortIdAsync(Guid resortId)
    {
        try
        {
            var images = await _imageRepository.GetImagesByResortIdAsync(resortId);
            var response = images.Select(MapToImageResponse).ToList();
            
            return ApiResponse<List<ResortImageResponse>>.SuccessResponse(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving images for resort {ResortId}", resortId);
            return ApiResponse<List<ResortImageResponse>>.ErrorResponse(
                "Failed to retrieve images",
                new List<string> { ex.Message });
        }
    }

    public async Task<ApiResponse<ResortImageResponse>> UpdateImageAsync(Guid id, UpdateResortImageRequest request)
    {
        try
        {
            var image = await _imageRepository.GetByIdAsync(id);
            
            if (image == null)
            {
                return ApiResponse<ResortImageResponse>.ErrorResponse(
                    "Image not found",
                    new List<string> { $"No image found with ID {id}" });
            }

            // If setting as primary, unset other primary images
            if (request.IsPrimary.HasValue && request.IsPrimary.Value)
            {
                await UnsetPrimaryImagesAsync(image.ResortId);
            }

            // Update properties
            if (request.IsPrimary.HasValue)
            {
                image.IsPrimary = request.IsPrimary.Value;
            }

            if (request.SortOrder.HasValue)
            {
                image.SortOrder = request.SortOrder.Value;
            }

            await _imageRepository.UpdateAsync(image);

            var response = MapToImageResponse(image);
            return ApiResponse<ResortImageResponse>.SuccessResponse(response, "Image updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating image {ImageId}", id);
            return ApiResponse<ResortImageResponse>.ErrorResponse(
                "Failed to update image",
                new List<string> { ex.Message });
        }
    }

    public async Task<ApiResponse<bool>> DeleteImageAsync(Guid id)
    {
        try
        {
            var image = await _imageRepository.GetByIdAsync(id);
            
            if (image == null)
            {
                return ApiResponse<bool>.ErrorResponse(
                    "Image not found",
                    new List<string> { $"No image found with ID {id}" });
            }

            // Delete file from storage
            await _fileStorageService.DeleteFileAsync(image.StoragePath);

            // Delete database record
            await _imageRepository.DeleteAsync(image);

            return ApiResponse<bool>.SuccessResponse(true, "Image deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting image {ImageId}", id);
            return ApiResponse<bool>.ErrorResponse(
                "Failed to delete image",
                new List<string> { ex.Message });
        }
    }

    public async Task<ApiResponse<ResortImageResponse>> SetPrimaryImageAsync(Guid id)
    {
        try
        {
            var image = await _imageRepository.GetByIdAsync(id);
            
            if (image == null)
            {
                return ApiResponse<ResortImageResponse>.ErrorResponse(
                    "Image not found",
                    new List<string> { $"No image found with ID {id}" });
            }

            // Unset other primary images
            await UnsetPrimaryImagesAsync(image.ResortId);

            // Set this as primary
            image.IsPrimary = true;
            await _imageRepository.UpdateAsync(image);

            var response = MapToImageResponse(image);
            return ApiResponse<ResortImageResponse>.SuccessResponse(response, "Primary image set successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error setting primary image {ImageId}", id);
            return ApiResponse<ResortImageResponse>.ErrorResponse(
                "Failed to set primary image",
                new List<string> { ex.Message });
        }
    }

    private async Task UnsetPrimaryImagesAsync(Guid resortId)
    {
        var currentPrimary = await _imageRepository.GetPrimaryImageAsync(resortId);
        if (currentPrimary != null)
        {
            currentPrimary.IsPrimary = false;
            await _imageRepository.UpdateAsync(currentPrimary);
        }
    }

    private List<string> ValidateImage(IFormFile file)
    {
        var errors = new List<string>();

        if (file == null || file.Length == 0)
        {
            errors.Add("No file uploaded");
            return errors;
        }

        // Check file size
        if (file.Length > _maxFileSize)
        {
            errors.Add($"File size exceeds maximum allowed size of {_maxFileSize / 1024 / 1024}MB");
        }

        // Check file extension
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!_allowedExtensions.Contains(extension))
        {
            errors.Add($"File type {extension} is not allowed. Allowed types: {string.Join(", ", _allowedExtensions)}");
        }

        // Check content type
        if (!file.ContentType.StartsWith("image/"))
        {
            errors.Add("File must be an image");
        }

        return errors;
    }

    private ResortImageResponse MapToImageResponse(ResortImage image)
    {
        return new ResortImageResponse
        {
            Id = image.Id,
            ResortId = image.ResortId,
            FileName = image.FileName,
            ContentType = image.ContentType,
            FileSize = image.FileSize,
            StoragePath = image.StoragePath,
            Url = _fileStorageService.GetFileUrl(image.StoragePath),
            IsPrimary = image.IsPrimary,
            SortOrder = image.SortOrder,
            CreatedOn = image.CreatedOn
        };
    }
}
