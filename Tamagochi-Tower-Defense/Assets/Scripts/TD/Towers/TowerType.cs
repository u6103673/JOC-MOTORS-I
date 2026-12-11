using System;

[Flags]
public enum TowerType {
    Cannon       = 1,
    Flamethrower = 2,
    Laser        = 4,
    Other        = 8,
    All          = Cannon | Flamethrower | Laser | Other
}