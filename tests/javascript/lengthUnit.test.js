const rhino3dm = require('rhino3dm')
const helpers = require('./helpers')

let rhino
beforeAll(async () => {
  rhino = await rhino3dm()
})

test('lengthUnitKnownUnits', () => {
  // the known units carry their unit system, name and meters per unit
  const LU = rhino.LengthUnit
  expect(LU.millimeters.name).toBe('millimeters')
  expect(LU.meters.toUnitSystem()).toEqual([rhino.UnitSystem.Meters, 1.0])
  expect(LU.inches.toUnitSystem()).toEqual([rhino.UnitSystem.Inches, 0.0254])
  expect(LU.isNone(LU.none)).toBe(true)
  expect(LU.isUnset(LU.unset)).toBe(true)
})

test('lengthUnitScale', () => {
  // scale and size convert between units
  const LU = rhino.LengthUnit
  helpers.approx(LU.scale(LU.inches, LU.millimeters), 25.4, 1e-12)
  helpers.approx(LU.feet.size(LU.inches), 12.0, 1e-12)
})

test('lengthUnitEqualsAndCompareTo', () => {
  // equals compares the unit system; compareTo orders by size
  const LU = rhino.LengthUnit
  expect(LU.fromKnownUnitSystem(rhino.UnitSystem.Feet).equals(LU.feet)).toBe(true)
  expect(LU.feet.equals(LU.yards)).toBe(false)
  expect(LU.millimeters.compareTo(LU.meters)).toBe(-1)
  expect(LU.miles.compareTo(LU.kilometers)).toBe(1)
  expect(LU.centimeters.compareTo(LU.centimeters)).toBe(0)
})

test('lengthUnitFromKnownUnitSystem', () => {
  // fromKnownUnitSystem maps CustomUnits to None and Unset to Unset
  const LU = rhino.LengthUnit
  expect(LU.isNone(LU.fromKnownUnitSystem(rhino.UnitSystem.CustomUnits))).toBe(true)
  expect(LU.isUnset(LU.fromKnownUnitSystem(rhino.UnitSystem.Unset))).toBe(true)
})

test('lengthUnitIsKnown', () => {
  // isKnownLengthUnit and isKnownUnitSystem return [success, value]
  const LU = rhino.LengthUnit
  const [ok, unit] = LU.isKnownLengthUnit(rhino.UnitSystem.Yards)
  expect(ok).toBe(true)
  expect(unit.equals(LU.yards)).toBe(true)
  expect(LU.isKnownLengthUnit(rhino.UnitSystem.CustomUnits)[0]).toBe(false)
  expect(LU.meters.isKnownUnitSystem()).toEqual([true, rhino.UnitSystem.Meters])
})

test('lengthUnitCustom', () => {
  // fromCustomUnitSystem makes a named unit of a given size; a bad size throws
  const LU = rhino.LengthUnit
  const smoot = LU.fromCustomUnitSystem('smoot', 1.7018, rhino.UnitSystem.Meters)
  expect(LU.isCustom(smoot)).toBe(true)
  expect(smoot.name).toBe('smoot')
  expect(smoot.toUnitSystem()).toEqual([rhino.UnitSystem.CustomUnits, 1.7018])
  expect(smoot.isKnownUnitSystem()[0]).toBe(false)
  helpers.raises(rhino, () => LU.fromCustomUnitSystem('none', 0.0, rhino.UnitSystem.Meters), /Unit size/)
})

test('file3dmSettingsModelUnits', () => {
  // modelUnits and pageUnits read and write the model's length units, custom ones included
  const f = new rhino.File3dm()
  f.settings.modelUnits = rhino.LengthUnit.feet
  expect(f.settings.modelUnitSystem).toBe(rhino.UnitSystem.Feet)
  expect(f.settings.modelUnits.equals(rhino.LengthUnit.feet)).toBe(true)
  f.settings.pageUnits = rhino.LengthUnit.fromCustomUnitSystem('smoot', 1.7018, rhino.UnitSystem.Meters)
  const page = f.settings.pageUnits
  expect([page.name, page.toUnitSystem()]).toEqual(['smoot', [rhino.UnitSystem.CustomUnits, 1.7018]])
})

test('lengthUnitOverloadsMatchUnitSystem', () => {
  // the LengthUnit overloads give what their UnitSystem siblings give for the same unit
  const S = new rhino.DimensionStyle()
  const P = (x, y) => ({ X: x, Y: y, Z: 0 })
  const ld = rhino.LinearDimension.create(rhino.AnnotationType.Aligned, S, rhino.Plane.worldXY, { X: 1, Y: 0, Z: 0 }, P(0, 0), P(4, 1), P(2, 3), 0.0)
  expect(ld.getDistanceDisplayText(rhino.LengthUnit.inches, S)).toBe(ld.getDistanceDisplayText(rhino.UnitSystem.Inches, S))
  ld.updateDimensionText(S, rhino.LengthUnit.feet)
  const byUnit = ld.plainText
  ld.updateDimensionText(S, rhino.UnitSystem.Feet)
  expect(byUnit).toBe(ld.plainText)
})

test('earthAnchorModelToEarthUsesTheModelUnit', () => {
  // getModelToEarthTransform scales elevation by the model unit's meters per unit (M22): feet 0.3048, not 1;
  // a custom unit keeps its size (RH-100896)
  const a = new rhino.EarthAnchorPoint()
  a.earthBasepointLatitude = 45.0
  a.earthBasepointLongitude = 10.0
  expect(a.getModelToEarthTransform(rhino.UnitSystem.Meters).M22).toBe(1)
  expect(a.getModelToEarthTransform(rhino.UnitSystem.Feet).M22).toBeCloseTo(0.3048, 12)
  expect(a.getModelToEarthTransform(rhino.UnitSystem.Inches).M22).toBeCloseTo(0.0254, 12)
  expect(a.getModelToEarthTransform(rhino.LengthUnit.feet).M22).toBeCloseTo(0.3048, 12)
  const smoot = rhino.LengthUnit.fromCustomUnitSystem('smoot', 1.7018, rhino.UnitSystem.Meters)
  expect(a.getModelToEarthTransform(smoot).M22).toBeCloseTo(1.7018, 12)
})
