using UniversityERP.Infrastructure.Dtos;
using UniversityERP.Infrastructure.Dtos.FacultyDtos;

namespace UniversityERP.Infrastructure.Services.Abstractions;

public interface IFacultyService
{
    Task<ResultDto<List<FacultyGetDto>>> GetAllAsync();
    Task<ResultDto<FacultyGetDto>> GetByIdAsync(int id);
    Task<ResultDto> CreateAsync(FacultyCreateDto dto);

    Task<ResultDto> UpdateAsync(FacultyUpdateDto dto);
    Task<ResultDto> DeleteAsync(int id);
}
