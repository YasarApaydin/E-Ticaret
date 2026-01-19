using E_Ticaret.Application.Features.Product;
using E_Ticaret.Domain.Dtos;
using Mapster;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using TS.Result;

namespace E_Ticaret.WebApı.Modules;
    public static class ProductModule
    {
   public static void RegisterProductRoutes(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/products").WithTags("Products");


        group.MapPost("{categoryId:guid}", async (ISender sender,Guid categoryId, [FromBody] CreateProductRequestDto dto, CancellationToken cancellationToken) =>
        {
            var response = await sender.Send(new CreateProductCommand(dto.Name,dto.Description,dto.Price,dto.Stock,dto.ImageUrl, categoryId), cancellationToken);
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).Produces<Result<string>>().RequireAuthorization(p => p.RequireRole("Admin","SuperAdmin"));




        group.MapPut("{orderId:guid}/return-requests/approve", async (Guid orderId, [FromBody] ApproveReturnRequestDto dto, ISender sender,CancellationToken cancellation) =>
        {
            
            var response = await sender.Send(new ApproveReturnRequestCommand(orderId,dto.Reason),cancellation);
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).Produces<Result<string>>().RequireAuthorization(p => p.RequireRole("Admin", "SuperAdmin"));


        group.MapPost("{orderId:guid}/return-requests",
    async (Guid orderId, [FromBody] CreateReturnRequestDto dto,ISender sender,CancellationToken ct) =>
    {


        var response = await sender.Send(new CreateReturnRequestCommand(orderId,dto.Reason), ct);

        return response.IsSuccessful ? Results.Ok(response): Results.BadRequest(response);
    }).Produces<Result<string>>().RequireAuthorization(p => p.RequireRole("User","Admin", "SuperAdmin")); 


        group.MapPost("{productId:guid}/variants",
           async (Guid productId, [FromBody] CreateProductVariantRequest request, ISender sender,  CancellationToken ct) =>
           {
              

               var response = await sender.Send(new CreateProductVariantCommand(productId,request.VariantName,request.Price,request.Stock,request.StockCode), ct);
               return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
           }).Produces<Result<string>>().RequireAuthorization(p => p.RequireRole("User","Admin", "SuperAdmin")); 



        group.MapPost("{id}/soft-delete",
          async (Guid id, ISender sender, CancellationToken cancellationToken) =>
          {
              var response = await sender.Send(new SoftDeleteProductCommand(id), cancellationToken);
              return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
          })
      .Produces<Result<string>>().RequireAuthorization(p => p.RequireRole("Admin", "SuperAdmin"));





        group.MapPut("{ id:guid}", async (ISender sender, Guid id,[FromBody] UpdateProductRequest dto, CancellationToken cancellationToken) =>
        {
            var response = await sender.Send(new UpdateProductCommand(id,dto.Name,dto.Description,dto.Price,dto.Stoct,dto.ImageUrl,dto.CategoryId), cancellationToken);
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).Produces<Result<string>>().RequireAuthorization(p => p.RequireRole("Admin", "SuperAdmin"));





        group.MapDelete("{id:guid}", async ( ISender sender,Guid id, CancellationToken cancellationToken) =>
        {
            var response = await sender.Send(new RemoveProductCommand(id), cancellationToken);

            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);

        }).Produces<Result<string>>().RequireAuthorization(p => p.RequireRole( "SuperAdmin"));





        group.MapPost("{id:guid}/restore", async (ISender sender, Guid id, CancellationToken cancellationToken) =>
        {
            var response = await sender.Send(new RestoreProductCommand(id), cancellationToken);
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).Produces<Result<string>>().RequireAuthorization(p => p.RequireRole("Admin","SuperAdmin"));

    
    }




}
