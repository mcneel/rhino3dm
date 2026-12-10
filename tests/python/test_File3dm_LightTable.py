import unittest
import rhino3dm


def _point_light():
    light = rhino3dm.Light()
    light.LightStyle = rhino3dm.LightStyle.WorldPoint
    light.Location = rhino3dm.Point3d(1, 2, 3)
    return light


class TestFile3dmLightTable(unittest.TestCase):
    def test_lightTableAdd(self):
        """AllLights.Add adds a light and returns its index; the table yields it as a File3dmObject whose geometry is the light."""
        f = rhino3dm.File3dm()
        self.assertEqual(f.AllLights.Add(_point_light()), 0)
        self.assertEqual(len(f.AllLights), 1)
        light = f.AllLights[0].Geometry
        self.assertIsInstance(light, rhino3dm.Light)
        self.assertTrue(light.IsPointLight)
        self.assertEqual(light.Location, rhino3dm.Point3d(1, 2, 3))

    def test_lightTableRoundTrip(self):
        """A light added to AllLights is written and read back."""
        f = rhino3dm.File3dm()
        f.AllLights.Add(_point_light())
        back = rhino3dm.File3dm.FromByteArray(f.ToByteArray())
        self.assertEqual([o.Geometry.Location for o in back.AllLights], [rhino3dm.Point3d(1, 2, 3)])


if __name__ == '__main__':
    unittest.main()
