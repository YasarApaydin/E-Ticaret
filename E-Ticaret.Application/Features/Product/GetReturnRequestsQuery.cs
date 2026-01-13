using E_Ticaret.Domain.Dtos;
using E_Ticaret.Domain.Enums;
using E_Ticaret.Domain.Interfaces.Repositories;
using MediatR;

namespace E_Ticaret.Application.Features.Product;
public sealed record GetReturnRequestsQuery:IRequest<IQueryable<GetReturnRequestsResponse>>;



public sealed class GetReturnRequestsResponse : EntityDto
{


    public Guid OrderId { get; set; }
    public decimal TotalPrice { get; set; }
    public string Reason { get; set; } = null!;
    public bool IsApproved { get; set; } = false;
    public DateTime RequestedAt { get; set; }
   
}



public sealed class GetReturnRequestsQueryHandler(IReturnRequestRepository returnRequestRepository) : IRequestHandler<GetReturnRequestsQuery, IQueryable<GetReturnRequestsResponse>>
{
    public Task<IQueryable<GetReturnRequestsResponse>> Handle(GetReturnRequestsQuery request, CancellationToken cancellationToken)
    {
        var response = returnRequestRepository.Where(x => !x.IsDeleted).Select(x => new GetReturnRequestsResponse
        {
            Id = x.Id,
            OrderId = x.Order.Id,
            TotalPrice = x.Order.TotalPrice,
            Reason = x.Reason,
            IsApproved = x.IsApproved,
            RequestedAt = x.RequestedAt,
            CreatedAt = x.CreatedAt,
            UpdatedAt = x.UpdatedAt,
            CreatorUser = x.CreatorUser,
            IsDeleted = x.IsDeleted
        }).AsQueryable();


        return Task.FromResult(response);
    } }