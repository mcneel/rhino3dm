import unittest
import rhino3dm
from rhino3dm import LengthUnit, UnitSystem


class TestLengthUnit(unittest.TestCase):
    def test_lengthUnitKnownUnits(self):
        """The known units carry their unit system, name and meters per unit."""
        self.assertEqual(LengthUnit.Millimeters.Name, 'millimeters')
        self.assertEqual(LengthUnit.Meters.ToUnitSystem(), (UnitSystem.Meters, 1.0))
        self.assertEqual(LengthUnit.Inches.ToUnitSystem(), (UnitSystem.Inches, 0.0254))
        self.assertTrue(LengthUnit.IsNone(LengthUnit.None_))
        self.assertTrue(LengthUnit.IsUnset(LengthUnit.Unset))

    def test_lengthUnitScale(self):
        """Scale and Size convert between units."""
        self.assertAlmostEqual(LengthUnit.Scale(LengthUnit.Inches, LengthUnit.Millimeters), 25.4, places=12)
        self.assertAlmostEqual(LengthUnit.Feet.Size(LengthUnit.Inches), 12.0, places=12)

    def test_lengthUnitEqualsAndCompareTo(self):
        """Equals compares the unit system; CompareTo orders by size."""
        self.assertTrue(LengthUnit.FromKnownUnitSystem(UnitSystem.Feet).Equals(LengthUnit.Feet))
        self.assertFalse(LengthUnit.Feet.Equals(LengthUnit.Yards))
        self.assertEqual(LengthUnit.Millimeters.CompareTo(LengthUnit.Meters), -1)
        self.assertEqual(LengthUnit.Miles.CompareTo(LengthUnit.Kilometers), 1)
        self.assertEqual(LengthUnit.Centimeters.CompareTo(LengthUnit.Centimeters), 0)

    def test_lengthUnitFromKnownUnitSystem(self):
        """FromKnownUnitSystem maps CustomUnits to None and Unset to Unset."""
        self.assertTrue(LengthUnit.IsNone(LengthUnit.FromKnownUnitSystem(UnitSystem.CustomUnits)))
        self.assertTrue(LengthUnit.IsUnset(LengthUnit.FromKnownUnitSystem(UnitSystem.Unset)))

    def test_lengthUnitIsKnown(self):
        """IsKnownLengthUnit and IsKnownUnitSystem return (success, value)."""
        ok, unit = LengthUnit.IsKnownLengthUnit(UnitSystem.Yards)
        self.assertTrue(ok)
        self.assertTrue(unit.Equals(LengthUnit.Yards))
        self.assertEqual(LengthUnit.IsKnownLengthUnit(UnitSystem.CustomUnits)[0], False)
        self.assertEqual(LengthUnit.Meters.IsKnownUnitSystem(), (True, UnitSystem.Meters))

    def test_lengthUnitCustom(self):
        """FromCustomUnitSystem makes a named unit of a given size; a bad size throws."""
        smoot = LengthUnit.FromCustomUnitSystem('smoot', 1.7018, UnitSystem.Meters)
        self.assertTrue(LengthUnit.IsCustom(smoot))
        self.assertEqual(smoot.Name, 'smoot')
        self.assertEqual(smoot.ToUnitSystem(), (UnitSystem.CustomUnits, 1.7018))
        self.assertFalse(smoot.IsKnownUnitSystem()[0])
        with self.assertRaises(ValueError):
            LengthUnit.FromCustomUnitSystem('none', 0.0, UnitSystem.Meters)

    def test_file3dmSettingsModelUnits(self):
        """ModelUnits and PageUnits read and write the model's length units, custom ones included."""
        f = rhino3dm.File3dm()
        f.Settings.ModelUnits = LengthUnit.Feet
        self.assertEqual(f.Settings.ModelUnitSystem, UnitSystem.Feet)
        self.assertTrue(f.Settings.ModelUnits.Equals(LengthUnit.Feet))
        f.Settings.PageUnits = LengthUnit.FromCustomUnitSystem('smoot', 1.7018, UnitSystem.Meters)
        page = f.Settings.PageUnits
        self.assertEqual((page.Name, page.ToUnitSystem()), ('smoot', (UnitSystem.CustomUnits, 1.7018)))

    def test_lengthUnitOverloadsMatchUnitSystem(self):
        """The LengthUnit overloads give what their UnitSystem siblings give for the same unit."""
        P, S = rhino3dm.Point3d, rhino3dm.DimensionStyle()
        ld = rhino3dm.LinearDimension.Create(rhino3dm.AnnotationType.Aligned, S, rhino3dm.Plane.WorldXY,
                                             rhino3dm.Vector3d(1, 0, 0), P(0, 0, 0), P(4, 1, 0), P(2, 3, 0), 0.0)
        self.assertEqual(ld.GetDistanceDisplayText(LengthUnit.Inches, S), ld.GetDistanceDisplayText(UnitSystem.Inches, S))
        ld.UpdateDimensionText(S, LengthUnit.Feet)
        by_unit = ld.PlainText
        ld.UpdateDimensionText(S, UnitSystem.Feet)
        self.assertEqual(by_unit, ld.PlainText)


    def test_earthAnchorModelToEarthUsesTheModelUnit(self):
        """GetModelToEarthTransform scales elevation by the model unit's meters per unit (M22): feet 0.3048, not 1;
        a custom unit keeps its size (RH-100896)."""
        a = rhino3dm.EarthAnchorPoint()
        a.EarthBasepointLatitude = 45.0
        a.EarthBasepointLongitude = 10.0
        self.assertEqual(a.GetModelToEarthTransform(UnitSystem.Meters).M22, 1.0)
        self.assertAlmostEqual(a.GetModelToEarthTransform(UnitSystem.Feet).M22, 0.3048, delta=1e-12)
        self.assertAlmostEqual(a.GetModelToEarthTransform(UnitSystem.Inches).M22, 0.0254, delta=1e-12)
        self.assertAlmostEqual(a.GetModelToEarthTransform(LengthUnit.Feet).M22, 0.3048, delta=1e-12)
        smoot = LengthUnit.FromCustomUnitSystem('smoot', 1.7018, UnitSystem.Meters)
        self.assertAlmostEqual(a.GetModelToEarthTransform(smoot).M22, 1.7018, delta=1e-12)


if __name__ == '__main__':
    unittest.main()
