namespace rhino3dm_test;

using Rhino.DocObjects;
using Rhino.FileIO;
using Rhino.Geometry;

public class File3dm_MarkupTable_Tests
{
    // AllMarkups.Add adds a markup, found by name, and it is written and read back.
    [Test]
    public void MarkupTableAdd()
    {
        var f = new File3dm();
        f.AllMarkups.Add(new Markup { Name = "review" });
        Assert.That(f.AllMarkups.Count, Is.EqualTo(1));
        Assert.That(f.AllMarkups.FindName("review").Name, Is.EqualTo("review"));
        var back = File3dm.FromByteArray(f.ToByteArray());
        Assert.That(back.AllMarkups.Select(x => x.Name), Is.EqualTo(new[] { "review" }));
    }

    // Markup.Viewport is a copy of the view the markup was made in: editing it leaves the markup alone.
    [Test]
    public void MarkupViewportIsACopy()
    {
        var m = new Markup();
        var vp = m.Viewport;
        Assert.That(vp, Is.Not.Null);
        var before = m.Viewport.CameraLocation;
        Assert.That(vp.SetCameraLocation(new Point3d(1, 2, 3)), Is.True);
        Assert.That(vp.CameraLocation, Is.EqualTo(new Point3d(1, 2, 3)));
        Assert.That(m.Viewport.CameraLocation, Is.EqualTo(before));
    }
}
