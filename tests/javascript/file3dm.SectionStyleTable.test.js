const rhino3dm = require('rhino3dm')

let rhino
beforeAll(async () => {
  rhino = await rhino3dm()
})

test('sectionStyleTableAdd', () => {
  // allSectionStyles.add adds a section style, found by name, and it is written and read back
  const f = new rhino.File3dm()
  const s = new rhino.SectionStyle()
  s.name = 'cut'
  s.hatchScale = 2.5
  f.allSectionStyles.add(s)
  expect(f.allSectionStyles.count).toBe(1)
  expect(f.allSectionStyles.findName('cut').hatchScale).toBe(2.5)
  const back = rhino.File3dm.fromByteArray(f.toByteArray())
  expect([...back.allSectionStyles].map(x => [x.name, x.hatchScale])).toEqual([['cut', 2.5]])
})
