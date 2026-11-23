using MediatR;
using ServiceHub.Application.Common.DTOs;

namespace ServiceHub.Application.Features.Services.Queries;

/// <summary>
/// Get service by ID query
/// </summary>
public record GetServiceByIdQuery(Guid Id) : IRequest<ServiceDto?>;