#if !NET11_0_OR_GREATER
using Microsoft.AspNetCore.Components.Forms;

namespace Phydelta.Ph4Blazor.Tests.Infrastructure;

/// <summary>
/// <c>EditContext.ValidateAsync</c> does not exist in .NET 10, where <see cref="EditForm"/> validates with
/// <see cref="EditContext.Validate"/>: the tests call the same name in both versions.
/// </summary>
internal static class EditContextNet10Extensions
{
    public static Task<bool> ValidateAsync(this EditContext editContext, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(editContext.Validate());
    }
}
#endif
