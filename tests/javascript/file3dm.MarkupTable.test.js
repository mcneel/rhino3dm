const rhino3dm = require('rhino3dm')

let rhino
beforeAll(async () => {
  rhino = await rhino3dm()
})

const xyz = p => [p.X, p.Y, p.Z]

test('markupTableAdd', () => {
  // allMarkups.add adds a markup, found by name, and it is written and read back
  const f = new rhino.File3dm()
  const m = new rhino.Markup()
  m.name = 'review'
  f.allMarkups.add(m)
  expect(f.allMarkups.count).toBe(1)
  expect(f.allMarkups.findName('review').name).toBe('review')
  const back = rhino.File3dm.fromByteArray(f.toByteArray())
  expect([...back.allMarkups].map(x => x.name)).toEqual(['review'])
})

test('markupViewportIsACopy', () => {
  // Markup.viewport is a copy of the view the markup was made in: editing it leaves the markup alone
  const m = new rhino.Markup()
  const vp = m.viewport
  expect(vp).toBeInstanceOf(rhino.ViewportInfo)
  const before = xyz(m.viewport.cameraLocation)
  expect(vp.setCameraLocation(new rhino.Point3d(1, 2, 3))).toBe(true)
  expect(xyz(vp.cameraLocation)).toEqual([1, 2, 3])
  expect(xyz(m.viewport.cameraLocation)).toEqual(before)
})
