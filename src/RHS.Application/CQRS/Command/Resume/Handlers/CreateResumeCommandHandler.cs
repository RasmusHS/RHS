using RHS.Application.CQRS.DTO.Project.Command;
using RHS.Application.CQRS.DTO.Project.ProjectMedia.Command;
using RHS.Application.CQRS.DTO.Resume.Command;
using RHS.Application.Data;
using RHS.Application.Data.Infrastructure;
using RHS.Domain.Common;
using RHS.Domain.Common.ValueObjects;
using RHS.Domain.Project;
using RHS.Domain.Project.Entities;
using RHS.Domain.Resume;

namespace RHS.Application.CQRS.Command.Resume.Handlers;

public class CreateResumeCommandHandler : ICommandHandler<CreateResumeCommand, ResumeResponseDto>
{
    private readonly IResumeRepository _resumeRepository;
    
    
    public CreateResumeCommandHandler(IResumeRepository resumeRepository)
    {
        _resumeRepository = resumeRepository;
    }
    
    public async Task<Result<ResumeResponseDto>> Handle(CreateResumeCommand command, CancellationToken cancellationToken = default)
    {
        //Result<FullName> fullNameResult = FullName.Create(command.FirstName, command.LastName);
        //if (fullNameResult.Failure) return fullNameResult;

        //Result<Address> addressResult = Address.Create(command.Street, command.ZipCode, command.City);
        //if (addressResult.Failure) return addressResult;

        //Result<Email> emailResult = Email.Create(command.Email);
        //if (emailResult.Failure) return emailResult;
        List<Error> errors = new List<Error>();

        if (command.Projects != null)
        {
            Result<ResumeEntity> resumeResult = ResumeEntity.Create(
                command.Introduction,
                command.FullName,
                command.Address,
                command.Email,
                command.GitHubLink,
                command.LinkedInLink);
            if (resumeResult.Failure) 
                errors.AddRange(resumeResult.Error);

            if (errors.Count > 0)
                return Result.Fail<ResumeResponseDto>(errors);

            List<ProjectEntity> projects = new List<ProjectEntity>();
            List<ProjectMediaEntity> projectMedia = new List<ProjectMediaEntity>();
            foreach (var project in command.Projects)
            {
                Result<ProjectEntity> projectResult = ProjectEntity.Create( 
                    project.ResumeId = resumeResult.Value.Id,
                    project.ProjectTitle,
                    project.Description,
                    project.ProjectUrl,
                    project.IsFeatured);
                if (projectResult.Failure) 
                { 
                    errors.AddRange(projectResult.Error);
                    continue;
                }
                
                projects.Add(projectResult.Value);

                foreach (var media in project.Media!)
                {
                    Result<ProjectMediaEntity> mediaResult = ProjectMediaEntity.Create(
                        media.ProjectId = projectResult.Value.Id,
                        media.FilePath,
                        media.MediaType,
                        media.DisplayOrder);
                    if (mediaResult.Failure) 
                    { 
                        errors.AddRange(mediaResult.Error);
                        continue;
                    }

                    projectMedia.Add(mediaResult.Value);
                }
                projectResult.Value.AddRangeMedia(projectMedia);
            }
            if (errors.Count > 0)
                return Result.Fail<ResumeResponseDto>(errors);

            resumeResult.Value.AddRangeProjects(projects);

            await _resumeRepository.AddAsync(resumeResult.Value, cancellationToken);

            var responseDto = new ResumeResponseDto
            {
                Id = resumeResult.Value.Id.Value,
                Introduction = resumeResult.Value.Introduction,
                FirstName = resumeResult.Value.FullName.FirstName,
                LastName = resumeResult.Value.FullName.LastName,
                Street = resumeResult.Value.Address.Street,
                ZipCode = resumeResult.Value.Address.ZipCode,
                City = resumeResult.Value.Address.City,
                Email = resumeResult.Value.Email.Value,
                GitHubLink = resumeResult.Value.GitHubLink,
                LinkedInLink = resumeResult.Value.LinkedInLink,
                Projects = projects.Select(p => new ProjectResponseDto 
                {
                    Id = p.Id.Value,
                    ResumeId = p.ResumeId.Value,
                    ProjectTitle = p.ProjectTitle,
                    Description = p.Description,
                    ProjectUrl = p.ProjectUrl,
                    IsFeatured = p.IsFeatured,
                    Media = projectMedia.Select(m => new ProjectMediaResponseDto
                    {
                        Id = m.Id.Value,
                        ProjectId = m.ProjectId.Value,
                        FilePath = m.FilePath,
                        MediaType = m.MediaType,
                        Created = m.Created,
                        LastModified = m.LastModified
                    }).ToList(),
                    Created = p.Created,
                    LastModified = p.LastModified
                }).ToList(),
                Created = resumeResult.Value.Created,
                LastModified = resumeResult.Value.LastModified
            };
            return Result.Ok<ResumeResponseDto>(responseDto);
        }
        else
        {
            Result<ResumeEntity> resumeResult = ResumeEntity.Create(
                command.Introduction,
                command.FullName,
                command.Address,
                command.Email,
                command.GitHubLink,
                command.LinkedInLink);
            if (resumeResult.Failure) 
                errors.AddRange(resumeResult.Error);

            if (errors.Count > 0)
                return Result.Fail<ResumeResponseDto>(errors);

            await _resumeRepository.AddAsync(resumeResult.Value, cancellationToken);

            var responseDto = new ResumeResponseDto
            {
                Id = resumeResult.Value.Id.Value,
                Introduction = resumeResult.Value.Introduction,
                FirstName = resumeResult.Value.FullName.FirstName,
                LastName = resumeResult.Value.FullName.LastName,
                Street = resumeResult.Value.Address.Street,
                ZipCode = resumeResult.Value.Address.ZipCode,
                City = resumeResult.Value.Address.City,
                Email = resumeResult.Value.Email.Value,
                GitHubLink = resumeResult.Value.GitHubLink,
                LinkedInLink = resumeResult.Value.LinkedInLink
            };
            return Result.Ok<ResumeResponseDto>(responseDto);
        }
    }
}