using E_Ticaret.Application.Features.Cart;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TS.Result;

namespace E_Ticaret.WebApı.Modules;
    public static class CartModule
    {
    public static void RegisterCartRoutes(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/baskets").WithTags("Baskets");

        group.MapPost("add", async (ISender sender, [FromBody] AddToCartCommand request, CancellationToken cancellationToken) =>
        {
            var response = await sender.Send(request, cancellationToken);

            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);

        }).Produces<Result<string>>().RequireAuthorization(p => p.RequireRole("User","Admin", "SuperAdmin"));



        group.MapDelete(string.Empty, async(ISender sender, CancellationToken cancellationToken) =>
        {
            var response = await sender.Send(new ClearCartCommand(), cancellationToken);
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).Produces<Result<string>>().RequireAuthorization(p => p.RequireRole("User","Admin", "SuperAdmin")); 



        group.MapPost("create", async (ISender sender,CancellationToken cancellationToken) =>
        {
            var response = await sender.Send(new CreateCartCommand(), cancellationToken);
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);

        }).Produces<Result<string>>().RequireAuthorization(p => p.RequireRole("User","Admin", "SuperAdmin")); 






    





        group.MapPost("items/{productId:guid}/soft-delete", async (ISender sender,Guid productId, CancellationToken cancellationToken) =>
        {
            var response = await sender.Send(new SoftDeleteCartItemCommand(productId), cancellationToken);
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);

        }).Produces<Result<string>>().RequireAuthorization(p => p.RequireRole("User", "Admin", "SuperAdmin"));

        group.MapPatch(string.Empty, async (ISender sender, [FromBody] UpdateCartQuantityCommand request, CancellationToken cancellationToken) =>
        {
            var response = await sender.Send(request, cancellationToken);
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).Produces<Result<string>>().RequireAuthorization(p => p.RequireRole("User", "Admin", "SuperAdmin"));



        group.MapGet(string.Empty, async(ISender sender,CancellationToken cancellationToken) =>
        {

       




            var response = await sender.Send(new CartSummaryQuery(), cancellationToken);
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).Produces<Result<CartSummaryResponse>>().RequireAuthorization(p => p.RequireRole("User", "Admin", "SuperAdmin"));
        


        group.MapGet("getBasketQuery", async (ISender sender, CancellationToken cancellationToken) =>
        {
      


            var response = await sender.Send(new GetCartQueryCommand(), cancellationToken);
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).Produces<Result<GetCartQueryResponse>>().RequireAuthorization(p => p.RequireRole("User", "Admin", "SuperAdmin"));
    }


    }

