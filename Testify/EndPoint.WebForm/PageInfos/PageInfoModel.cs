using EndPoint.WebForm.Extensions;

namespace EndPoint.WebForm.PageInfos;

public class PageInfoModel
{
    public string Title { get; set; }
    
    public string Url { get; set; }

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

    public PageInfoModel Format(params object[] args) => new (Title, Url.Format(args));

    public override string ToString() => Url;
}