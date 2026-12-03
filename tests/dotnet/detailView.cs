namespace rhino3dm_test;

using Rhino.DocObjects;
using Rhino.FileIO;
using Rhino.Geometry;

public class DetailViewTests
{
    // (page name, DetailView) for each detail in File3dm f, in file order
    static List<(string? Page, DetailView Detail)> Details(File3dm f)
    {
        var pages = new Dictionary<Guid, string>();
        foreach (var v in f.Views)
            if (v.ViewType == ViewType.PageView) pages[v.Viewport.Id] = v.Name;
        var found = new List<(string?, DetailView)>();
        foreach (var o in f.Objects)
            if (o.Geometry is DetailView d) found.Add((pages.GetValueOrDefault(o.Attributes.ViewportId), d));
        return found;
    }

    // The details on a model's layouts read as DetailView, in page space, on the page they belong to.
    [Test]
    public void DetailViewsAreReadFromLayouts()
    {
        var f = Helpers.ReadModel("layouts.3dm");
        Assert.That(Details(f).Select(x => x.Page), Is.EqualTo(new[] { "Page 1", "Page 1", "Page 1", "Page 2", "Page 2" }));
        foreach (var o in f.Objects)
            if (o.Geometry is DetailView)
                Assert.That(o.Attributes.Space, Is.EqualTo(ActiveSpace.PageSpace));
    }

    // The details in layouts.3dm are parallel, unlocked, at the scales they were saved with.
    [Test]
    public void DetailViewProjection()
    {
        var found = Details(Helpers.ReadModel("layouts.3dm")).Select(x => x.Detail).ToList();
        Assert.That(found.All(d => d.IsParallelProjection && !d.IsPerspectiveProjection), Is.True);
        Assert.That(found.Any(d => d.IsProjectionLocked), Is.False);
        Assert.That(found.Select(d => d.PageToModelRatio),
            Is.EqualTo(new[] { 1.5942512296840043, 1.5942512296840043, 1.0276937881305945, 1.2620815807994923, 1.5942512296840043 }));
    }

    // IsProjectionLocked and IsPerspectiveProjection can be set; a perspective detail has PageToModelRatio 0.
    [Test]
    public void DetailViewSetProjection()
    {
        var d = Details(Helpers.ReadModel("layouts.3dm"))[0].Detail;
        d.IsProjectionLocked = true;
        Assert.That(d.IsProjectionLocked, Is.True);
        d.IsPerspectiveProjection = true;
        Assert.That((d.IsParallelProjection, d.IsPerspectiveProjection, d.PageToModelRatio), Is.EqualTo((false, true, 0.0)));
    }

    // SetScale sets a parallel detail's page-to-model ratio; a perspective detail refuses it.
    [Test]
    public void DetailViewSetScale()
    {
        var d = Details(Helpers.ReadModel("layouts.3dm"))[0].Detail;
        Assert.That(d.SetScale(1, Rhino.LengthUnit.Meters, 10, Rhino.LengthUnit.Millimeters), Is.True);
        Assert.That(d.PageToModelRatio, Is.EqualTo(0.01));
        Assert.That(d.SetScale(1, Rhino.LengthUnit.Inches, 1, Rhino.LengthUnit.Inches), Is.True);
        Assert.That(d.PageToModelRatio, Is.EqualTo(1.0));
        d.IsPerspectiveProjection = true;
        Assert.That(d.SetScale(1, Rhino.LengthUnit.Meters, 10, Rhino.LengthUnit.Millimeters), Is.False);
    }
}
