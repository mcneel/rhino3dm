namespace rhino3dm_test;

using Rhino;
using Rhino.FileIO;

public class LengthUnitTests
{
    // The known units carry their unit system, name and meters per unit.
    [Test]
    public void LengthUnitKnownUnits()
    {
        Assert.That(LengthUnit.Millimeters.Name, Is.EqualTo("millimeters"));
        Assert.That(LengthUnit.Meters.ToUnitSystem(out var m), Is.EqualTo(UnitSystem.Meters));
        Assert.That(m, Is.EqualTo(1.0));
        Assert.That(LengthUnit.Inches.ToUnitSystem(out var i), Is.EqualTo(UnitSystem.Inches));
        Assert.That(i, Is.EqualTo(0.0254));
        Assert.That(LengthUnit.IsNone(LengthUnit.None), Is.True);
        Assert.That(LengthUnit.IsUnset(LengthUnit.Unset), Is.True);
    }

    // Scale and Size convert between units.
    [Test]
    public void LengthUnitScale()
    {
        Assert.That(LengthUnit.Scale(LengthUnit.Inches, LengthUnit.Millimeters), Is.EqualTo(25.4).Within(1e-12));
        Assert.That(LengthUnit.Feet.Size(LengthUnit.Inches), Is.EqualTo(12.0).Within(1e-12));
    }

    // Equals compares the unit system; CompareTo orders by size.
    [Test]
    public void LengthUnitEqualsAndCompareTo()
    {
        Assert.That(LengthUnit.FromKnownUnitSystem(UnitSystem.Feet).Equals(LengthUnit.Feet), Is.True);
        Assert.That(LengthUnit.Feet.Equals(LengthUnit.Yards), Is.False);
        Assert.That(LengthUnit.Millimeters.CompareTo(LengthUnit.Meters), Is.EqualTo(-1));
        Assert.That(LengthUnit.Miles.CompareTo(LengthUnit.Kilometers), Is.EqualTo(1));
        Assert.That(LengthUnit.Centimeters.CompareTo(LengthUnit.Centimeters), Is.EqualTo(0));
    }

    // FromKnownUnitSystem maps CustomUnits to None and Unset to Unset.
    [Test]
    public void LengthUnitFromKnownUnitSystem()
    {
        Assert.That(LengthUnit.IsNone(LengthUnit.FromKnownUnitSystem(UnitSystem.CustomUnits)), Is.True);
        Assert.That(LengthUnit.IsUnset(LengthUnit.FromKnownUnitSystem(UnitSystem.Unset)), Is.True);
    }

    // IsKnownLengthUnit and IsKnownUnitSystem report success and the value.
    [Test]
    public void LengthUnitIsKnown()
    {
        Assert.That(LengthUnit.IsKnownLengthUnit(UnitSystem.Yards, out var unit), Is.True);
        Assert.That(unit.Equals(LengthUnit.Yards), Is.True);
        Assert.That(LengthUnit.IsKnownLengthUnit(UnitSystem.CustomUnits, out _), Is.False);
        Assert.That(LengthUnit.Meters.IsKnownUnitSystem(out var us), Is.True);
        Assert.That(us, Is.EqualTo(UnitSystem.Meters));
    }

    // FromCustomUnitSystem makes a named unit of a given size; a bad size throws.
    [Test]
    public void LengthUnitCustom()
    {
        var smoot = LengthUnit.FromCustomUnitSystem("smoot", 1.7018, UnitSystem.Meters);
        Assert.That(LengthUnit.IsCustom(smoot), Is.True);
        Assert.That(smoot.Name, Is.EqualTo("smoot"));
        Assert.That(smoot.ToUnitSystem(out var mpu), Is.EqualTo(UnitSystem.CustomUnits));
        Assert.That(mpu, Is.EqualTo(1.7018));
        Assert.That(smoot.IsKnownUnitSystem(out _), Is.False);
        Assert.Throws<ArgumentException>(() => LengthUnit.FromCustomUnitSystem("none", 0.0, UnitSystem.Meters));
    }

    // ModelUnits and PageUnits read and write the model's length units, custom ones included.
    [Test]
    public void File3dmSettingsModelUnits()
    {
        var f = new File3dm();
        f.Settings.ModelUnits = LengthUnit.Feet;
        Assert.That(f.Settings.ModelUnitSystem, Is.EqualTo(UnitSystem.Feet));
        Assert.That(f.Settings.ModelUnits.Equals(LengthUnit.Feet), Is.True);
        f.Settings.PageUnits = LengthUnit.FromCustomUnitSystem("smoot", 1.7018, UnitSystem.Meters);
        var page = f.Settings.PageUnits;
        Assert.That(page.Name, Is.EqualTo("smoot"));
        Assert.That(page.ToUnitSystem(out var mpu), Is.EqualTo(UnitSystem.CustomUnits));
        Assert.That(mpu, Is.EqualTo(1.7018));
    }

    // The LengthUnit overloads give what their UnitSystem siblings give for the same unit.
    [Test]
    public void LengthUnitOverloadsMatchUnitSystem()
    {
        var s = new Rhino.DocObjects.DimensionStyle();
        var ld = Rhino.Geometry.LinearDimension.Create(Rhino.Geometry.AnnotationType.Aligned, s, Rhino.Geometry.Plane.WorldXY,
            new Rhino.Geometry.Vector3d(1, 0, 0), new Rhino.Geometry.Point3d(0, 0, 0), new Rhino.Geometry.Point3d(4, 1, 0),
            new Rhino.Geometry.Point3d(2, 3, 0), 0.0);
        Assert.That(ld.GetDistanceDisplayText(LengthUnit.Inches, s), Is.EqualTo(ld.GetDistanceDisplayText(UnitSystem.Inches, s)));
        ld.UpdateDimensionText(s, LengthUnit.Feet);
        var byUnit = ld.PlainText;
        ld.UpdateDimensionText(s, UnitSystem.Feet);
        Assert.That(byUnit, Is.EqualTo(ld.PlainText));
    }

    // GetModelToEarthTransform scales elevation by the model unit's meters per unit (M22): feet 0.3048, not 1;
    // a custom unit keeps its size (RH-100896).
    [Test]
    public void EarthAnchorModelToEarthUsesTheModelUnit()
    {
        var a = new Rhino.DocObjects.EarthAnchorPoint { EarthBasepointLatitude = 45.0, EarthBasepointLongitude = 10.0 };
#pragma warning disable CS0618 // the UnitSystem overload is [Obsolete]: it is the one py/js have
        Assert.That(a.GetModelToEarthTransform(UnitSystem.Feet).M22, Is.EqualTo(0.3048).Within(1e-12));
#pragma warning restore CS0618
        Assert.That(a.GetModelToEarthTransform(LengthUnit.Feet).M22, Is.EqualTo(0.3048).Within(1e-12));
        var smoot = LengthUnit.FromCustomUnitSystem("smoot", 1.7018, UnitSystem.Meters);
        Assert.That(a.GetModelToEarthTransform(smoot).M22, Is.EqualTo(1.7018).Within(1e-12));
    }
}
