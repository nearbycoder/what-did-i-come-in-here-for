using System.Collections.Generic;
using UnityEngine;

namespace Wdi
{
    /// Every material in the game. Angelo models use these names for their material slots;
    /// the editor turns the table into assets, so changing a colour here changes it everywhere.
    public static class Palette
    {
        public struct Def
        {
            public string name, tex; public Color c, c2; public float smooth, metal, tile, amt, bump, pattern, rim; public Color emit; public string shader;
        }

        public static readonly List<Def> All = new List<Def>();
        static readonly Dictionary<string, int> index = new Dictionary<string, int>();

        static Color Hex(int h, float k = 1) => new Color(((h >> 16) & 255) / 255f * k, ((h >> 8) & 255) / 255f * k, (h & 255) / 255f * k, 1);

        static void M(string n, int hex, float smooth = .35f, float metal = 0, string tex = null, float tile = 1, float bump = 1, float amt = 1, float rim = .12f)
            => Add(new Def { name = n, c = Hex(hex), smooth = smooth, metal = metal, tex = tex, tile = tile, bump = bump, amt = tex == null ? 0 : amt, rim = rim, shader = "WDI/Toy", emit = Color.black });
        static void P(string n, int a, int b, string tex, float tile, float smooth = .2f)
            => Add(new Def { name = n, c = Hex(a), c2 = Hex(b), smooth = smooth, tex = tex, tile = tile, bump = .6f, amt = 1, pattern = 1, rim = .08f, shader = "WDI/Toy", emit = Color.black });
        static void E(string n, int hex, float power, float baseMul = .6f)
            => Add(new Def { name = n, c = Hex(hex, baseMul), smooth = .6f, shader = "WDI/Toy", emit = Hex(hex, power), rim = .1f });
        static void G(string n, int hex, float a) { var c = Hex(hex); c.a = a; Add(new Def { name = n, c = c, shader = "WDI/Glass", emit = Color.black }); }
        static void Add(Def d) { index[d.name] = All.Count; All.Add(d); }
        public static bool Has(string n) => index.ContainsKey(n);

