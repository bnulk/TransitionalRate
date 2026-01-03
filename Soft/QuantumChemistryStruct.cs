using System;
using System.Collections.Generic;
using System.Text;

namespace Soft
{
    /// <summary>
    /// 跃迁电偶极矩
    /// </summary>
    public readonly struct TransitionElectricDipole
    {
        public readonly int State;
        public readonly double X;
        public readonly double Y;
        public readonly double Z;
        public readonly double DipoleStrength;
        public readonly double OscillatorStrength;

        public TransitionElectricDipole(
            int state,
            double x,
            double y,
            double z,
            double dipoleStrength,
            double oscillatorStrength)
        {
            State = state;
            X = x;
            Y = y;
            Z = z;
            DipoleStrength = dipoleStrength;
            OscillatorStrength = oscillatorStrength;
        }

        /// <summary>
        /// 跃迁偶极矩模长 |μ|
        /// </summary>
        public double Norm =>
            Math.Sqrt(X * X + Y * Y + Z * Z);
    }
}
