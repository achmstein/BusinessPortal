using BusinessPortal.Application.Common.Interfaces;
using BusinessPortal.Domain.Entities;
using BusinessPortal.Domain.Services;

namespace BusinessPortal.Web.Endpoints;

/// <summary>Keeps each sign-in-link try (<see cref="SignInLinkAttempt"/>) for the Renewtron
/// sync to report. Bookkeeping only: if it can't be saved, the customer's answer is the same.</summary>
public static class SignInLinkAttempts
{
    public const string SignedIn = "signed-in";

    public static async Task RecordAsync(IApplicationDbContext context, SignInLinkToken.Claims claims, string outcome, CancellationToken ct)
    {
        try
        {
            context.SignInLinkAttempts.Add(new SignInLinkAttempt
            {
                Id = Guid.NewGuid(),
                Jti = claims.Jti.Length <= 64 ? claims.Jti : claims.Jti[..64],
                Outcome = outcome,
                At = DateTimeOffset.UtcNow,
                FromCheckout = claims.NotAccountBefore is not null,
            });
            await context.SaveChangesAsync(ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Never in the customer's way.
        }
    }

    /// <summary>Records the failed try and gives the page its reason.</summary>
    public static async Task<IResult> FailAsync(IApplicationDbContext context, SignInLinkToken.Claims claims, string reason, CancellationToken ct)
    {
        await RecordAsync(context, claims, reason, ct);
        return Results.BadRequest(new AccountEndpoints.SignInLinkError(reason));
    }
}
