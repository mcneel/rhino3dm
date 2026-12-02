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


if __name__ == '__main__':
    unittest.main()
