namespace WordNet;

/// <summary>Extent of preflight checks. A partial check covers only the documented supported model.</summary>
public enum InspectionScope
{
    /// <summary>The requested operation did not assess this area.</summary>
    Unassessed,
    /// <summary>Supported source and destination features were examined. Fidelity outside those checks remains unknown.</summary>
    Partial
}

/// <summary>Coverage of a particular preflight. This does not certify equivalence with the original document.</summary>
public sealed class InspectionCoverage
{
    internal InspectionCoverage(DocumentFormat source, DocumentFormat destination, bool layout)
    {
        Revisions = source is DocumentFormat.Docx or DocumentFormat.Dotx ? InspectionScope.Partial : InspectionScope.Unassessed;
        Appearance = source == DocumentFormat.Text && destination != DocumentFormat.Pdf && destination != DocumentFormat.Xps
            ? InspectionScope.Unassessed : InspectionScope.Partial;
        Layout = layout ? InspectionScope.Partial : InspectionScope.Unassessed;
    }

    /// <summary>Gets coverage of decoded content and supported structural losses.</summary>
    public InspectionScope Content { get; } = InspectionScope.Partial;
    /// <summary>Gets coverage of recognized links and destination checks. No link is fetched.</summary>
    public InspectionScope Links { get; } = InspectionScope.Partial;
    /// <summary>Gets coverage of recognized WordprocessingML revision markers in accepted-state import.</summary>
    public InspectionScope Revisions { get; }
    /// <summary>Gets coverage of supported appearance and font checks. No rendering comparison is performed.</summary>
    public InspectionScope Appearance { get; }
    /// <summary>Gets whether the selected destination was paginated during inspection.</summary>
    public InspectionScope Layout { get; }
    /// <summary>Gets writer coverage. Preflight never serializes the document.</summary>
    public InspectionScope Serialization { get; } = InspectionScope.Unassessed;
}
