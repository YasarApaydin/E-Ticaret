using E_Ticaret.Application.Features.Categories;
using E_Ticaret.Application.Features.Order;
using E_Ticaret.Application.Features.Payment;
using E_Ticaret.Application.Features.Product;
using E_Ticaret.Application.Features.Roles;
using E_Ticaret.Infrastructure.Authorization;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;

namespace E_Ticaret.Presentation.Controllers
{
    [Route("odata")]
    [ApiController]
    [EnableQuery]
    [Authorize]
    public class AppODataController(ISender sender):ODataController
    {
        public static IEdmModel GetEdmModel()
        {
            ODataConventionModelBuilder builder = new();
            builder.EnableLowerCamelCase();
            builder.EntitySet<GetAllCategoriesQueryResponse>("categories");
            builder.EntitySet<GetDeletedCategoryResponse>("deletedCategories");
            builder.EntitySet<GetAllOrdersQueryResponse>("allOrders");
            builder.EntitySet<GetDeletedProductResponse>("deletedProduct");
            builder.EntitySet<GetAllProductQueryResponse>("products");
            builder.EntitySet<GetAllPaymentQueryResponse>("payments");

            builder.EntitySet<GetReturnRequestsResponse>("returnRequests");

            return builder.GetEdmModel();
        }


        [HttpGet("payments")]
        [RoleFilter("Admin","SuperAdmin")]

        public  Task<IQueryable<GetAllPaymentQueryResponse>> GetAllPayments(CancellationToken cancellationToken)
        {
            var response = sender.Send(new GetPaymentsQuery(), cancellationToken);
            return response;
        }



        [HttpGet("returnRequests")]
        [RoleFilter("Admin", "SuperAdmin")]
        public  Task<IQueryable<GetReturnRequestsResponse>> GetReturnRequests(CancellationToken cancellationToken)
        {
            var response =  sender.Send(new GetReturnRequestsQuery(), cancellationToken);
            return response;
        }





        [HttpGet("categories")]
        [AllowAnonymous]
        public  Task<IQueryable<GetAllCategoriesQueryResponse>> GetAllCategories(CancellationToken cancellationToken)
        {
            var response =  sender.Send(new GetCategoriesQuery(), cancellationToken);
            return response;
        }
        [HttpGet("deletedCategories")]
        [RoleFilter("SuperAdmin")]
        public  Task<IQueryable<GetDeletedCategoryResponse>> GetDeletedCategories(CancellationToken cancellationToken)
        {
            var response =  sender.Send(new GetDeletedCategoriesQuery(), cancellationToken);
            return response;
        }


        [HttpGet("allOrders")]
        [RoleFilter("Admin", "SuperAdmin")]
        public  Task<IQueryable<GetAllOrdersQueryResponse>> GetAllOrders(CancellationToken cancellationToken)
        {
            var response =  sender.Send(new GetAllOrdersQuery(), cancellationToken);
            return response;
        }


        [HttpGet("deletedProduct")]
        [RoleFilter("SuperAdmin")]
        public  Task<IQueryable<GetDeletedProductResponse>> GetDeletedProduct(CancellationToken cancellationToken)
        {
            var response =  sender.Send(new GetDeletedProductQuery(),cancellationToken);

            return response;
        }

        [HttpGet("products")]
        [AllowAnonymous]
        public  Task<IQueryable<GetAllProductQueryResponse>> GetProducts(CancellationToken cancellationToken){

            var response =  sender.Send(new GetProductsQuery(), cancellationToken);

            return response;

        }




    }
}
