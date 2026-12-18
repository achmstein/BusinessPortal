namespace BusinessPortal.Domain.Entities;

/// <summary>One try of a one-click sign-in link and the answer it got: signed in, or the
/// reason it didn't ("expired", "used", "existing-account", ...). The Renewtron sync sends
/// these to Renewtron, so its admin can see who got into the portal after paying and who
/// was stopped at the door. Only tries whose token checks out are kept: a link cut short by
/// an email app has no jti to match.</summary>
public class SignInLinkAttempt
{
    public Guid Id { get; set; }
    public string Jti { get; set; } = string.Empty;

    /// <summary>"signed-in" or a <c>SignInLinkError</c> reason.</summary>
    public string Outcome { get; set; } = string.Empty;

    public DateTimeOffset At { get; set; }

    /// <summary>Renewtron's checkout link (it carries a not-account-before), not an emailed one.</summary>
    public bool FromCheckout { get; set; }

    /// <summary>When it went to Renewtron; null until then.</summary>
    public DateTimeOffset? ReportedAt { get; set; }
}
