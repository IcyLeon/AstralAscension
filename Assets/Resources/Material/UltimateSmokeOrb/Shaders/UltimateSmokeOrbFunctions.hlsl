#ifndef ULTIMATE_SMOKE_ORB_FUNCTIONS_INCLUDED
#define ULTIMATE_SMOKE_ORB_FUNCTIONS_INCLUDED

// Procedural, texture-free smoke-orb function.
// Suitable for a Shader Graph Custom Function node in File mode.
// Function name in Shader Graph: UltimateSmokeOrb

float UOrb_Hash31(float3 p)
{
    p = frac(p * 0.1031);
    p += dot(p, p.yzx + 33.33);
    return frac((p.x + p.y) * p.z);
}

float UOrb_Noise3(float3 p)
{
    float3 i = floor(p);
    float3 f = frac(p);
    f = f * f * (3.0 - 2.0 * f);

    float n000 = UOrb_Hash31(i + float3(0, 0, 0));
    float n100 = UOrb_Hash31(i + float3(1, 0, 0));
    float n010 = UOrb_Hash31(i + float3(0, 1, 0));
    float n110 = UOrb_Hash31(i + float3(1, 1, 0));
    float n001 = UOrb_Hash31(i + float3(0, 0, 1));
    float n101 = UOrb_Hash31(i + float3(1, 0, 1));
    float n011 = UOrb_Hash31(i + float3(0, 1, 1));
    float n111 = UOrb_Hash31(i + float3(1, 1, 1));

    float x00 = lerp(n000, n100, f.x);
    float x10 = lerp(n010, n110, f.x);
    float x01 = lerp(n001, n101, f.x);
    float x11 = lerp(n011, n111, f.x);
    return lerp(lerp(x00, x10, f.y), lerp(x01, x11, f.y), f.z);
}

float UOrb_FBM(float3 p)
{
    float sum = 0.0;
    float amplitude = 0.5;

    [unroll]
    for (int octave = 0; octave < 4; octave++)
    {
        sum += UOrb_Noise3(p) * amplitude;
        p = p * 2.02 + float3(13.17, 7.31, 19.73);
        amplitude *= 0.5;
    }

    return sum / 0.9375;
}

void UltimateSmokeOrb_float(
    float2 UV,
    float Time,
    float Scale,
    float Swirl,
    float Density,
    float RimWidth,
    float Intensity,
    float Speed,
    float PulseAmount,
    float PulseSpeed,
    float4 Tint,
    out float3 Color,
    out float Alpha)
{
    float2 p = (UV - 0.5) * 2.0;
    float radius = length(p);
    float sphereZ = sqrt(saturate(1.0 - dot(p, p)));

    float t = Time * Speed;
    float sn = sin(t * 0.17);
    float cs = cos(t * 0.17);
    float2 rotated = float2(p.x * cs - p.y * sn, p.x * sn + p.y * cs);

    // A 2D disc is given a spherical depth coordinate before sampling 3D noise.
    float3 spherePosition = float3(rotated, sphereZ);
    float3 q = spherePosition * max(Scale, 0.1);

    // Domain warping makes the clouds curl instead of looking like static TV noise.
    float warpA = UOrb_FBM(q * 1.15 + float3(0.0, t * 0.19, t * 0.07));
    float warpB = UOrb_FBM(q * 1.85 + float3(t * 0.11, -t * 0.16, 2.7));
    float3 warped = q + float3(warpA - 0.5, warpB - 0.5, warpA - 0.5) * (Swirl * 1.45);

    float noiseA = UOrb_FBM(warped * 1.45 + float3(2.1, -t * 0.17, t * 0.09));
    float noiseB = UOrb_FBM(warped * 2.35 + float3(-4.3, t * 0.23, -t * 0.12));

    float cloudA = smoothstep(0.36, 0.72, noiseA + (warpA - 0.5) * 0.34);
    float cloudB = smoothstep(0.45, 0.77, noiseB);

    float shellRadius = 0.73 + (warpB - 0.5) * 0.20;
    float shellWidth = max(RimWidth, 0.025);
    float shell = exp(-((radius - shellRadius) * (radius - shellRadius)) / (shellWidth * shellWidth));
    float sphereMask = 1.0 - smoothstep(0.88, 1.10, radius);

    float innerCloud = (cloudA * 0.58 + cloudB * 0.42) * (0.24 + shell * 0.76);
    float outerWisps = smoothstep(0.31, 0.68, noiseB + (warpA - 0.5) * 0.25)
                     * smoothstep(0.56, 0.82, radius)
                     * (1.0 - smoothstep(0.92, 1.12, radius));
    float smoke = saturate((innerCloud * 0.76 + outerWisps * 0.38) * sphereMask);

    // Broken, moving rim plus a broad low-opacity haze gives the orb its silhouette.
    float rimRadius = 0.845 + (warpA - 0.5) * 0.045;
    float rim = exp(-((radius - rimRadius) * (radius - rimRadius)) / 0.0036)
              * smoothstep(0.34, 0.68, warpB);
    float softHaze = exp(-pow(max(0.0, radius - 0.55) * 2.45, 2.0)) * 0.13;
    float coreGlow = exp(-radius * radius * 4.2) * 0.075;

    float pulse = 1.0 + PulseAmount * (0.5 + 0.5 * sin(Time * PulseSpeed));
    float alpha = (smoke * Density * 0.58 + rim * 0.46 + softHaze + coreGlow);
    alpha = saturate(alpha * Intensity * pulse * Tint.a);

    float3 smokeColor = Tint.rgb * (0.62 + cloudA * 0.28 + rim * 0.56);
    float3 rimColor = float3(0.92, 0.83, 1.0);
    Color = lerp(smokeColor, rimColor, saturate(rim * 0.82)) * (0.82 + 0.18 * pulse);
    Alpha = alpha;
}

#endif
