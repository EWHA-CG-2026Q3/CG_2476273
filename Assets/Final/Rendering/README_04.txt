Stage 04 — Unity 6.3 / URP 17.3
Run Tools > Crystal Sanctuary > 04 - Add Rendering Effects in the stage 03 scene.
Decal: URP renderer requires Decal Renderer Feature. If rune is absent, select the active URP Renderer asset (not pipeline asset), Add Renderer Feature > Decal. This changes a shared renderer asset; commit the changed asset and its meta too. If the builder reports missing decal shader, create a Material using Shader Graphs/Decal (or Create > Shader Graph > URP > Decal Shader Graph), assign SanctuaryRune.png to Base Map with alpha, and create a Decal Projector at (0, .19, -4.5), rotation (90,0,0), size (1.9,1.9,.35), pivot (0,0,.12). Check placement in Scene view and adjust depth if needed. Do not count the decal until visibly projected.
Reflection: realtime probe renders on Play; verify nearby environment actually visible on RelicBar or water.
Custom shader 1: Blinn-Phong specular + view-dependent rim + emission. Custom shader 2: squared Half-Lambert with cool shadow tint. Both use main light direction/color; original arch stays URP Lit to preserve normal and AO mapping.
Post processing: Final_Profile, ACES, color grade and vignette in addition to Bloom.
AI assistance: ChatGPT generated these shaders, procedural rune texture and editor automation; user applies and checks scene. No external downloads in this patch.
