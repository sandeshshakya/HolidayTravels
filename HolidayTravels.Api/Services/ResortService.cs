using HolidayTravels.Api.Models;
using HolidayTravels.Data.Models;
using HolidayTravels.Data.Repositories;

namespace HolidayTravels.Api.Services;

public class ResortService : IResortService
{
    private readonly IResortRepository _resortRepository;
    private readonly IAddressRepository _addressRepository;
    private readonly ILogger<ResortService> _logger;
    private readonly IFileStorageService _fileStorageService;

    public ResortService(
        IResortRepository resortRepository,
        IAddressRepository addressRepository,
        ILogger<ResortService> logger,
        IFileStorageService fileStorageService)
    {
        _resortRepository = resortRepository;
        _addressRepository = addressRepository;
        _logger = logger;
        _fileStorageService = fileStorageService;
    }

    public async Task<ApiResponse<ResortResponse>> CreateResortAsync(CreateResortRequest request)
    {
        try
        {
            // Create address first
            var address = new Address
            {
                Id = Guid.NewGuid(),
                StreetAddress = request.Address.StreetAddress,
                Suburb = request.Address.Suburb,
                State = request.Address.State,
                Postcode = request.Address.Postcode,
                Country = request.Address.Country
            };

            await _addressRepository.AddAsync(address);

            // Create resort
            var resort = new Resort
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Description = request.Description,
                AddressId = address.Id
            };

            await _resortRepository.AddAsync(resort);

            // Retrieve with details
            var resortWithDetails = await _resortRepository.GetResortWithDetailsAsync(resort.Id);
            var response = MapToResortResponse(resortWithDetails!);

            return ApiResponse<ResortResponse>.SuccessResponse(response, "Resort created successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating resort");
            return ApiResponse<ResortResponse>.ErrorResponse(
                "Failed to create resort",
                new List<string> { ex.Message });
        }
    }

    public async Task<ApiResponse<ResortResponse>> GetResortByIdAsync(Guid id)
    {
        try
        {
            var resort = await _resortRepository.GetResortWithDetailsAsync(id);
            
            if (resort == null)
            {
                return ApiResponse<ResortResponse>.ErrorResponse(
                    "Resort not found",
                    new List<string> { $"No resort found with ID {id}" });
            }

            var response = MapToResortResponse(resort);
            return ApiResponse<ResortResponse>.SuccessResponse(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving resort {ResortId}", id);
            return ApiResponse<ResortResponse>.ErrorResponse(
                "Failed to retrieve resort",
                new List<string> { ex.Message });
        }
    }

    public async Task<ApiResponse<List<ResortResponse>>> GetAllResortsAsync()
    {
        try
        {
            var resorts = await _resortRepository.GetAllResortsWithDetailsAsync();
            var response = resorts.Select(MapToResortResponse).ToList();
            
            return ApiResponse<List<ResortResponse>>.SuccessResponse(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all resorts");
            return ApiResponse<List<ResortResponse>>.ErrorResponse(
                "Failed to retrieve resorts",
                new List<string> { ex.Message });
        }
    }

    public async Task<ApiResponse<List<ResortResponse>>> SearchResortsAsync(string searchTerm)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return await GetAllResortsAsync();
            }

            var resorts = await _resortRepository.SearchResortsAsync(searchTerm);
            var response = resorts.Select(MapToResortResponse).ToList();
            
            return ApiResponse<List<ResortResponse>>.SuccessResponse(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching resorts with term {SearchTerm}", searchTerm);
            return ApiResponse<List<ResortResponse>>.ErrorResponse(
                "Failed to search resorts",
                new List<string> { ex.Message });
        }
    }

    public async Task<ApiResponse<ResortResponse>> UpdateResortAsync(Guid id, UpdateResortRequest request)
    {
        try
        {
            var resort = await _resortRepository.GetResortWithDetailsAsync(id);
            
            if (resort == null)
            {
                return ApiResponse<ResortResponse>.ErrorResponse(
                    "Resort not found",
                    new List<string> { $"No resort found with ID {id}" });
            }

            // Update resort details
            resort.Name = request.Name;
            resort.Description = request.Description;

            // Update address if provided
            if (request.Address != null && resort.Address != null)
            {
                resort.Address.StreetAddress = request.Address.StreetAddress;
                resort.Address.Suburb = request.Address.Suburb;
                resort.Address.State = request.Address.State;
                resort.Address.Postcode = request.Address.Postcode;
                resort.Address.Country = request.Address.Country;
                
                await _addressRepository.UpdateAsync(resort.Address);
            }

            await _resortRepository.UpdateAsync(resort);

            // Retrieve updated resort with details
            var updatedResort = await _resortRepository.GetResortWithDetailsAsync(id);
            var response = MapToResortResponse(updatedResort!);

            return ApiResponse<ResortResponse>.SuccessResponse(response, "Resort updated successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating resort {ResortId}", id);
            return ApiResponse<ResortResponse>.ErrorResponse(
                "Failed to update resort",
                new List<string> { ex.Message });
        }
    }

    public async Task<ApiResponse<bool>> DeleteResortAsync(Guid id)
    {
        try
        {
            var resort = await _resortRepository.GetResortWithDetailsAsync(id);
            
            if (resort == null)
            {
                return ApiResponse<bool>.ErrorResponse(
                    "Resort not found",
                    new List<string> { $"No resort found with ID {id}" });
            }

            var addressId = resort.AddressId;

            // Delete resort (cascade will delete rooms, images, packages)
            await _resortRepository.DeleteAsync(resort);

            // Delete address if it exists
            if (addressId.HasValue)
            {
                var address = await _addressRepository.GetByIdAsync(addressId.Value);
                if (address != null)
                {
                    await _addressRepository.DeleteAsync(address);
                }
            }

            return ApiResponse<bool>.SuccessResponse(true, "Resort deleted successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting resort {ResortId}", id);
            return ApiResponse<bool>.ErrorResponse(
                "Failed to delete resort",
                new List<string> { ex.Message });
        }
    }

    private ResortResponse MapToResortResponse(Resort resort)
    {
        return new ResortResponse
        {
            Id = resort.Id,
            Name = resort.Name,
            Description = resort.Description,
            Address = resort.Address != null ? new AddressResponse
            {
                Id = resort.Address.Id,
                StreetAddress = resort.Address.StreetAddress,
                Suburb = resort.Address.Suburb,
                State = resort.Address.State,
                Postcode = resort.Address.Postcode,
                Country = resort.Address.Country
            } : null,
            Rooms = resort.Rooms?.Select(r => new RoomResponse
            {
                Id = r.Id,
                ResortId = r.ResortId,
                Name = r.Name,
                Capacity = r.Capacity,
                PricePerNight = r.PricePerNight
            }).ToList() ?? new List<RoomResponse>(),
            Images = resort.ResortImages?.Select(i => new ResortImageResponse
            {
                Id = i.Id,
                ResortId = i.ResortId,
                FileName = i.FileName,
                ContentType = i.ContentType,
                FileSize = i.FileSize,
                StoragePath = i.StoragePath,
                Url = _fileStorageService.GetFileUrl(i.StoragePath),
                IsPrimary = i.IsPrimary,
                SortOrder = i.SortOrder,
                CreatedOn = i.CreatedOn
            }).ToList() ?? new List<ResortImageResponse>()
        };
    }
}
