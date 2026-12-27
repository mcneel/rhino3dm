import unittest
import rhino3dm


class TestFile3dmSectionStyleTable(unittest.TestCase):
    def test_sectionStyleTableAdd(self):
        """AllSectionStyles.Add adds a section style, found by name, and it is written and read back."""
        f = rhino3dm.File3dm()
        s = rhino3dm.SectionStyle()
        s.Name = 'cut'
        s.HatchScale = 2.5
        f.AllSectionStyles.Add(s)
        self.assertEqual(len(f.AllSectionStyles), 1)
        self.assertEqual(f.AllSectionStyles.FindName('cut').HatchScale, 2.5)
        back = rhino3dm.File3dm.FromByteArray(f.ToByteArray())
        self.assertEqual([(x.Name, x.HatchScale) for x in back.AllSectionStyles], [('cut', 2.5)])


if __name__ == '__main__':
    unittest.main()
