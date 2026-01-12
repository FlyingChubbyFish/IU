using System;
using System.Collections.Generic;
using System.Text;

namespace IU
{
    public struct Length
    {
        private static readonly Dictionary<string, Func<double, Length>> _unitParsers = new(StringComparer.OrdinalIgnoreCase)
        {
            // SI
            ["mm"] = Length.FromMillimeter,
            ["millimeter"] = Length.FromMillimeter,
            ["millimetre"] = Length.FromMillimeter,

            ["cm"] = Length.FromCentimeter,
            ["centimeter"] = Length.FromCentimeter,
            ["centimetre"] = Length.FromCentimeter,

            ["dm"] = Length.FromDecimeter,
            ["m"] = Length.FromMeter,
            ["km"] = Length.FromKilometer,

            ["um"] = Length.FromMicrometer,
            ["μm"] = Length.FromMicrometer,
            ["micrometer"] = Length.FromMicrometer,

            ["nm"] = Length.FromNanometer,

            // Typography
            ["pt"] = Length.FromPoint,
            ["point"] = Length.FromPoint,

            ["pc"] = Length.FromPica,
            ["pica"] = Length.FromPica,

            // Imperial
            ["in"] = Length.FromInch,
            ["inch"] = Length.FromInch,
            ["inches"] = Length.FromInch,

            ["ft"] = Length.FromFeet,
            ["feet"] = Length.FromFeet,

            ["mil"] = Length.FromMil,

            // Interface
            ["dip"] = Length.FromDip,

            // Engineering
            ["a"] = Length.FromAngstrom,
            ["å"] = Length.FromAngstrom,
            ["angstrom"] = Length.FromAngstrom,
        };

        private static string NormalizeUnit(string unit)
        {
            unit = unit.Trim().ToLowerInvariant();

            // Unicode 正规化
            unit = unit
                .Replace("μ", "u")
                .Replace("å", "a");

            // 去复数（inches -> inch）
            if (unit.EndsWith("es"))
                unit = unit[..^2];
            else if (unit.EndsWith("s"))
                unit = unit[..^1];

            return unit;
        }

        private Length(double mm)
        {
            _lengthMillimeter = mm;
        }

        private double _lengthMillimeter;

        #region SI

        /// <summary>
        /// km
        /// </summary>
        public double Kilometer
        {
            get => _lengthMillimeter / 1_000_000d;
            set => _lengthMillimeter = value * 1_000_000d;
        }

        /// <summary>
        /// m
        /// </summary>
        public double Meter
        {
            get => _lengthMillimeter / 1_000d;
            set => _lengthMillimeter = value * 1_000d;
        }

        /// <summary>
        /// dm
        /// </summary>
        public double Decimeter
        {
            get => _lengthMillimeter / 1_00d;
            set => _lengthMillimeter = value * 1_00d;
        }

        /// <summary>
        /// cm
        /// </summary>
        public double Centimeter
        {
            get => _lengthMillimeter / 10d;
            set => _lengthMillimeter = value * 10d;
        }

        /// <summary>
        /// mm
        /// </summary>
        public double Millimeter
        {
            get => _lengthMillimeter;
            set => _lengthMillimeter = value;
        }

        /// <summary>
        /// μm
        /// </summary>
        public double Micrometer
        {
            get => _lengthMillimeter * 1_000d;
            set => _lengthMillimeter = value / 1_000d;
        }

        /// <summary>
        /// nm
        /// </summary>
        public double Nanometer
        {
            get => _lengthMillimeter * 1_000_000d;
            set => _lengthMillimeter = value / 1_000_000d;
        }

        #endregion

        #region Typography

        /// <summary>
        /// pt
        /// </summary>
        public double Point
        {
            get => Inch * 72d;
            set => Inch = value / 72d;
        }

        /// <summary>
        /// pc
        /// </summary>
        public double Pica
        {
            get => Point / 12d;
            set => Point = value * 12d;
        }

        #endregion

        #region Imperial

        public double Inch
        {
            get => _lengthMillimeter / 25.4;
            set => _lengthMillimeter = value * 25.4;
        }

        #endregion

        #region Interface

        /// <summary>
        /// Density-Independent Pixel
        /// </summary>
        public double DIP
        {
            get => Inch * 96;
            set => Inch = value / 96;
        }

        #endregion

        #region Engineering

        /// <summary>
        /// mil
        /// </summary>
        public double Mil
        {
            get => Inch * 1_000d;
            set => Inch = value / 1_000d;
        }

        /// <summary>
        /// Å
        /// </summary>
        public double Angstrom
        {
            get => _lengthMillimeter * 10_000_000;
            set => _lengthMillimeter = value / 10_000_000;
        }

        /// <summary>
        /// ft
        /// </summary>
        public double Feet
        {
            get => Inch / 12d;
            set => Inch = value * 12d;
        }

        #endregion

        #region Operations

        public static Length operator +(Length a, Length b) => new Length(a._lengthMillimeter + b._lengthMillimeter);

        public static Length operator -(Length a, Length b) => new Length(a._lengthMillimeter - b._lengthMillimeter);

