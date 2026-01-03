using Gaussian;
using System.Globalization;
using System.Net.ServerSentEvents;
using System.Text;
using Soft;
using Soft.Gaussian;



namespace TransitionalRate
{
    public partial class Form1 : Form
    {
        string outFilePath = string.Empty;

        public Form1()
        {
            InitializeComponent();
        }

        private void OK_Click(object sender, EventArgs e)
        {
            //获取文件路径
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Out and Log files (*.out, *.log)|*.out;*.log|All files (*.*)|*.*"; // 设置文件过滤器

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                outFilePath = dialog.FileName;
            }
            else
            {
                outFilePath = string.Empty;
            }

            try
            {
                // ===============================
                // 1️⃣ 构造各个解析插件
                // ===============================

                var scfEnergyParser = new ScfEnergyParser();
                var transitionDipoleParser = new TransitionElectricDipoleParser();

                // ===============================
                // 2️⃣ 组装 Gaussian 解析器
                // ===============================

                var parser = new Parser(new ISectionParser[]
                {
                scfEnergyParser,
                transitionDipoleParser,
                });

                // ===============================
                // 3️⃣ 执行解析（流式，大文件安全）
                // ===============================

                parser.Parse(outFilePath);

                // ===============================
                // 4️⃣ 使用解析结果（以能量为例）
                // ===============================

                if (scfEnergyParser.FinalEnergy.HasValue)
                {
                    double energy = scfEnergyParser.FinalEnergy.Value;

                    result.Text =
                        $"Final SCF Energy = {energy.ToString("F8", CultureInfo.InvariantCulture)} Hartree";
                }
                else
                {
                    result.Text =
                        "SCF energy not found in log file.";
                }

                // ===============================
                // 4️⃣ 使用解析结果（以跃迁电偶极为例）
                // ===============================

                if (transitionDipoleParser.Results != null &&
                    transitionDipoleParser.Results.Any())
                {
                    List<TransitionElectricDipole> transitionElectricDipoles =
                        transitionDipoleParser.Results.ToList();

                    StringBuilder sb= new StringBuilder();
                    for(int i = 0; i < transitionElectricDipoles.Count;i++)
                    {
                        sb.AppendLine(
                            $"State {transitionElectricDipoles[i].State}: " +
                            $"μx = {transitionElectricDipoles[i].X.ToString("F6", CultureInfo.InvariantCulture)} " +
                            $"μy = {transitionElectricDipoles[i].Y.ToString("F6", CultureInfo.InvariantCulture)} " +
                            $"μz = {transitionElectricDipoles[i].Z.ToString("F6", CultureInfo.InvariantCulture)} " +
                            $"DipoleStrength = {transitionElectricDipoles[i].DipoleStrength.ToString("F6", CultureInfo.InvariantCulture)} "+
                            $"OscillatorStrength = {transitionElectricDipoles[i].OscillatorStrength.ToString("F6", CultureInfo.InvariantCulture)}");
                    }

                    result.Text +=
                        "\n" + $"Found {transitionElectricDipoles.Count} transition electric dipoles."
                        + "\n" + sb.ToString();
                }
                else
                {
                    result.Text +=
                        "\n" + "Transition electric dipole data not found in log file.";
                }



            }
            catch (InvalidOperationException ex)
            {
                // 捕获并处理异常
                result.Text = $"An error occurred: {ex.Message}";
            }

        }

    }
}
