using E_Ticaret.Domain.Common;
using E_Ticaret.Domain.Interfaces.Repositories;
using E_Ticaret.Infrastructure.Abstractions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using TS.Result;

namespace E_Ticaret.Application.Features.Users;
public sealed record GetQueryAddressCommand():IRequest<List<GetAddressResponse>>;


public sealed class GetAddressResponse
{
    public Guid Id { get; set; }
    public string Addressheader { get; set; } = default!;
    public string AddressLine1 { get; set; } = null!;
    public string? AddressLine2 { get; set; }
    public string City { get; set; } = null!;
    public string PostalCode { get; set; } = null!;
    public string Country { get; set; } = null!;
    public bool IsDefault { get; set; } = false;
}


internal sealed class GetQueryAddressCommandHandler(IAddressRepository addressRepository,ICurrentUserService currentUserService) : IRequestHandler<GetQueryAddressCommand, List<GetAddressResponse>>
{
    public async Task<List<GetAddressResponse>> Handle(GetQueryAddressCommand request, CancellationToken cancellationToken)
    {




        return await addressRepository
             .Where(x => x.UserId == currentUserService.UserId && !x.IsDeleted).OrderByDescending(x => x.IsDefault)
             .Select(x => new GetAddressResponse
             {
                 Id = x.Id,
                 Addressheader = x.Addressheader,
                 AddressLine1 = x.AddressLine1,
                 AddressLine2 = x.AddressLine2,
                 City = x.City,
                 PostalCode = x.PostalCode,
                 Country = x.Country,
                 IsDefault = x.IsDefault
             })
             .ToListAsync(cancellationToken);
    }
}