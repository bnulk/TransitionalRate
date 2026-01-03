using System.Globalization;


namespace Soft.Gaussian
{
    public sealed class ScfEnergyParser : ISectionParser
    {
        public bool IsActive { get; private set; }
        public bool IsFinished { get; private set; }

        public double? FinalEnergy { get; private set; }

        public bool CanEnter(string line)
            => line.Contains("SCF Done:");

        public void ProcessLine(string line)
        {
            if (!line.Contains("SCF Done:"))
                return;

            IsActive = true;

            var idx = line.IndexOf('=');
            var value = line[(idx + 1)..]
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)[0];

            FinalEnergy = double.Parse(
                value, CultureInfo.InvariantCulture);

            // SCF 是“多次出现，取最后一次”
            IsFinished = false;
        }
    }
}
