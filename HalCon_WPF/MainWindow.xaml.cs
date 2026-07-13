using HalconDotNet;
using System.Threading.Tasks;
using System.Windows;

namespace HalCon_WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        HImage hImage = new HImage();
        //模板对象
        HTuple modelID = new HTuple();
        HTuple hv_Row = new HTuple(), hv_Column = new HTuple();
        HTuple hv_Angle = new HTuple(), hv_Score = new HTuple();

        /// <summary>
        /// 读取图片
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ButtonReadImage_Click(object sender, RoutedEventArgs e)
        {
            hImage.ReadImage("F://Users//Desktop//test.png/");
            HSmart.HalconWindow.DispObj(hImage);
        }

        /// <summary>
        /// 执行定位
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ButtonRun_Click(object sender, RoutedEventArgs e)
        {
            //读取本地匹配模板
            //HOperatorSet.ReadShapeModel("F://Users//Desktop//Halcon//Study//1.shm", out modelID);
            HOperatorSet.FindShapeModel(hImage, modelID,
             -0.39, 0.79, 0.7, 0, 0.5, "least_squares", 1, 0.9,
              out hv_Row,
              out hv_Column,
              out hv_Angle,
              out hv_Score
    );
            txtResult.Text = $"分数：{hv_Score.DArr[0]} Row坐标：{hv_Row.DArr[0]} Column坐标：{hv_Column.DArr[0]}  角度： {hv_Angle.DArr[0]} ";

            HOperatorSet.SetColor(HSmart.HalconWindow, "red");
            HOperatorSet.DispCross(HSmart.HalconWindow, hv_Row.DArr[0], hv_Column.DArr[0], 30, hv_Angle.DArr[0]);
        }
        ////持久化
        //HDrawingObject rect;
        //HDrawingObject circle;

        //创建一个自定义字典去接受参数
        List<HDrawingObjectInfo> DrawList = new List<HDrawingObjectInfo>();

        //生成矩形
        private void ButtonRectClick(object sender, RoutedEventArgs e)
        {
            string color = "blue";
            var rect = HDrawingObject.CreateDrawingObject(HDrawingObject.HDrawingObjectType.RECTANGLE1, 100, 200, 300, 300);

            rect.SetDrawingObjectParams("color", color);
            //将绘制的对象添加到自定义的集合当中
            DrawList.Add(new HDrawingObjectInfo()
            {
                Type = "RECTANGLE1",
                Color = color,
                HDrawingObject = rect,
                HTuples = rect.GetHTuples()
            });
            //三个内置的回调函数
            rect.OnDrag(onDrawingObject);
            rect.OnResize(onDrawingObject);
            rect.OnSelect(onDrawingObject);

            //将绘制对象附加在当前窗口
            HSmart.HalconWindow.AttachDrawingObjectToWindow(rect);
        }

        //生成圆形
        private void ButtonCircle(object sender, RoutedEventArgs e)
        {
            string color = "red";
            var circle = HDrawingObject.CreateDrawingObject(HDrawingObject.HDrawingObjectType.CIRCLE, 100, 200, 300, 300);

            circle.SetDrawingObjectParams("color", color);
            //将绘制的对象添加到自定义的集合当中
            DrawList.Add(new HDrawingObjectInfo()
            {
                Type = "CIRCLE",
                Color = color,
                HDrawingObject = circle,
                HTuples = circle.GetHTuples()//结构数组
            });
            //三个内置的回调函数
            circle.OnDrag(onDrawingObject);
            //rect.OnResize(onDrawingObject);
            //rect.OnSelect(onDrawingObject);

            //将绘制对象附加在当前窗口
            HSmart.HalconWindow.AttachDrawingObjectToWindow(circle);
        }
        //获取矩形区域图像  功能：创建匹配模板
        private void ButtonGenRect(object sender, RoutedEventArgs e)
        {
            var draw = DrawList.FirstOrDefault(t => t.Type.Equals("RECTANGLE1"));
            if (draw != null)
            {
                //根据绘制对象的结构性数组生成对应的区域
                var rectObj = draw.GenObject();
                //获取图像对应区域中的图像(局部图像)
                HObject partImage;
                HObject cropImage;

                HOperatorSet.ReduceDomain(hImage, rectObj, out partImage);
                HOperatorSet.CropDomain(partImage, out cropImage);

                HSmart.HalconWindow.DispObj(cropImage);

                //根据绘制的区域生成模板
                HOperatorSet.CreateShapeModel(cropImage, 1, (new HTuple(0)).TupleRad(), (new HTuple(90)).TupleRad(), "auto", "auto", "use_polarity", "auto", "auto", out modelID);
                //将模板图像保存在本地
                HOperatorSet.WriteImage(cropImage, "png", 0, "F://Users//Desktop//Halcon//Study//C#//Halcon_Study//crop.png");
                //生成模板文件
                HOperatorSet.WriteShapeModel(modelID, "F://Users//Desktop//Halcon//Study//C#//Halcon_Study//crop.shm");
            }
        }

        private async void ButtonDrawRect(object sender, RoutedEventArgs e)
        {
            HTuple row1 = new HTuple();
            HTuple column1 = new HTuple();
            HTuple row2 = new HTuple();
            HTuple column2 = new HTuple();
            await Task.Run(() =>
                {
                    HOperatorSet.SetColor(HSmart.HalconWindow, "blue");
                    HOperatorSet.DrawRectangle1(HSmart.HalconWindow, out row1, out column1, out row2, out column2);

                    HObject rectObj;
                    HOperatorSet.GenRectangle1(out rectObj, row1, column1, row2, column2);

                    //获取图像对应区域中的图像(局部图像)
 
                    HObject partImage;
                    HObject cropImage;

                    HOperatorSet.ReduceDomain(hImage, rectObj, out partImage);
                    HOperatorSet.CropDomain(partImage, out cropImage);

                    //生成模板
                    HOperatorSet.CreateShapeModel(cropImage, 1, (new HTuple(0)).TupleRad(), (new HTuple(90)).TupleRad(), "auto", "auto", "use_polarity", "auto", "auto", out modelID);
                    //将模板图像保存在本地
                    HOperatorSet.WriteImage(cropImage, "png", 0, "F://Users//Desktop//Halcon//Study//C#//Halcon_Study//drawcrop.png");
                    //生成模板文件
                    HOperatorSet.WriteShapeModel(modelID, "F://Users//Desktop//Halcon//Study//C#//Halcon_Study//drawcrop.shm");
                });
        }

        private void ButtonDrawCircle(object sender, RoutedEventArgs e)
        {

        }

        //拖动中触发
        private void onDrawingObject(HDrawingObject drawid, HWindow windowHandle, string type)
        {
            RefreshDrawingObjectParam(drawid);
        }

        /// <summary>
        /// 刷新绘制对象内部的结构数组参数
        /// </summary>
        private void RefreshDrawingObjectParam(HDrawingObject drawObj)
        {
            var drawInfo = DrawList.FirstOrDefault(t => t.HDrawingObject.ID.Equals(drawObj.ID));
            if (drawInfo != null)
            {
                drawInfo.HTuples = drawObj.GetHTuples();
            }
        }

    }
}