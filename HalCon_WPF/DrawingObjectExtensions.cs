using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HalCon_WPF
{
    public static class DrawingObjectExtensions
    {
        /// <summary>
        /// 创建一个扩展方法获取 HDrawingObject  的参数
        /// </summary>
        /// <param name="drawingObject"></param>
        /// <returns></returns>
        public static HTuple[] GetHTuples(this HDrawingObject drawingObject)
        {
            HTuple[]? hTuples = null;
            string type = drawingObject.GetDrawingObjectParams("type");
            switch (type)
            {
                case "rectangle1":              
                    {
                        hTuples = new HTuple[4];
                        hTuples[0] = drawingObject.GetDrawingObjectParams("row1");
                        hTuples[1] = drawingObject.GetDrawingObjectParams("column1");
                        hTuples[2] = drawingObject.GetDrawingObjectParams("row2");
                        hTuples[3] = drawingObject.GetDrawingObjectParams("column2");
                    }
                    break;
                case "circle":
                    {
                        hTuples = new HTuple[3];
                        hTuples[0] = drawingObject.GetDrawingObjectParams("row");
                        hTuples[1] = drawingObject.GetDrawingObjectParams("column");
                        hTuples[2] = drawingObject.GetDrawingObjectParams("radius");      
                    }
                    break;
            }
            return hTuples;
        }

        /// <summary>
        /// 根据绘制对象生成不同结构形状
        /// </summary>
        /// <param name="drawingObjectInfo"></param>
        /// <returns></returns>
        public static HObject GenObject(this HDrawingObjectInfo drawingObjInfo)
        {
            HObject hObject = null;
            switch (drawingObjInfo.Type) {
                case "RECTANGLE1":
                    HOperatorSet.GenRectangle1(out hObject, drawingObjInfo.HTuples[0], drawingObjInfo.HTuples[1], drawingObjInfo.HTuples[2], drawingObjInfo.HTuples[3]);
                    break;     
                case "CIRCLE":
                    HOperatorSet.GenCircle(out hObject, drawingObjInfo.HTuples[0], drawingObjInfo.HTuples[1], drawingObjInfo.HTuples[2]);
                    break;
            }
            return hObject;
        }
    }
}
