using System;
using System.Collections.Generic;
using System.Text;

namespace Soft
{
    public interface ISectionParser
    {
        /// <summary>
        /// 是否进入该解析块
        /// </summary>
        bool CanEnter(string line);

        /// <summary>
        /// 是否正在解析中
        /// </summary>
        bool IsActive { get; }

        /// <summary>
        /// 处理一行
        /// </summary>
        void ProcessLine(string line);

        /// <summary>
        /// 是否完成
        /// </summary>
        bool IsFinished { get; }
    }
}
