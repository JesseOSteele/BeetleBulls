using UnityEngine;

namespace BeetleBulls
{
    // A rusty plate texture generated in code: steel, rust patches, panel seams and rivets.
    internal static class Rust
    {
        private const int Size = 512;
        private static Material? material;

        internal static Material? Material => material ??= Create();

        private static Material? Create()
        {
            Shader shader = Shader.Find("HDRP/Lit");
            if (shader == null) return null;

            var created = new Material(shader) { color = Color.white };
            created.SetTexture("_BaseColorMap", Texture());
            created.SetFloat("_Metallic", 0.45f);
            created.SetFloat("_Smoothness", 0.25f);
            return created;
        }

        private static Texture2D Texture()
        {
            var steel = new Color(0.33f, 0.31f, 0.30f);
            var orange = new Color(0.62f, 0.29f, 0.09f);
            var brown = new Color(0.30f, 0.13f, 0.06f);
            var pixels = new Color[Size * Size];

            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    float patches = Noise(x, y, 5f) * 0.65f + Noise(x, y, 17f) * 0.35f;
                    Color rust = Color.Lerp(brown, orange, Noise(x, y, 11f));
                    Color colour = Color.Lerp(steel, rust, Mathf.InverseLerp(0.32f, 0.5f, patches));
                    colour *= 0.8f + 0.4f * Noise(x, y, 90f); // grain

                    if (x % 128 < 4 || y % 128 < 4) colour *= 0.55f; // seams
                    float dx = x % 32 - 16, dy = y % 128 - 14;
                    if (dx * dx + dy * dy < 20) colour *= 1.5f; // rivets

                    colour.a = 1f;
                    pixels[y * Size + x] = colour;
                }

            var texture = new Texture2D(Size, Size);
            texture.SetPixels(pixels);
            texture.Apply();
            return texture;
        }

        private static float Noise(int x, int y, float scale) =>
            Mathf.PerlinNoise(x * scale / Size, y * scale / Size);
    }
}
