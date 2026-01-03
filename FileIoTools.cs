using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Gaussian
{
    public static class FileIoTools
    {
        /// <summary>
        /// 读文件中的最后一个标记行的位置
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <param name="marker">标记</param>
        /// <returns>该标识所在行的起始字节偏移量</returns>
        public static long FindLastMarkerPosition(string filePath, string marker)
        {
            using FileStream fs = new FileStream(
                filePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read
            );

            using StreamReader reader = new StreamReader(fs, Encoding.UTF8);

            long lastPosition = -1;
            string? line;

            while (true)
            {
                long lineStartPos = fs.Position;
                line = reader.ReadLine();
                if (line == null)
                    break;

                if (line.Contains(marker))
                {
                    lastPosition = lineStartPos;
                }
            }

            return lastPosition;
        }

        /// <summary>
        /// 读文件中的最后一个标记行的行号
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <param name="marker">标记</param>
        /// <returns>该标识的行号</returns>
        public static int FindLastMarkerLineNumber(string filePath, string marker)
        {
            using var reader = new StreamReader(filePath);

            int lineNumber = 0;
            int lastLine = -1;
            string? line;

            while ((line = reader.ReadLine()) != null)
            {
                lineNumber++;
                if (line.Contains(marker))
                    lastLine = lineNumber;
            }

            return lastLine;
        }

        /// <summary>
        /// 字符串解析为双精度浮点数，使用不变区域性
        /// </summary>
        /// <param name="s"></param>
        /// <returns></returns>
        public static double ParseDouble(string s)
        {
            return double.Parse(s, CultureInfo.InvariantCulture);
        }















    }
}
