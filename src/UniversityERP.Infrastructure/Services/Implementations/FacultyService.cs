using AutoMapper;
using UniversityERP.Application.Repositories.Abstractions;
using UniversityERP.Infrastructure.Dtos;
using UniversityERP.Infrastructure.Dtos.FacultyDtos;
using UniversityERP.Infrastructure.Services.Abstractions;

namespace UniversityERP.Infrastructure.Services.Implementations;

internal class FacultyService : IFacultyService
{
    private readonly IMapper _mapper;
    private readonly IFacultyRepository _repository;

    public FacultyService(IMapper mapper, IFacultyRepository repository)
    {
        _mapper = mapper;
        _repository = repository;
    }

    public Task<ResultDto> CreateAsync(FacultyCreateDto dto)
    {
        throw new NotImplementedException();
    }

    public Task<ResultDto> DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<ResultDto<List<FacultyGetDto>>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<ResultDto<FacultyGetDto>> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<ResultDto> UpdateAsync(FacultyUpdateDto dto)
    {
        throw new NotImplementedException();
    }
}
