namespace rhino3dm_test;

using Rhino.DocObjects;
using Rhino.FileIO;

public class File3dm_SectionStyleTable_Tests
{
    // AllSectionStyles.Add adds a section style, found by name, and it is written and read back.
    [Test]
    public void SectionStyleTableAdd()
    {
        var f = new File3dm();
        f.AllSectionStyles.Add(new SectionStyle { Name = "cut", HatchScale = 2.5 });
        Assert.That(f.AllSectionStyles.Count, Is.EqualTo(1));
        Assert.That(f.AllSectionStyles.FindName("cut").HatchScale, Is.EqualTo(2.5));
        var back = File3dm.FromByteArray(f.ToByteArray());
        Assert.That(back.AllSectionStyles.Select(x => (x.Name, x.HatchScale)), Is.EqualTo(new[] { ("cut", 2.5) }));
    }
}
