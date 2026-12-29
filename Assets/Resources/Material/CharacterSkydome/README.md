# Character Skydome | Unity URP Shader Graph

## Included

- `Assets/CharacterSkydome/CharacterSkydome.shadergraph` — URP Unlit Shader Graph.
- `Assets/CharacterSkydome/SkydomeFollowCamera.cs` — optional camera-follow helper.

The visible graph is:

`Position (Object)` → `Celestial Skydome (Custom Function)` → `Fragment / Base Color`

The procedural field is embedded in the Custom Function node. This is still a Shader Graph asset and is editable in the Shader Graph window; it is not a standalone `.shader` file. The function makes a dark indigo gradient, a forward-facing circular halo, animated energy filaments, aurora curtains and a hash-based star field. It uses no texture assets.

## Import and use

1. Unzip this folder into your Unity project's root, merging the included `Assets` folder with your existing one.
2. Use a project with URP and Shader Graph installed. The asset uses the Shader Graph v3 JSON format and the URP Unlit target; Unity 2022.3 LTS / URP 14 is the intended baseline. Unity 6 may upgrade the asset on import.
3. Let Unity import the asset, then double-click `CharacterSkydome.shadergraph`.
4. Create a material from the graph (right-click the graph asset → Create → Material).
5. Create a Sphere, assign the material, set its scale to approximately `(1000, 1000, 1000)`, and place it at the camera position.
6. Add `SkydomeFollowCamera` to the sphere so it stays centred on the active camera.
7. In Graph Settings, verify **Surface: Opaque**, **Material: Unlit**, and **Render Face: Back**. Back-face rendering is needed because the camera is inside the sphere.
8. For the glow to bloom, enable HDR on the camera and add a Global Volume with Bloom enabled. Start with Bloom Threshold `1` and Intensity around `0.5` to `1.0`.

## Editing the appearance

Open the `Celestial Skydome (Custom Function)` node. The colour values and shape controls are at the top of the embedded function body:

- Change the `float3` values in the `sky += ...` lines to recolour the halo, filaments and stars.
- Change `0.43` and `0.56` in the halo equations to adjust the ring's angular radius.
- Change the `19.0` and `34.0` multipliers to make the halo rings thinner or softer.
- Change `132.0` and `66.0` to adjust the star density.
- `_Time.y` drives the slow animation. Increase the coefficients after it to speed up the motion.

The reference thumbnail URL could not be loaded in this session, so the default palette is a custom indigo / violet / cyan showcase look rather than a verified colour match to that image.

## Important validation note

This session does not have a Unity Editor available, so the asset has not been imported or shader-compiled in an actual project here. The `.shadergraph` is authored as a URP Shader Graph multi-object JSON asset, but verify it in your project's Unity version after import. If Unity reports a serialization or target-version error, create a fresh **URP > Unlit Shader Graph** in that project and copy the graph's Custom Function node body into it; the node logic itself only uses standard HLSL intrinsics and the built-in `_Time` value.
