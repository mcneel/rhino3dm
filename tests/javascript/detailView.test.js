const rhino3dm = require('rhino3dm')
const helpers = require('./helpers')

let rhino
beforeAll(async () => {
  rhino = await rhino3dm()
})

// [page name, DetailView] for each detail in File3dm f, in file order
function details(f) {
  const pages = {}
  for (const v of f.views) if (v.viewType === rhino.ViewType.PageView) pages[v.viewport.id] = v.name
  const found = []
  for (const o of f.objects) {
    const g = o.geometry
    if (g instanceof rhino.DetailView) found.push([pages[o.attributes.viewportId], g])
  }
  return found
}

test('detailViewsAreReadFromLayouts', () => {
  // the details on a model's layouts read as DetailView, in page space, on the page they belong to
  const f = helpers.readModel(rhino, 'layouts.3dm')
  expect(details(f).map(([page]) => page)).toEqual(['Page 1', 'Page 1', 'Page 1', 'Page 2', 'Page 2'])
  for (const o of f.objects) {
    if (o.geometry instanceof rhino.DetailView) expect(o.attributes.space).toBe(rhino.ActiveSpace.PageSpace)
  }
})

test('detailViewProjection', () => {
  // the details in layouts.3dm are parallel, unlocked, at the scales they were saved with
  const found = details(helpers.readModel(rhino, 'layouts.3dm')).map(([, d]) => d)
  expect(found.every(d => d.isParallelProjection && !d.isPerspectiveProjection)).toBe(true)
  expect(found.some(d => d.isProjectionLocked)).toBe(false)
  expect(found.map(d => d.pageToModelRatio)).toEqual(
    [1.5942512296840043, 1.5942512296840043, 1.0276937881305945, 1.2620815807994923, 1.5942512296840043])
})

test('detailViewSetProjection', () => {
  // isProjectionLocked and isPerspectiveProjection can be set; a perspective detail has pageToModelRatio 0
  const d = details(helpers.readModel(rhino, 'layouts.3dm'))[0][1]
  d.isProjectionLocked = true
  expect(d.isProjectionLocked).toBe(true)
  d.isPerspectiveProjection = true
  expect([d.isParallelProjection, d.isPerspectiveProjection, d.pageToModelRatio]).toEqual([false, true, 0])
})

test('detailViewSetScale', () => {
  // setScale sets a parallel detail's page-to-model ratio; a perspective detail refuses it
  const d = details(helpers.readModel(rhino, 'layouts.3dm'))[0][1]
  expect(d.setScale(1, rhino.LengthUnit.meters, 10, rhino.LengthUnit.millimeters)).toBe(true)
  expect(d.pageToModelRatio).toBe(0.01)
  expect(d.setScale(1, rhino.LengthUnit.inches, 1, rhino.LengthUnit.inches)).toBe(true)
  expect(d.pageToModelRatio).toBe(1)
  d.isPerspectiveProjection = true
  expect(d.setScale(1, rhino.LengthUnit.meters, 10, rhino.LengthUnit.millimeters)).toBe(false)
})

test('detailViewViewportReadsTheDetail', () => {
  // viewport (RH-100897) is the detail's camera: parallel like the detail, and it follows the detail's projection
  const found = details(helpers.readModel(rhino, 'layouts.3dm')).map(([, d]) => d)
  expect(found.every(d => d.viewport.isParallelProjection)).toBe(true)
  const d = found[0]
  d.isPerspectiveProjection = true
  expect(d.viewport.isPerspectiveProjection).toBe(true)
})

test('detailViewViewportEditsTheDetail', () => {
  // edits made through viewport change the detail (RH-100897)
  const d = details(helpers.readModel(rhino, 'layouts.3dm'))[0][1]
  const vp = d.viewport
  expect(vp.changeToPerspectiveProjection(50, true, 35)).toBe(true)
  expect([d.isParallelProjection, d.isPerspectiveProjection, d.pageToModelRatio]).toEqual([false, true, 0])
  expect(vp.setCameraLocation(new rhino.Point3d(1, 2, 3))).toBe(true)
  const c = d.viewport.cameraLocation
  expect([c.X, c.Y, c.Z]).toEqual([1, 2, 3])
})
