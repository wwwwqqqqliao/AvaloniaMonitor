using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia.Threading;
using AvaloniaApplication1.Models;
// 必须添加LiveCharts2的命名空间
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace AvaloniaApplication1.ViewModels
{

    public partial class MonitorViewModel : ObservableObject
    {

        public string time { get; set; } = "2026/03/01 08:30:01"; // 修正1：私有字段加下划线（_time）

        public List<MonitorModel> ItemList { get; set; } = new List<MonitorModel>() {
           new MonitorModel(){ ItemHeader= "电压",Value=381,Unit="V"},
           new MonitorModel(){ ItemHeader= "电压",Value=392,Unit="V"},
           new MonitorModel(){ ItemHeader= "电压",Value=393,Unit="V"},
            new MonitorModel(){ ItemHeader= "电压",Value=394,Unit="V"},
           new MonitorModel(){ ItemHeader= "电压",Value=395,Unit="V"},
           new MonitorModel(){ ItemHeader= "电压",Value=396,Unit="V"},
           new MonitorModel(){ ItemHeader= "电压",Value=394,Unit="V"},
           new MonitorModel(){ ItemHeader= "电压",Value=395,Unit="V"},
           new MonitorModel(){ ItemHeader= "电压",Value=396,Unit="V"},
            new MonitorModel(){ ItemHeader= "电压",Value=397,Unit="V"},
           new MonitorModel(){ ItemHeader= "电压",Value=390,Unit="V"},
           new MonitorModel(){ ItemHeader= "电压",Value=400,Unit="V"}
        };


        // 修复1：Series类型改为IEnumerable<ISeries>（LiveCharts2要求的正确类型）
        public IEnumerable<ISeries> Series { get; set; } = new List<ISeries>
        {
            // 直接初始化单个LineSeries
            new LineSeries<double>
            {
                Name = "电压1",
                Values = new double[] { 381, 312, 393, 394, 325, 396, 327, 390, 400, 312, 393, 394 },
                Fill = null, // 取消填充，只显示折线
                GeometrySize = 5, // 数据点大小
                Stroke = new SolidColorPaint { Color = SKColors.Blue, StrokeThickness = 2 }, // 折线颜色和宽度
                GeometryFill = new SolidColorPaint { Color = SKColors.Red } // 数据点填充颜色
            },
            //直接初始化单个LineSeries
            new LineSeries<double>
            {
                Name = "电压2",
                Values = new double[] { 343, 319, 343, 327, 336, 356, 377, 388, 410, 343, 327, 336 },
                Fill = null, // 取消填充，只显示折线
                GeometrySize = 10, // 数据点大小
                Stroke = new SolidColorPaint { Color = SKColors.Green, StrokeThickness = 2 }, // 折线颜色和宽度
                GeometryFill = new SolidColorPaint { Color = SKColors.Red } // 数据点填充颜色
            },
        };



        // 改为私有字段+公开属性，支持动态更新
        private List<Axis> _xAxes;
        public IEnumerable<Axis> XAxes
        {
            get => _xAxes;
            set
            {
                _xAxes = (List<Axis>)value;
                OnPropertyChanged(nameof(XAxes));
            }
        }



        public IEnumerable<Axis> YAxes { get; set; } = new List<Axis>
        {
            new Axis()
            {
                MinLimit = 300, // Y轴最小值
                MaxLimit = 420, // Y轴最大值
                LabelsPaint = new SolidColorPaint(SKColors.Black), // Y轴标签颜色
                TextSize = 12, // Y轴标签字体大小
                // 添加刻度线样式（可选）
                TicksPaint = new SolidColorPaint(SKColors.Gray) { StrokeThickness = 1 },
                SeparatorsPaint = new SolidColorPaint(SKColors.LightGray) { StrokeThickness = 1 }

            }
        };

        public MonitorViewModel()
        {
            Task.Run(async () =>
            {
                while (true)
                {
                    // 使用Dispatcher确保UI线程更新（Avalonia必须）
                    await Dispatcher.UIThread.InvokeAsync(() =>
                    {
                        time = System.DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
                        UpdateXAxisLabels(); // 实时更新X轴时间标签
                    });

                    await Task.Delay(1000); // 每秒更新一次
                }
            });
        }




        /// <summary>
        /// 更新X轴时间标签：生成过去1分钟内，每5秒一个的时间刻度
        /// </summary>
        private void UpdateXAxisLabels()
        {
            var labels = new List<string>();
            var now = DateTime.Now;

            // 生成12个时间标签（1分钟，每5秒一个）
            for (int i = 11; i >= 0; i--)
            {
                // 从当前时间向前推 i*5 秒
                var timePoint = now.AddSeconds(-i * 5);
                // 格式化为 "mm:ss"（分:秒），也可以用 "HH:mm:ss" 显示完整时间
                labels.Add(timePoint.ToString("mm:ss"));
            }

            // 更新X轴配置
            XAxes = new List<Axis>
            {
                new Axis()
                {
                    Labels = labels,
                    LabelsPaint = new SolidColorPaint(SKColors.Black),
                    TextSize = 12,

                   
                }
            };
        }

    }
}