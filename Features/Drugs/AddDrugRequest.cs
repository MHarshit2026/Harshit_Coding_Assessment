namespace Harshit_Coding_Assessment.Features.Drugs;

// What the "add medicine" form submits - deliberately separate from Drug so the
// caller can never set the Id themselves.
public record AddDrugRequest(
    string FullName,
    string Notes,
    DateTime ExpiryDate,
    int Quantity,
    decimal Price,
    string Brand);
