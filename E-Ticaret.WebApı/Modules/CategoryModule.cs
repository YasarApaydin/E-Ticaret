using E_Ticaret.Application.Features.Categories;
using E_Ticaret.Domain.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TS.Result;

namespace E_Ticaret.WebApı.Modules;
    public static class CategoryModule
    {

    public static void RegisterCategoryRoutes(this  IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/categories").WithTags("Categories").RequireAuthorization();

        group.MapPost(string.Empty,
            async (ISender sender, [FromBody] CreateCategoryCommand request, CancellationToken cancellationToken) =>
            {
                var response = await sender.Send(request, cancellationToken);
                return response.IsSuccessful ? Results.Ok(response) :Results.BadRequest(response);
            }).Produces<Result<string>>().RequireAuthorization(p => p.RequireRole("Admin", "SuperAdmin"));



        group.MapPost("{id:guid}", async(ISender sender, Guid id,CancellationToken cancellationToken) =>
        {
            var response = await sender.Send(new RemoveCategoryCommand(id), cancellationToken);
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);

        }).Produces<Result<string>>().RequireAuthorization(p => p.RequireRole("SuperAdmin"));



        group.MapPatch("{id:guid}/restore", async (ISender sender, Guid id, CancellationToken cancellationToken) =>
        {
            var response = await sender.Send(new RestoreCategoryCommand(id), cancellationToken);
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).Produces<Result<string>>().RequireAuthorization(p => p.RequireRole("SuperAdmin"));


        group.MapDelete("{id:guid}", async (ISender sender,Guid id, CancellationToken cancellationToken) =>
        {
            var response = await sender.Send(new SoftDeleteCategoryCommand(id), cancellationToken);
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);
        }).Produces<Result<string>>().RequireAuthorization(p => p.RequireRole("Admin","SuperAdmin"));


        group.MapPatch("{id:guid}", async (ISender sender,Guid id, UpdateCategoryRequest dto, CancellationToken cancellationToken) =>
        {
            var response = await sender.Send(new UpdateCategoryCommand(id,dto.Name,dto.Description), cancellationToken);
            return response.IsSuccessful ? Results.Ok(response) : Results.BadRequest(response);

        }).Produces<Result<string>>().RequireAuthorization(p => p.RequireRole("Admin", "SuperAdmin"));



    }


    }
