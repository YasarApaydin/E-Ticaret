using E_Ticaret.Application.Features.Order;
using E_Ticaret.Application.Features.Users;
using ErrorOr;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TS.Result;

namespace E_Ticaret.WebApı.Modules;
    public static class OrderModule
    {
    public static void RegisterOrderRoutes(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/orders").WithTags("Orders");



        group.MapPatch("{orderId:guid}/cancel", async (ISender sender, Guid orderId, CancellationToken cancellationToken) =>
        {
            var response = await sender.Send(new CancelOrderCommand(orderId), cancellationToken);
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).Produces<Result<string>>().RequireAuthorization(p => p.RequireRole("User","Admin", "SuperAdmin"));




        group.MapGet("order", async(ISender sender, [FromQuery] Guid orderId, CancellationToken cancellationToken) =>
        {
            var response = await sender.Send(new GetOrderDetailQuery(orderId), cancellationToken);
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);

        }).Produces<GetOrderDetailResponse>().RequireAuthorization(p => p.RequireRole("User", "Admin", "SuperAdmin"));




        group.MapGet("my", async (ISender sender, CancellationToken cancellationToken) =>
        {


            var response = await sender.Send(new GetOrdersByUserQuery(), cancellationToken);
            return Results.Ok(response);
        }).Produces<List<GetUserOrderResponse>>().RequireAuthorization(p => p.RequireRole("User","Admin", "SuperAdmin"));





        group.MapPut("status", async (ISender sender, [FromBody] UpdateOrderStatusCommand request, CancellationToken cancellationToken) =>
        {
            var response = await sender.Send(request, cancellationToken);

            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);

        }).Produces<Result<string>>().RequireAuthorization(p => p.RequireRole( "Admin", "SuperAdmin"));


        group.MapPost(string.Empty, async (ISender sender, CancellationToken cancellationToken) =>
        {
            var response = await sender.Send(new CreateOrderCommand(), cancellationToken);
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).Produces<Result<Guid>>().RequireAuthorization(p => p.RequireRole("User", "Admin", "SuperAdmin")) ;
    }


    }

