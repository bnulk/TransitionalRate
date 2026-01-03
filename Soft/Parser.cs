

namespace Soft
{
    public sealed class Parser
    {
        private readonly List<ISectionParser> _parsers;

        public Parser(IEnumerable<ISectionParser> parsers)
        {
            _parsers = parsers.ToList();
        }

        public void Parse(string filePath)
        {
            using var reader = new StreamReader(filePath);

            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                if (line is null) continue;

                foreach (var parser in _parsers)
                {
                    if (parser.IsActive || parser.CanEnter(line))
                    {
                        parser.ProcessLine(line);
                    }
                }
            }
        }
    }
}
