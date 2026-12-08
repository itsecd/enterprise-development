using EnterpriseDevelopment.Api.Exceptions;
using EnterpriseDevelopment.Application.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace EnterpriseDevelopment.Api.Tests;

public class GlobalExceptionHandlerTests
{
    [Fact]
    public async Task TryHandleAsync_WhenDishBelongsToAnotherRestaurant_ReturnsConflict()
    {
        await using var response = new MemoryStream();
        var context = new DefaultHttpContext();
        context.Response.Body = response;
        var handler = new GlobalExceptionHandler(NullLogger<GlobalExceptionHandler>.Instance);

        var handled = await handler.TryHandleAsync(context,
            new OrderDishRestaurantMismatchException("Блюдо другого ресторана"),
            TestContext.Current.CancellationToken);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status409Conflict, context.Response.StatusCode);
    }
}
