import unittest
import rhino3dm
import helpers


def details(f):
    """(page name, DetailView) for each detail in File3dm `f`, in file order"""
    pages = {v.Viewport.Id: v.Name for v in f.Views if v.ViewType == rhino3dm.ViewType.PageView}
    return [(pages.get(o.Attributes.ViewportId), o.Geometry) for o in f.Objects
            if isinstance(o.Geometry, rhino3dm.DetailView)]


class TestDetailView(unittest.TestCase):
    def test_detailViewsAreReadFromLayouts(self):
        """The details on a model's layouts read as DetailView, in page space, on the page they belong to."""
        f = helpers.read_model('layouts.3dm')
        found = details(f)
        self.assertEqual([page for page, _ in found], ['Page 1', 'Page 1', 'Page 1', 'Page 2', 'Page 2'])
        for o in f.Objects:
            if isinstance(o.Geometry, rhino3dm.DetailView):
                self.assertEqual(o.Attributes.Space, rhino3dm.ActiveSpace.PageSpace)

    def test_detailViewProjection(self):
        """The details in layouts.3dm are parallel, unlocked, at the scales they were saved with."""
        found = [d for _, d in details(helpers.read_model('layouts.3dm'))]
        self.assertTrue(all(d.IsParallelProjection and not d.IsPerspectiveProjection for d in found))
        self.assertFalse(any(d.IsProjectionLocked for d in found))
        self.assertEqual([d.PageToModelRatio for d in found],
                         [1.5942512296840043, 1.5942512296840043, 1.0276937881305945, 1.2620815807994923, 1.5942512296840043])

    def test_detailViewSetProjection(self):
        """IsProjectionLocked and IsPerspectiveProjection can be set; a perspective detail has PageToModelRatio 0."""
        d = details(helpers.read_model('layouts.3dm'))[0][1]
        d.IsProjectionLocked = True
        self.assertTrue(d.IsProjectionLocked)
        d.IsPerspectiveProjection = True
        self.assertEqual((d.IsParallelProjection, d.IsPerspectiveProjection, d.PageToModelRatio), (False, True, 0))

    def test_detailViewSetScale(self):
        """SetScale sets a parallel detail's page-to-model ratio; a perspective detail refuses it."""
        d = details(helpers.read_model('layouts.3dm'))[0][1]
        self.assertTrue(d.SetScale(1, rhino3dm.LengthUnit.Meters, 10, rhino3dm.LengthUnit.Millimeters))
        self.assertEqual(d.PageToModelRatio, 0.01)
        self.assertTrue(d.SetScale(1, rhino3dm.LengthUnit.Inches, 1, rhino3dm.LengthUnit.Inches))
        self.assertEqual(d.PageToModelRatio, 1)
        d.IsPerspectiveProjection = True
        self.assertFalse(d.SetScale(1, rhino3dm.LengthUnit.Meters, 10, rhino3dm.LengthUnit.Millimeters))


    def test_detailViewViewportReadsTheDetail(self):
        """Viewport (RH-100897) is the detail's camera: parallel like the detail, and it follows the detail's projection."""
        found = [d for _, d in details(helpers.read_model('layouts.3dm'))]
        self.assertTrue(all(d.Viewport.IsParallelProjection for d in found))
        d = found[0]
        d.IsPerspectiveProjection = True
        self.assertTrue(d.Viewport.IsPerspectiveProjection)

    def test_detailViewViewportEditsTheDetail(self):
        """Edits made through Viewport change the detail (RH-100897)."""
        d = details(helpers.read_model('layouts.3dm'))[0][1]
        vp = d.Viewport
        self.assertTrue(vp.ChangeToPerspectiveProjection(50, True, 35))
        self.assertEqual((d.IsParallelProjection, d.IsPerspectiveProjection, d.PageToModelRatio), (False, True, 0))
        self.assertTrue(vp.SetCameraLocation(rhino3dm.Point3d(1, 2, 3)))
        self.assertEqual(d.Viewport.CameraLocation, rhino3dm.Point3d(1, 2, 3))


if __name__ == '__main__':
    unittest.main()
