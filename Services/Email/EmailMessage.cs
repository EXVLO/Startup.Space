namespace StartupLab.Services.Email;

/// <summary>
/// One email to send: who gets it, the subject, and the body as plain text and as HTML.
/// </summary>
public sealed record EmailMessage(string To, string Subject, string TextBody, string HtmlBody);
