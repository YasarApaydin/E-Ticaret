using E_Ticaret.Application.Features.Product;
using E_Ticaret.Domain.Dtos;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TS.Result;

namespace E_Ticaret.WebApı.Modules;
    public static class ProductModule
    {
   public static void RegisterProductRoutes(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/products").WithTags("Products").RequireAuthorization();


        group.MapPost(string.Empty, async (ISender sender, [FromBody] CreateProductCommand request, CancellationToken cancellationToken) =>
        {
            var response = await sender.Send(request, cancellationToken);
            return response.IsSuccessful ? Results.Ok(response) : Results.InternalServerError(response);
        }).Produces<Result<string>>();





        group.MapPost("{orderId:guid}/return-requests/approve", async (Guid orderId, [FromBody] ApproveReturnRequestDto dto, ISender sender,CancellationToken cancellation) =>
        {
            
            var response = await sender.Send(new ApproveReturnRequestCommand(orderId,dto.Reason),cancellation);
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).Produces<Result<string>>();


        group.MapPost("{orderId:guid}/return-requests",
    async (Guid orderId, [FromBody] CreateReturnRequestDto dto,ISender sender,CancellationToken ct) =>
    {


        var response = await sender.Send(new CreateReturnRequestCommand(orderId,dto.Reason), ct);

        return response.IsSuccessful ? Results.Ok(response): Results.BadRequest(response);
    }).Produces<Result<string>>();


        group.MapPost("{productId:guid}/variants",
           async (Guid productId, [FromBody] CreateProductVariantRequest request, ISender sender,  CancellationToken ct) =>
           {
              

               var response = await sender.Send(new CreateProductVariantCommand(productId,request.VariantName,request.Price,request.Stock,request.StockCode), ct);
               return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
           }).Produces<Result<string>>();



        group.MapPost("{id:guid}/soft-delete",
          async (Guid id, ISender sender, CancellationToken cancellationToken) =>
          {
              var response = await sender.Send(new SoftDeleteProductCommand(id), cancellationToken);
              return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
          })
      .Produces<Result<string>>();



        group.MapPut(string.Empty, async (ISender sender, [FromBody] UpdateProductCommand request, CancellationToken cancellationToken) =>
        {
            var response = await sender.Send(request, cancellationToken);
            return response.IsSuccessful ? Results.Ok(response) : Results.InternalServerError(response);
        }).Produces<Result<string>>();


        group.MapDelete(string.Empty, async ( ISender sender, [FromQuery] Guid id, CancellationToken cancellationToken) =>
        {
            var response = await sender.Send(new RemoveProductCommand(id), cancellationToken);

            return response.IsSuccessful ? Results.Ok(response) : Results.InternalServerError(response);

        }).Produces<Result<string>>();


        group.MapPost("restore", async (ISender sender, [FromQuery] Guid id, CancellationToken cancellationToken) =>
        {
            var response = await sender.Send(new RestoreProductCommand(id), cancellationToken);
            return response.IsSuccessful ? Results.Ok(response) : Results.InternalServerError(response);
        }).Produces<Result<string>>();

    
    }




}
