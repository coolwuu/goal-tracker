using FluentAssertions;
using GoalTracker.Api.Common;
using GoalTracker.Api.Domain.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace GoalTracker.Tests.Unit;

public class GlobalExceptionHandlerTests
{
    private readonly GlobalExceptionHandler _handler;
    private readonly IServiceProvider _serviceProvider;

    public GlobalExceptionHandlerTests()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddProblemDetails();
        _serviceProvider = services.BuildServiceProvider();

        _handler = new GlobalExceptionHandler(
            _serviceProvider.GetRequiredService<IProblemDetailsService>(),
            NullLogger<GlobalExceptionHandler>.Instance);
    }

    private HttpContext CreateHttpContext() =>
        new DefaultHttpContext
        {
            RequestServices = _serviceProvider,
            Response = { Body = new MemoryStream() },
        };

    [Fact]
    public async Task TryHandleAsync_WithNotFoundException_WritesNotFoundProblem()
    {
        var context = CreateHttpContext();

        var handled = await _handler.TryHandleAsync(context, new NotFoundException("missing"), CancellationToken.None);

        handled.Should().BeTrue();
        context.Response.StatusCode.Should().Be(StatusCodes.Status404NotFound);
    }

    [Fact]
    public async Task TryHandleAsync_WithInvalidStatusTransitionException_WritesUnprocessableEntityProblem()
    {
        var context = CreateHttpContext();
        var exception = new InvalidStatusTransitionException(GoalStatus.Done, GoalStatus.Planned);

        var handled = await _handler.TryHandleAsync(context, exception, CancellationToken.None);

        handled.Should().BeTrue();
        context.Response.StatusCode.Should().Be(StatusCodes.Status422UnprocessableEntity);
    }

    [Fact]
    public async Task TryHandleAsync_WithUnexpectedException_WritesGenericServerErrorProblem()
    {
        var context = CreateHttpContext();

        var handled = await _handler.TryHandleAsync(context, new InvalidOperationException("boom"), CancellationToken.None);

        handled.Should().BeTrue();
        context.Response.StatusCode.Should().Be(StatusCodes.Status500InternalServerError);
    }
}
