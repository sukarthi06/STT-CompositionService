namespace CompositionService.Api.Endpoints;

public static class RecordingListEndpoints
{
    public static IEndpointRouteBuilder MapRecordingListEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/my-recordings", GetMyRecordingsAsync)
            .WithTags("Recordings")
            .WithName("GetMyRecordings")
            .WithSummary("Lists the caller's recordings with linked patient details.")
            .Produces<RecordingListResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status500InternalServerError);

        return app;
    }

    private static async Task<IResult> GetMyRecordingsAsync(
        [FromHeader(Name = GatewayHeaders.UserId)] Guid userId,
        IRecordingListComposer composer,
        RecordingListResponseMapper mapper,
        CancellationToken ct)
    {
        var result = await composer.GetForUserAsync(userId, ct);
        return Results.Ok(mapper.ToResponse(result));
    }
}