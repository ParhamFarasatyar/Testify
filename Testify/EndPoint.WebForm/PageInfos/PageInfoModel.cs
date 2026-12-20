using EndPoint.WebForm.Extensions;

namespace EndPoint.WebForm.PageInfos;

public class PageInfoModel
{
    public PageInfoModel()
    {
    }

    public PageInfoModel(string url) : this(null, url)
    {
    }

    public PageInfoModel(string title, string url)
    {
        Title = title;
        Url = url;
    }

    public string Title { get; set; }

    public string Url { get; set; }

    public PageInfoModel Format(params object[] args)
    {
        return new PageInfoModel(Title, Url.Format(args));
    }

    public static implicit operator string(PageInfoModel page) => page?.Url ?? "";

    public override string ToString()
    {
        return Url;
    }
}