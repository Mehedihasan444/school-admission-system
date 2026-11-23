using Admission.Common.Errors;

namespace Admission.Common.Paging;

public readonly record struct PageRequest
{
  private const int DefaultSize = 20;
  private const int MaxSize = 100;
  private const int MaxPage = 100_000;

  public int Page { get; }
  public int Size { get; }
  public int Offset => (Page - 1) * Size;

  public PageRequest(int? page, int? size)
  {
    Page = page ?? 1;
    Size = size ?? DefaultSize;

    if (Page is < 1 or > MaxPage)
      throw AppException.ValidationError("page", $"must be 1 to {MaxPage}");
    if (Size is < 1 or > MaxSize)
      throw AppException.ValidationError("pageSize", $"must be 1 to {MaxSize}");
  }
}
