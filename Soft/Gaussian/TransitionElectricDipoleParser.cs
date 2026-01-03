using System.Globalization;

namespace Soft.Gaussian
{
    internal class TransitionElectricDipoleParser : ISectionParser
    {
        private readonly List<TransitionElectricDipole> _results = new();

        private bool _active;
        private int _headerLinesToSkip;

        public IReadOnlyList<TransitionElectricDipole> Results => _results;

        public bool IsActive => _active;

        public bool IsFinished { get; private set; }

        public bool CanEnter(string line)
        {
            return line.Contains(
                "Ground to excited state transition electric dipole moments",
                StringComparison.Ordinal);
        }

        public void ProcessLine(string line)
        {
            // 1️⃣ 进入解析块
            if (!_active)
            {
                _active = true;
                _headerLinesToSkip = 1; // 表头行
                _results.Clear();
                return;
            }

            // 2️⃣ 判断是否遇到下一个 section（结束）
            if (line.StartsWith(
                "Ground to excited state transition velocity dipole moments",
                StringComparison.Ordinal))
            {
                _active = false;
                IsFinished = true;
                return;
            }

            // 3️⃣ 跳过表头
            if (_headerLinesToSkip > 0)
            {
                _headerLinesToSkip--;
                return;
            }

            // 4️⃣ 空行防御
            if (string.IsNullOrWhiteSpace(line))
                return;

            // 5️⃣ 解析数据行
            var parts = line.Split(
                ' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length < 6)
            {
                _active = false;
                return;
            }

            if (!int.TryParse(parts[0], out int value))
            {
                _active = false;
                return; 
            }

            var culture = CultureInfo.InvariantCulture;

            int state = int.Parse(parts[0], culture);
            double x = double.Parse(parts[1], culture);
            double y = double.Parse(parts[2], culture);
            double z = double.Parse(parts[3], culture);
            double dipS = double.Parse(parts[4], culture);
            double osc = double.Parse(parts[5], culture);

            _results.Add(new TransitionElectricDipole(
                state, x, y, z, dipS, osc));

            // TransitionElectricDipole 是“多次出现，取最后一次”
            IsFinished = false;
        }
    }
}
