using System;
using System.Collections.Generic;
using WordNet.Internal;

namespace WordNet;

/// <summary>Immutable, case-sensitive diagnostic rules applied before publishing staged output. These rules can only tighten the selected fidelity mode.</summary>
public sealed class ConversionLossPolicy
{
    private readonly HashSet<string>? permittedWarnings;
    private readonly HashSet<string> rejected;

    private ConversionLossPolicy(HashSet<string>? permitted, HashSet<string> blocked)
    { permittedWarnings = permitted; rejected = blocked; }

    /// <summary>Blocks every warning except the listed exact codes. Strict still rejects losses.</summary>
    public static ConversionLossPolicy AllowOnly(params string[] warningCodes) =>
        new ConversionLossPolicy(Copy(warningCodes), new HashSet<string>(StringComparer.Ordinal));

    /// <summary>Blocks selected exact diagnostic codes, including informational findings.</summary>
    public static ConversionLossPolicy Reject(params string[] codes) => new ConversionLossPolicy(null, Copy(codes));

    /// <summary>Returns a new policy that additionally blocks selected codes, even if previously allowed.</summary>
    public ConversionLossPolicy AlsoReject(params string[] codes)
    {
        HashSet<string> blocked = Copy(codes);
        blocked.UnionWith(rejected);
        return new ConversionLossPolicy(permittedWarnings, blocked);
    }

    internal bool Blocks(string code, DiagnosticSeverity severity) => rejected.Contains(code)
        || severity == DiagnosticSeverity.Warning && permittedWarnings != null && !permittedWarnings.Contains(code);

    private static HashSet<string> Copy(string[] codes)
    {
        Guard.NotNull(codes, nameof(codes));
        var copy = new HashSet<string>(StringComparer.Ordinal);
        foreach (string code in codes)
        {
            if (string.IsNullOrWhiteSpace(code) || code.Trim() != code)
                throw new ArgumentException("Specify exact, nonempty diagnostic codes.", nameof(codes));
            copy.Add(code);
        }
        return copy;
    }
}
