# GeometryCalculatorConsole (.NET 8)

A simple, **working** console app to compute common **areas (2D)** and **volumes (3D)**.

## Shapes

### Areas
- Rectangle (width, height)
- Circle (radius)
- Triangle (base, height)
- Square (side)
- Parallelogram (base, height)

### Volumes
- Cube (side)
- Cuboid/Rectangular Prism (length, width, height)
- Sphere (radius)
- Cylinder (radius, height)
- Cone (radius, height)

## Notes
- Uses standard formulas (π from `System.Math.PI`).
- Input uses **InvariantCulture** → use dot `.` for decimal separator.
- Non‑negative validation on all inputs.

## Run
```bash
dotnet run
```