        public static bool operator ==(Length left, Length right) => left.Equals(right);

        public static bool operator !=(Length left, Length right) => !left.Equals(right);

        #endregion

        #region From

        public static Length FromKilometer(double kilometer) => new Length() { Kilometer = kilometer };

        public static Length FromMeter(double meter) => new Length() { Meter = meter };

        public static Length FromDecimeter(double decimeter) => new Length() { Decimeter = decimeter };

        public static Length FromCentimeter(double centimeter) => new Length() { Centimeter = centimeter };

        public static Length FromMicrometer(double micrometer) => new Length() { Micrometer = micrometer };

        public static Length FromNanometer(double nanometer) => new Length() { Nanometer = nanometer };

        public static Length FromPoint(double point) => new Length() { Point = point };

        public static Length FromPica(double pica) => new Length() { Pica = pica };

        public static Length FromInch(double inch) => new Length() { Inch = inch };

        public static Length FromDip(double dip) => new Length() { DIP = dip };

        public static Length FromMil(double mil) => new Length() { Mil = mil };

        public static Length FromAngstrom(double angstorm) => new Length() { Angstrom = angstorm };

        public static Length FromFeet(double feet) => new Length() { Feet = feet };

        public static Length FromMillimeter(double millimeter) => new Length(millimeter);

        #endregion

        #region To

        public double ToMeter() => Meter;

        public double ToKilometer() => Kilometer;

        public double ToCentimeter() => Centimeter;

        public double ToMicrometer() => Micrometer;

        public double ToNanometer() => Nanometer;

        public double ToPoint() => Point;

        public double ToDecimeter() => Decimeter;

        public double ToPica() => Pica;

        public double ToInch() => Inch;

        public double ToFeet() => Feet;

        public double ToMil() => Mil;

        public double ToAngstrom() => Angstrom;

        public double ToMillimeter() => _lengthMillimeter;

        #endregion

        #region Methods

        public override string ToString()
        {
            return ToString("mm", System.Globalization.CultureInfo.InvariantCulture);
        }

        public string ToString(string? format)
        {
            return ToString(format!, null);
        }

        public string ToString(string? format, IFormatProvider? provider)
        {
            provider ??= System.Globalization.CultureInfo.InvariantCulture;

            // 默认单位
            string unit = "mm";
            string? numberFormat = null;

            if (!string.IsNullOrWhiteSpace(format))
            {
                var parts = format.Split(':', 2, StringSplitOptions.TrimEntries);
                unit = parts[0];
                if (parts.Length == 2)
                    numberFormat = parts[1];
            }

            double value = unit.ToLowerInvariant().Normalize() switch
            {
                "mm" => Millimeter,
                "cm" => Centimeter,
                "dm" => Decimeter,
                "m" => Meter,
                "km" => Kilometer,

                "um" or "μm" => Micrometer,
                "nm" => Nanometer,

                "pt" => Point,
                "pc" => Pica,

                "in" or "inch" => Inch,
                "ft" or "feet" => Feet,

                "mil" => Mil,
                "dip" => DIP,

                "a" or "å" or "angstrom" => Angstrom,

                _ => throw new FormatException($"Unknown length unit '{unit}'.")
            };

            string number = numberFormat is null
                ? value.ToString(provider)
                : value.ToString(numberFormat, provider);

            return $"{number} {unit}";
        }

        public bool Equals(Length other)
        {
            return _lengthMillimeter.Equals(other._lengthMillimeter);
        }

        public bool Equals(Length other, double epsilon)
        {
            return Math.Abs(_lengthMillimeter - other._lengthMillimeter) <= epsilon;
        }

        public override bool Equals(object? obj)
        {
            return obj is Length other && Equals(other);
        }

        public override int GetHashCode()
        {
            return _lengthMillimeter.GetHashCode();
        }

        #endregion

        #region Parsing

        /// <remarks>
        /// The unit is millimeter when no unit is provided. 
        /// </remarks>
        public static bool TryParse(string? text, out Length result)
        {
            result = default;

            if (string.IsNullOrWhiteSpace(text))
                return false;

            text = text.Trim();

            int i = 0;
            while (i < text.Length &&
                  (char.IsDigit(text[i]) || text[i] == '.' || text[i] == '-' || text[i] == '+'))
            {
                i++;
            }

            if (i == 0)
                return false;

            string valuePart = text[..i].Trim();
            string unitPart = text[i..].Trim();

            if (!double.TryParse(
                    valuePart,
                    System.Globalization.NumberStyles.Float,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out double value))
                return false;

            if (string.IsNullOrEmpty(unitPart))
            {
                result = FromMillimeter(value);
                return true;
            }

            unitPart = NormalizeUnit(unitPart);

            if (_unitParsers.TryGetValue(unitPart, out var factory))
            {
                result = factory(value);
                return true;
            }

            return false;
        }

        public static Length Parse(string text)
        {
            if (!TryParse(text, out var result))
                throw new FormatException($"Invalid length format: '{text}'");

            return result;
        }

        #endregion

        public static Length Zero => new Length(0);

        public bool IsZero => _lengthMillimeter == 0;
    }
}
