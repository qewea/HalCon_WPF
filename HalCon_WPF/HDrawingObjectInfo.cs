using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HalCon_WPF
{
    public class HDrawingObjectInfo
    {
        /// <summary>
        /// 自定义的绘制对象
        /// </summary>
        public string Type { get; set; }

        public string Color { get; set; }

        public HDrawingObject HDrawingObject { get; set; }
        /// <summary>
        /// 结构数组
        /// 例如：矩形就包含4个点信息
        /// 圆就包括3个点信息 row column
        /// </summary>
        public HTuple[]? HTuples { get; set; }
    }
}
