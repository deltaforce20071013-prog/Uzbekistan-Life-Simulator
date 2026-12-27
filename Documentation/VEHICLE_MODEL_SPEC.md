# Original Sedan Model Specification

## Purpose

This document defines the first original passenger car for Uzbekistan Life Simulator. It is a project design target, not a claim that a finished 3D asset already exists.

The first vehicle is a fictional compact/midsize four-door sedan with proportions suitable for Uzbek city and regional roads. Avoid copying a branded production car's exact body design, badges, or distinctive protected styling.

## 1. Target dimensions

All dimensions are in metres. These are initial gameplay dimensions and may be tuned after the first in-engine test.

| Property | Target |
|---|---:|
| Overall length | 4.45 m |
| Overall width (body, excluding mirrors) | 1.76 m |
| Overall height | 1.46 m |
| Wheelbase | 2.65 m |
| Front track | 1.50 m |
| Rear track | 1.50 m |
| Tyre outside diameter | 0.62 m |
| Ground clearance | 0.16 m |
| Target Rigidbody mass | 1,350 kg |

## 2. Coordinate system and origin

Use Unity coordinates consistently:
- +X: vehicle right
- -X: vehicle left
- +Y: up
- +Z: forward
- Origin: ground-plane centre of the vehicle, halfway between front and rear axles.
- Apply object scale before export; target root scale is (1, 1, 1).
- Model in metres. Keep the vehicle facing +Z.

## 3. Required hierarchy

Use this hierarchy when importing the model:

```text
Sedan_Root
├── Body
│   ├── Body_Shell
│   ├── Hood
│   ├── Front_Bumper
│   ├── Rear_Bumper
│   ├── Front_Grille
│   ├── Headlights_L
│   ├── Headlights_R
│   ├── Taillights_L
│   ├── Taillights_R
│   ├── Glass_Windshield
│   ├── Glass_Rear
│   ├── Glass_Side_L
│   ├── Glass_Side_R
│   ├── Mirror_L
│   ├── Mirror_R
│   ├── Door_FL
│   ├── Door_FR
│   ├── Door_RL
│   ├── Door_RR
│   └── Interior
│       ├── Dashboard
│       ├── Steering_Wheel
│       ├── Driver_Seat
│       ├── Passenger_Seat
│       └── Rear_Seats
├── Wheels
│   ├── Wheel_FL
│   ├── Wheel_FR
│   ├── Wheel_RL
│   └── Wheel_RR
└── CameraAnchors
    ├── CockpitCamera
    └── ExteriorLookTarget
```

Wheel pivots must be at the centre of each wheel. The front wheel pivots must rotate around local Y for steering. Keep the wheel mesh's local axle orientation consistent on all four wheels.

## 4. Visual quality requirements

- Separate body panels enough to support later door, hood, and trunk animation.
- Use physically based materials: painted metal, glass, rubber, plastic, chrome, and interior fabric.
- Avoid excessive transparent geometry. Glass should use a mobile-friendly material and simple interior visibility.
- Use baked/efficient lighting where possible; avoid many real-time lights on the vehicle.
- Create at least three LOD levels for the exterior model before populating dense traffic.
- Keep interior detail concentrated around the driver's field of view.
- Use readable but original dashboard markings. Do not use real brand logos without permission.

## 5. Physics colliders

Do not use the render mesh as the main collision mesh.
- One simple chassis collider, preferably a small set of BoxColliders or a low-complexity convex collider.
- Four WheelColliders created separately in Unity.
- WheelCollider radius starts at 0.31 m.
- WheelCollider positions must match the wheel mesh centres.
- WheelCollider suspension and friction values require in-editor tuning on a test road.
- Rigidbody mass starts at 1,350 kg. Centre of mass should be lowered modestly only after checking rollover and curb behaviour.

## 6. Export and import

Preferred interchange format: FBX for the editable production model; GLB may be used for review. Export with:
- metres as units;
- transforms applied;
- +Z forward and +Y up;
- no hidden duplicate meshes;
- textures packed or delivered in a clearly named textures folder;
- descriptive material and mesh names.

After import, verify scale, wheel pivots, normals, glass sorting, material assignments, and collider alignment in Unity.

## 7. First playable acceptance checklist

- [ ] Vehicle root is at ground centre and scale is (1, 1, 1).
- [ ] Wheel centres match the four WheelCollider centres.
- [ ] Front wheels steer together without mesh wobble.
- [ ] Rear wheels rotate from vehicle motion.
- [ ] FPP camera anchor sits at driver eye position and does not clip through the cabin.
- [ ] TPP camera can orbit without entering the chassis.
- [ ] Vehicle can accelerate, brake, reverse, and steer on a flat test surface.
- [ ] Mobile performance is measured on a real Android device before adding visual effects.

## Status

Specification only. The mesh, materials, Unity prefab, WheelCollider tuning, and Android performance test are not yet complete.
