namespace rhino3dm_test;

using Rhino.FileIO;
using Rhino.Geometry;

public class File3dm_LightTable_Tests
{
    static Light PointLight() => new Light { LightStyle = LightStyle.WorldPoint, Location = new Point3d(1, 2, 3) };

    // AllLights.Add adds a light and returns its index; the table yields it as a File3dmObject whose geometry is the light.
    [Test]
    public void LightTableAdd()
    {
        var f = new File3dm();
        Assert.That(f.AllLights.Add(PointLight()), Is.EqualTo(0));
        Assert.That(f.AllLights.Count, Is.EqualTo(1));
        var light = f.AllLights.FindIndex(0).Geometry as Light;
        Assert.That(light, Is.Not.Null);
        Assert.That(light!.IsPointLight, Is.True);
        Assert.That(light.Location, Is.EqualTo(new Point3d(1, 2, 3)));
    }

    // A light added to AllLights is written and read back.
    [Test]
    public void LightTableRoundTrip()
    {
        var f = new File3dm();
        f.AllLights.Add(PointLight());
        var back = File3dm.FromByteArray(f.ToByteArray());
        Assert.That(back.AllLights.Select(o => ((Light)o.Geometry).Location), Is.EqualTo(new[] { new Point3d(1, 2, 3) }));
    }
}
