using System;
using System.Collections.Generic;
using System.Text;

namespace IU
{
    public class Color
    {
        private void SetHSV(double h, double s, double v)
        {
            h = ((h % 360) + 360) % 360; // 归一化到 0–360
            s = Clamp01(s);
            v = Clamp01(v);

            if (s == 0)
            {
                red = green = blue = v;
                return;
            }

            double c = v * s;
            double x = c * (1 - Math.Abs((h / 60) % 2 - 1));
            double m = v - c;

            double r1, g1, b1;

            if (h < 60) (r1, g1, b1) = (c, x, 0);
            else if (h < 120) (r1, g1, b1) = (x, c, 0);
            else if (h < 180) (r1, g1, b1) = (0, c, x);
            else if (h < 240) (r1, g1, b1) = (0, x, c);
            else if (h < 300) (r1, g1, b1) = (x, 0, c);
            else (r1, g1, b1) = (c, 0, x);

            red = r1 + m;
            green = g1 + m;
            blue = b1 + m;
        }

        private static double Clamp01(double v)
        {
            if (v < 0) return 0;
            if (v > 1) return 1;
            return v;
        }
        private Color Clone()
        {
            return FromArgb(A, R, G, B);
        }

        private double alpha = 1;
        private double red = 0;
        private double green = 0;
        private double blue = 0;

        private Color()
        {

        }

        private Color(byte a, byte r, byte g, byte b)
        {
            A = a;
            R = r;
            G = g;
            B = b;
        }

        public static Color FromArgb(byte a, byte r, byte g, byte b)
        {
            return new Color(a, r, g, b);
        }

        public static Color FromRgb(byte a, byte r, byte g, byte b)
        {
            return FromArgb(255, r, g, b);
        }

        public static Color FromInt32(int argb)
        {
            byte a = (byte)((argb >> 24) & 0xFF);
            byte r = (byte)((argb >> 16) & 0xFF);
            byte g = (byte)((argb >> 8) & 0xFF);
            byte b = (byte)(argb & 0xFF);

            return FromArgb(a, r, g, b);
        }

        public static Color FromUInt32(uint argb)
        {
            byte a = (byte)((argb >> 24) & 0xFF);
            byte r = (byte)((argb >> 16) & 0xFF);
            byte g = (byte)((argb >> 8) & 0xFF);
            byte b = (byte)(argb & 0xFF);

            return FromArgb(a, r, g, b);
        }

        public static Color FromHsv(double hue, double saturation, double brightness)
        {
            var result = new Color();
            result.SetHSV(hue, saturation, brightness);
            return result;
        }

        public static Color FromOhsv(double opacity, double hue, double saturation, double brightness)
        {
            var result = new Color();
            result.SetHSV(hue, saturation, brightness);
            result.Opacity = opacity;
            return result;
        }

        public static Color FromHex(string hex)
        {
            if (string.IsNullOrWhiteSpace(hex))
                throw new ArgumentException(nameof(hex));

            hex = hex.Trim();

            if (hex.StartsWith("#"))
                hex = hex.Substring(1);
            else if (hex.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                hex = hex.Substring(2);

            byte a = 255, r, g, b;

            if (hex.Length == 3) // RGB
            {
                r = Convert.ToByte(new string(hex[0], 2), 16);
                g = Convert.ToByte(new string(hex[1], 2), 16);
                b = Convert.ToByte(new string(hex[2], 2), 16);
            }
            else if (hex.Length == 6) // RRGGBB
            {
                r = Convert.ToByte(hex.Substring(0, 2), 16);
                g = Convert.ToByte(hex.Substring(2, 2), 16);
                b = Convert.ToByte(hex.Substring(4, 2), 16);
            }
            else if (hex.Length == 8) // AARRGGBB
            {
                a = Convert.ToByte(hex.Substring(0, 2), 16);
                r = Convert.ToByte(hex.Substring(2, 2), 16);
                g = Convert.ToByte(hex.Substring(4, 2), 16);
                b = Convert.ToByte(hex.Substring(6, 2), 16);
            }
            else
            {
                throw new FormatException("Invalid hex color format.");
            }

            return FromArgb(a, r, g, b);
        }

        public byte A
        {
            get => (byte)(alpha * 255);
            set => alpha = value / 255d;
        }

        public byte R
        {
            get => (byte)(red * 255);
            set => red = value / 255d;
        }

        public byte G
        {
            get => (byte)(green * 255);
            set => green = value / 255d;
        }

        public byte B
        {
            get => (byte)(blue * 255);
            set => blue = value / 255d;
        }

        public double Hue
        {
            get
            {
                double max = Math.Max(red, Math.Max(green, blue));
                double min = Math.Min(red, Math.Min(green, blue));
                double delta = max - min;

                if (delta == 0)
                    return 0; // 无色，相位无定义

                double hue;
                if (max == red)
                    hue = (green - blue) / delta;
                else if (max == green)
                    hue = 2 + (blue - red) / delta;
                else
                    hue = 4 + (red - green) / delta;

                hue *= 60;
                if (hue < 0)
                    hue += 360;

                return hue;
            }
            set
            {
                SetHSV(value, Saturation, Brightness);
            }
        }

        public double Saturation
        {
            get
            {
                double max = Math.Max(red, Math.Max(green, blue));
                if (max == 0)
                    return 0;
                double min = Math.Min(red, Math.Min(green, blue));
                return (max - min) / max;
            }
            set
            {
                SetHSV(Hue, value, Brightness);
            }
        }

        public double Brightness
        {
            get => Math.Max(red, Math.Max(green, blue));
            set
            {
                SetHSV(Hue, Saturation, value);
            }
        }

        public double Opacity
        {
            get => alpha;
            set => alpha = value;
        }

        public int ToInt32()
        {
            return (A << 24) | (R << 16) | (G << 8) | B;
        }

        public string ToHex(bool includeAlpha = true)
        {
            return includeAlpha
                ? $"#{A:X2}{R:X2}{G:X2}{B:X2}"
                : $"#{R:X2}{G:X2}{B:X2}";
        }

        public Color WithAlpha(double alpha01)
        {
            var c = Clone();
            c.alpha = Clamp01(alpha01);
            return c;
        }

        public Color WithAlphaFactor(double factor)
        {
            return WithAlpha(alpha * factor);
        }

        public Color WithHue(double hue)
        {
            var c = Clone();
            c.SetHSV(hue, Saturation, Brightness);
            return c;
        }

        public Color WithHueOffset(double delta)
        {
            return WithHue(Hue + delta);
        }

        public Color WithSaturation(double saturation)
        {
            var c = Clone();
            c.SetHSV(Hue, Clamp01(saturation), Brightness);
            return c;
        }

        public Color WithSaturationFactor(double factor)
        {
            return WithSaturation(Saturation * factor);
        }

        public Color WithBrightness(double brightness)
        {
            var c = Clone();
            c.SetHSV(Hue, Saturation, Clamp01(brightness));
            return c;
        }

        public Color WithBrightnessFactor(double factor)
        {
            return WithBrightness(Brightness * factor);
        }

        public Color WithRgbFactor(double factor)
        {
            return FromArgb(
                A,
                (byte)(R * factor),
                (byte)(G * factor),
                (byte)(B * factor));
        }

        public Color Lighter(double factor = 1.2)
        {
            return WithBrightnessFactor(factor);
        }

        public Color Darker(double factor = 0.8)
        {
            return WithBrightnessFactor(factor);
        }

        public Color Desaturate(double factor = 0.5)
        {
            return WithSaturationFactor(factor);
        }

        public Color Grayscale()
        {
            return WithSaturation(0);
        }
    }
}