        static Palette()
        {
            // woods
            M("wood", 0xb07a48, .4f, 0, "wood", 1.6f, .28f); M("wood_dark", 0x5b3524, .5f, 0, "wood", 1.6f, .28f); M("wood_red", 0x7d3520, .62f, 0, "wood", 1.6f, .25f);
            M("wood_pale", 0xd9b382, .35f, 0, "wood", 1.6f, .28f); M("wood_grey", 0x8a8178, .2f, 0, "wood", 1.6f, .8f); M("wood_black", 0x2a211f, .55f, 0, "wood", 1.6f, .28f);
            M("planks", 0xa8764a, .45f, 0, "planks", .5f, 1); M("planks_dark", 0x5a382a, .5f, 0, "planks", .5f, 1); M("planks_grey", 0x857b73, .25f, 0, "planks", .5f, 1.2f); M("planks_pale", 0xd8b58a, .45f, 0, "planks", .5f, 1);
            // metals
            M("brass", 0xe0aa4e, .74f, .92f, "metal", 2, .4f, .5f); M("gold", 0xffc857, .82f, .95f); M("copper", 0xd4794e, .72f, .92f, "metal", 2, .4f, .5f);
            M("steel", 0xb9c0c6, .68f, .85f, "metal", 2, .5f, .6f); M("steel_dark", 0x565d66, .55f, .8f, "metal", 2, .5f, .6f); M("iron", 0x3a3c42, .42f, .6f, "concrete", 2, .5f, .7f);
            M("chrome", 0xe6ebef, .92f, 1); M("rust", 0x8f4d2c, .22f, .3f, "concrete", 1.5f, 1.4f); M("plate", 0x6f8a86, .4f, .55f, "plate", .8f, 1.4f); M("plate_dark", 0x3f5153, .42f, .55f, "plate", .8f, 1.4f);
            M("tin", 0xa7b2b0, .5f, .6f, "concrete", 1.5f, .4f, .6f);
            // paints and plastics
            M("white", 0xf3efe6, .5f); M("cream", 0xf2e2c0, .5f); M("ivory", 0xfff6e0, .6f); M("black", 0x1e1c22, .55f); M("charcoal", 0x34323a, .4f); M("grey", 0x8d8f94, .4f); M("grey_light", 0xc3c5c6, .45f);
            M("red", 0xd8392f, .6f); M("red_dark", 0x8e1f26, .55f); M("orange", 0xf0812c, .55f); M("yellow", 0xf7c832, .55f); M("mustard", 0xc9942c, .45f); M("green", 0x4aa25a, .5f); M("green_dark", 0x1f5a41, .5f);
            M("mint", 0xa5dcc2, .55f); M("sage", 0x9bb594, .45f); M("teal", 0x1f8a8c, .55f); M("blue", 0x3a78d0, .55f); M("navy", 0x24365f, .5f); M("sky", 0x9fd0ee, .5f); M("purple", 0x7a4bb0, .5f); M("lilac", 0xc6a9e0, .4f);
            M("pink", 0xf49ab8, .5f); M("magenta", 0xd23f86, .55f); M("brown", 0x7b5234, .4f); M("tan", 0xcda778, .4f); M("skin", 0xf0c3a0, .4f); M("bone", 0xe9ddc0, .38f, 0, "plaster", 2, .8f, .6f);
            M("enamel_mint", 0x9fdcc4, .85f); M("enamel_cream", 0xf7ecd2, .85f); M("enamel_red", 0xcf2f2a, .85f); M("enamel_teal", 0x1d7f86, .8f); M("enamel_white", 0xfaf8f3, .88f); M("bakelite", 0x2b1a16, .82f);
            // soft and organic
            M("fabric_red", 0x9e2b32, .1f, 0, "fabric", 5, .7f); M("fabric_green", 0x3c6b4c, .1f, 0, "fabric", 5, .7f); M("fabric_blue", 0x36538a, .1f, 0, "fabric", 5, .7f); M("fabric_yellow", 0xe8b730, .1f, 0, "fabric", 5, .7f); M("chalkboard", 0x24423a, .1f); M("fabric_cream", 0xeadcc0, .1f, 0, "fabric", 5, .7f);
            M("fabric_lilac", 0xb99bd6, .1f, 0, "fabric", 5, .7f); M("fabric_orange", 0xd9702c, .1f, 0, "fabric", 5, .7f); M("fabric_brown", 0x6d4630, .1f, 0, "fabric", 5, .7f); M("fabric_white", 0xf5f2ec, .1f, 0, "fabric", 5, .6f);
            M("velvet", 0x6e1230, .25f, 0, "fabric", 6, .4f, 1, .6f); M("velvet_purple", 0x43246e, .25f, 0, "fabric", 6, .4f, 1, .6f);
            M("leather", 0x6b3a22, .5f, 0, "leather", 7, .28f); M("leather_green", 0x25503c, .5f, 0, "leather", 7, .28f); M("leather_blue", 0x2c4468, .5f, 0, "leather", 7, .28f); M("leather_red", 0x86262a, .5f, 0, "leather", 7, .28f);
            M("paper", 0xf4ead2, .15f, 0, "paper", 3, .5f); M("paper_old", 0xdcc393, .12f, 0, "paper", 3, .8f); M("card", 0xc79a62, .15f, 0, "paper", 3, .8f); M("cork", 0xb98a55, .08f, 0, "carpet", 4, 1.2f);
            M("leaf", 0x3f8f45, .4f); M("leaf_dark", 0x27613a, .4f); M("soil", 0x4a3022, .05f, 0, "carpet", 4, 1.5f); M("wax", 0xf7e8c4, .5f, 0, null, 1, 1, 1, .35f); M("rubber", 0x26262a, .25f); M("food_brown", 0x9a5a2a, .35f, 0, "carpet", 5, .8f, .7f);
            M("terracotta", 0xc2643c, .2f, 0, "concrete", 2, .4f, .6f); M("cheese", 0xf6c247, .4f); M("choc", 0x4b2a1c, .6f);
            // rooms: floors and walls
            M("wall_cream", 0xf3e3bf, .08f, 0, "plaster", 1, .5f); M("wall_sage", 0xa9bda0, .08f, 0, "plaster", 1, .5f); M("wall_beige", 0xcfc4a4, .06f, 0, "plaster", 1, .5f); M("wall_white", 0xf1f0ec, .06f, 0, "plaster", 1, .5f);
            M("wall_grey", 0x7a7d84, .06f, 0, "plaster", 1, .5f); M("wall_black", 0x2b2730, .2f, 0, "plaster", 1); M("wall_yellow", 0xf5cf62, .08f, 0, "plaster", 1, .5f); M("wall_blue", 0x7db4d8, .08f, 0, "plaster", 1, .5f);
            M("wall_rust", 0xb6592f, .08f, 0, "plaster", 1, .5f); M("lino", 0xb8b39a, .55f, 0, "terrazzo", 1, .1f, .25f); M("ceiling", 0xf3efe4, .02f, 0, "plaster", 1, .35f); M("ceiling_dark", 0x2c2529, .1f, 0, "plaster", 1);
            M("brick", 0x9d5a44, .12f, 0, "brick", .7f, 1.4f); M("brick_white", 0xdad5cb, .15f, 0, "brick", .7f, 1.4f); M("stone", 0x7c7a80, .2f, 0, "stone", .6f, 1.5f); M("stone_dark", 0x4a4753, .25f, 0, "stone", .6f, 1.5f); M("concrete", 0x9a9890, .2f, 0, "concrete", .6f, .8f);
            M("tile_white", 0xf2f1ec, .75f, 0, "tile", 1.5f, 1); M("tile_mint", 0xb5dcca, .75f, 0, "tile", 1.5f, 1); M("tile_ice", 0xd3ecf7, .85f, 0, "tile", 1.2f, 1); M("tile_dark", 0x30343c, .7f, 0, "tile", 1.2f, 1);
            M("ice", 0xa9dcf2, .9f, .05f, "ice", .5f, .8f, 1, .5f); M("ice_deep", 0x5aa9d6, .9f, .05f, "ice", .5f, .8f, 1, .5f); M("snow", 0xf2f8ff, .35f, 0, "snow", 1, 1, 1, .4f); M("ice_wall", 0xd2eef9, .7f, 0, "ice", .4f, 1, 1, .4f);
            M("carpet_green", 0x40604a, .05f, 0, "carpet", 2, 1); M("carpet_red", 0x7c1f2b, .05f, 0, "carpet", 2, 1); M("carpet_grey", 0x6a6c70, .05f, 0, "carpet", 2, 1); M("carpet_blue", 0x2f4a72, .05f, 0, "carpet", 2, 1);
            P("checker_floor", 0xf3ead4, 0x3d8f86, "checker", .5f, .7f); P("checker_bw", 0xeeeae0, 0x26242a, "checker", .5f, .7f); P("wp_kitchen", 0xfbe9bd, 0xf2c66d, "dots", 1.1f); P("wp_gingham", 0xfdf3df, 0xe06a55, "gingham", 1.2f);
            P("wp_damask", 0x4a2a5c, 0x2d1740, "damask", .55f, .3f); P("wp_stripes", 0x6d2230, 0x57151f, "stripes", .8f, .25f); P("wp_70s", 0xf0a040, 0xa8431d, "seventies", .5f); P("carpet_70s", 0x8c3b1a, 0xe39a3a, "zigzag", .5f, .05f);
            P("wp_toy", 0x6fc3e8, 0xffffff, "dots", .45f); P("floor_toy", 0xf6b53d, 0xe2572f, "checker", .35f, .6f); P("terrazzo", 0xe6e1d4, 0x6d7f7c, "terrazzo", .8f, .6f); P("wp_bureau", 0xd6cfae, 0xc3ba93, "stripes", .7f); P("carpet_bureau", 0x5d6a56, 0x4c5847, "zigzag", 1.4f, .05f);
            P("wp_train", 0x8c3432, 0x7a2829, "damask", .9f, .25f); P("wp_skull", 0x3a3348, 0x4b4260, "damask", .7f, .25f); P("wp_noir", 0x3a3a40, 0x33333a, "stripes", .8f, .2f); P("wp_tiki", 0xf2c18a, 0xd9784a, "seventies", .7f);
            // light
            E("glow_warm", 0xffd28a, 3f); E("glow_white", 0xfff6e6, 2.6f); E("glow_red", 0xff3a24, 2.6f); E("glow_green", 0x4cff7a, 2.0f); E("glow_blue", 0x4aa8ff, 2.4f); E("glow_purple", 0xb05cff, 2.4f); E("glow_teal", 0x3affe0, 1.9f); E("glow_amber", 0xffa227, 2.5f); E("glow_pink", 0xff6ab0, 2.3f);
            E("lamp_off", 0x4a4640, 0f, 1f); E("screen", 0x0f2a22, .35f, .3f); E("screen_dark", 0x11151a, .1f, .6f); E("fire", 0xff7a1e, 5f); E("moon", 0xcfe2ff, 2.2f); E("void", 0xfff3d2, 1.6f);
            G("glass", 0xdcf4ff, .10f); G("glass_green", 0x7ddc9a, .30f); G("glass_amber", 0xe8a23c, .42f); G("glass_blue", 0x6bb8ff, .30f); G("glass_red", 0xff5a4a, .34f); G("glass_purple", 0xb77dff, .34f); G("water", 0x3fb6c8, .45f); G("ice_clear", 0xbfeaff, .35f); G("bubble", 0xffffff, .04f);
        }
    }

