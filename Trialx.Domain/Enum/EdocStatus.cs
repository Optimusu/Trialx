namespace Trialx.Domain.Enum;

public enum EdocStatus
{
    Blank = 1,       // Default for non-relevant or unclassified files
    Current = 2,     // Active and valid document
    Revision = 3,    // Under modification or review
    Approved = 4,    // Officially validated
    Obsolete = 5,    // Replaced or no longer in use
    Signed = 6       // Legally or formally signed
}