import unittest
import rhino3dm


class TestFile3dmMarkupTable(unittest.TestCase):
    def test_markupTableAdd(self):
        """AllMarkups.Add adds a markup, found by name, and it is written and read back."""
        f = rhino3dm.File3dm()
        m = rhino3dm.Markup()
        m.Name = 'review'
        f.AllMarkups.Add(m)
        self.assertEqual(len(f.AllMarkups), 1)
        self.assertEqual(f.AllMarkups.FindName('review').Name, 'review')
        back = rhino3dm.File3dm.FromByteArray(f.ToByteArray())
        self.assertEqual([x.Name for x in back.AllMarkups], ['review'])

    def test_markupViewportIsACopy(self):
        """Markup.Viewport is a copy of the view the markup was made in: editing it leaves the markup alone."""
        m = rhino3dm.Markup()
        vp = m.Viewport
        self.assertIsInstance(vp, rhino3dm.ViewportInfo)
        before = m.Viewport.CameraLocation
        self.assertTrue(vp.SetCameraLocation(rhino3dm.Point3d(1, 2, 3)))
        self.assertEqual(vp.CameraLocation, rhino3dm.Point3d(1, 2, 3))
        self.assertEqual(m.Viewport.CameraLocation, before)


if __name__ == '__main__':
    unittest.main()