    public static class Mats
    {
        static readonly Dictionary<string, Material> cache = new Dictionary<string, Material>();
        public static Material Get(string name)
        {
            if (cache.TryGetValue(name, out var m) && m) return m;
            m = Resources.Load<Material>("Mats/" + name);
            if (!m) { Debug.LogError("Missing material " + name); m = Resources.Load<Material>("Mats/magenta"); }
            return cache[name] = m;
        }
        /// A one-off coloured copy of a palette material.
        public static Material Tint(string name, Color c)
        {
            var key = name + ColorUtility.ToHtmlStringRGBA(c);
            if (cache.TryGetValue(key, out var m) && m) return m;
            m = new Material(Get(name)) { name = key }; m.SetColor("_Color", c);
            return cache[key] = m;
        }
        public static Material Glow(Color c, float power)
        {
            var key = "glow" + ColorUtility.ToHtmlStringRGBA(c) + power;
            if (cache.TryGetValue(key, out var m) && m) return m;
            m = new Material(Get("glow_white")) { name = key }; m.SetColor("_Color", c * .6f); m.SetColor("_Emit", c * power);
            return cache[key] = m;
        }
        public static Material Picture(Texture t, float power = 1)
        {
            var m = new Material(Resources.Load<Material>("Mats/_picture")); m.SetTexture("_Tex", t); m.SetColor("_Color", Color.white * power); return m;
        }
        public static Material Backdrop(Color top, Color bottom, Color accent, float stars = 0, float aurora = 0, float cloud = 0, float speed = .02f)
        {
            var m = new Material(Resources.Load<Material>("Mats/_backdrop"));
            m.SetColor("_Top", top); m.SetColor("_Bottom", bottom); m.SetColor("_Accent", accent); m.SetFloat("_Stars", stars); m.SetFloat("_Aurora", aurora); m.SetFloat("_Cloud", cloud); m.SetFloat("_Speed", speed); return m;
        }
        public static Color C(int hex) => new Color(((hex >> 16) & 255) / 255f, ((hex >> 8) & 255) / 255f, (hex & 255) / 255f, 1);
    }

    /// The seven signal colours used by puzzles, each with a name and a shape so colour never stands alone.
    public static class Hue
    {
        public static readonly string[] Name = { "RED", "BLUE", "YELLOW", "GREEN", "PURPLE", "ORANGE", "WHITE", "PINK" };
        public static readonly string[] Shape = { "●", "■", "▲", "◆", "★", "♥", "☽", "♣" };
        public static readonly string[] Mat = { "red", "blue", "yellow", "green", "purple", "orange", "white", "pink" };
        public static readonly Color[] Col = { Mats.C(0xe0453a), Mats.C(0x3f86e0), Mats.C(0xf5c531), Mats.C(0x4fb562), Mats.C(0x9a5fd0), Mats.C(0xf28a34), Mats.C(0xf4f0e6), Mats.C(0xf49ab8) };
        public static string Hex(int i) => ColorUtility.ToHtmlStringRGB(Col[i]);
        public static string Rich(int i) => $"<color=#{Hex(i)}>{Shape[i]}</color> {Name[i]}";
    }
}
