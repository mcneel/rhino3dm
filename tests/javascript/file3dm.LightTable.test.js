const rhino3dm = require('rhino3dm')

let rhino
beforeAll(async () => {
  rhino = await rhino3dm()
})

function pointLight() {
  const light = new rhino.Light()
  light.lightStyle = rhino.LightStyle.WorldPoint
  light.location = new rhino.Point3d(1, 2, 3)
  return light
}

const xyz = p => [p.X, p.Y, p.Z]

test('lightTableAdd', () => {
  // allLights.add adds a light and returns its index; the table yields it as a File3dmObject whose geometry is the light
  const f = new rhino.File3dm()
  expect(f.allLights.add(pointLight())).toBe(0)
  expect(f.allLights.count).toBe(1)
  const light = f.allLights.get(0).geometry
  expect(light).toBeInstanceOf(rhino.Light)
  expect(light.isPointLight).toBe(true)
  expect(xyz(light.location)).toEqual([1, 2, 3])
})

test('lightTableRoundTrip', () => {
  // a light added to allLights is written and read back
  const f = new rhino.File3dm()
  f.allLights.add(pointLight())
  const back = rhino.File3dm.fromByteArray(f.toByteArray())
  expect([...back.allLights].map(o => xyz(o.geometry.location))).toEqual([[1, 2, 3]])
})
