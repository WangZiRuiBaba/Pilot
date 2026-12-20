using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Tool.KeyMouse;

namespace WindowsFormsApp_ReadOnly.Tool;

/// <summary>
/// 贝塞尔曲线移动。
/// </summary>
internal partial class VNCKeyMouse
{

	/// <summary>
	/// 执行曲线移动
	/// 使用贝塞尔曲线模拟自然的鼠标移动轨迹
	/// </summary>
	/// <param name="startX">起始 X 坐标</param>
	/// <param name="startY">起始 Y 坐标</param>
	/// <param name="endX">目标 X 坐标</param>
	/// <param name="endY">目标 Y 坐标</param>
	/// <param name="distance">移动距离</param>
	/// <param name="rand">随机数生成器（用于添加随机性）</param>
	private void PerformCurvedMovement(int startX, int startY, int endX, int endY, double distance, Random rand)
	{
		CalculateOptimalSteps(distance);
		double curvature = CalculateCurvature(distance, rand);
		List<BezierPoint> list = GenerateWaypoints(startX, startY, endX, endY, distance, curvature, rand);
		for (int i = 0; i < list.Count - 1; i++)
		{
			BezierPoint start = list[i];
			BezierPoint end = list[i + 1];
			double num = Math.Sqrt(Math.Pow(end.X - start.X, 2.0) + Math.Pow(end.Y - start.Y, 2.0));
			int num2 = Math.Max(3, (int)(num / 8.0));
			BezierControlPoints controlPoints = GenerateSegmentBezierCurve(start, end, num, rand);
			for (int j = 1; j <= num2; j++)
			{
				double t = (double)j / (double)num2;
				BezierPoint bezierPoint = CalculateBezierPoint(t, controlPoints);
				int x = (int)bezierPoint.X + rand.Next(-1, 2);
				int y = (int)bezierPoint.Y + rand.Next(-1, 2);
				SendPointerEvent(x, y, 0);
				int num3 = CalculateNaturalDelay(distance, num, j, num2, rand);
				if (num3 > 0)
				{
					Thread.Sleep(num3);
				}
			}
		}
	}

	/// <summary>
	/// 计算最优步数
	/// 根据移动距离计算需要多少步来完成移动，距离越远步数越多
	/// </summary>
	/// <param name="distance">移动距离</param>
	/// <returns>最优步数</returns>
	private int CalculateOptimalSteps(double distance)
	{
		if (distance < 20.0)
		{
			return Math.Max(5, (int)(distance / 3.0));
		}
		if (distance < 100.0)
		{
			return Math.Max(12, (int)(distance / 5.0));
		}
		if (distance < 300.0)
		{
			return Math.Max(20, (int)(distance / 8.0));
		}
		return Math.Max(30, Math.Min(60, (int)(distance / 10.0)));
	}

	/// <summary>
	/// 计算曲线曲率
	/// 根据移动距离和随机因子计算贝塞尔曲线的曲率
	/// </summary>
	/// <param name="distance">移动距离</param>
	/// <param name="rand">随机数生成器</param>
	/// <returns>曲线曲率值</returns>
	private double CalculateCurvature(double distance, Random rand)
	{
		double num = Math.Min(0.08, distance / 2000.0);
		double num2 = 0.8 + rand.NextDouble() * 0.4;
		return num * num2;
	}

	/// <summary>
	/// 生成路径点
	/// 根据起始点、终点、距离和曲率生成中间路径点，用于创建自然的移动轨迹
	/// </summary>
	/// <param name="startX">起始 X 坐标</param>
	/// <param name="startY">起始 Y 坐标</param>
	/// <param name="endX">目标 X 坐标</param>
	/// <param name="endY">目标 Y 坐标</param>
	/// <param name="distance">移动距离</param>
	/// <param name="curvature">曲线曲率</param>
	/// <param name="rand">随机数生成器</param>
	/// <returns>路径点列表</returns>
	private List<BezierPoint> GenerateWaypoints(int startX, int startY, int endX, int endY, double distance, double curvature, Random rand)
	{
		List<BezierPoint> list = new List<BezierPoint>();
		list.Add(new BezierPoint(startX, startY));
		if (distance > 300.0)
		{
			int num = Math.Min(2, (int)(distance / 400.0));
			for (int i = 1; i <= num; i++)
			{
				double num2 = (double)i / (double)(num + 1);
				double num3 = (double)startX + (double)(endX - startX) * num2;
				double num4 = (double)startY + (double)(endY - startY) * num2;
				double num5 = Math.Sin(num2 * Math.PI) * distance * curvature * 0.5;
				double num6 = endX - startX;
				double num7 = (0.0 - (double)(endY - startY)) / distance;
				double num8 = num6 / distance;
				double num9 = (rand.NextDouble() - 0.5) * distance * 0.03;
				num5 += num9;
				double x = num3 + num7 * num5;
				double y = num4 + num8 * num5;
				list.Add(new BezierPoint(x, y));
			}
		}
		list.Add(new BezierPoint(endX, endY));
		return list;
	}

	/// <summary>
	/// GenerateSegmentBezierCurve。
	/// </summary>
	private BezierControlPoints GenerateSegmentBezierCurve(BezierPoint start, BezierPoint end, double segmentDistance, Random rand)
	{
		BezierControlPoints result = new BezierControlPoints
		{
			P0 = start,
			P3 = end
		};
		double num = end.X - start.X;
		double num2 = end.Y - start.Y;
		double num3 = Math.Min(segmentDistance * 0.1, 15.0);
		double num4 = start.X + num * 0.3;
		double num5 = start.Y + num2 * 0.3;
		double num6 = (0.0 - num2) / segmentDistance;
		double num7 = num / segmentDistance;
		double num8 = (rand.NextDouble() - 0.5) * num3;
		result.P1 = new BezierPoint(num4 + num6 * num8, num5 + num7 * num8);
		double num9 = start.X + num * 0.7;
		double num10 = start.Y + num2 * 0.7;
		double num11 = (rand.NextDouble() - 0.5) * num3;
		result.P2 = new BezierPoint(num9 + num6 * num11, num10 + num7 * num11);
		return result;
	}

	/// <summary>
	/// CalculateNaturalDelay。
	/// </summary>
	private int CalculateNaturalDelay(double totalDistance, double segmentDistance, int currentStep, int totalSteps, Random rand)
	{
		double num = Math.Max(1.0, 8.0 - totalDistance / 100.0);
		double progress = (double)currentStep / (double)totalSteps;
		double num2 = CalculateSpeedCurve(progress);
		double num3 = num / num2;
		double num4 = 0.7 + rand.NextDouble() * 0.1;
		num3 *= num4;
		return Math.Max(1, Math.Min(15, (int)num3));
	}

	/// <summary>
	/// 计算速度曲线
	/// 根据移动进度计算速度因子，模拟人类移动的加速-匀速-减速过程
	/// </summary>
	/// <param name="progress">移动进度（0.0-1.0）</param>
	/// <returns>速度因子</returns>
	private double CalculateSpeedCurve(double progress)
	{
		// 前10%：加速阶段
		if (progress < 0.1)
		{
			return 0.3 + progress * 2.0;
		}
		// 10%-80%：匀速阶段（带轻微波动）
		if (progress < 0.8)
		{
			double num = (progress - 0.1) / 0.7;
			return 0.8 + 0.4 * Math.Sin(num * Math.PI * 2.0) * 0.3;
		}
		// 后20%：减速阶段
		double num2 = (progress - 0.8) / 0.2;
		return 1.0 - num2 * 0.6;
	}

	/// <summary>
	/// 二次缓入缓出函数
	/// 用于平滑的动画过渡效果
	/// </summary>
	/// <param name="t">时间参数（0.0-1.0）</param>
	/// <returns>缓动值</returns>
	private double EaseInOutQuad(double t)
	{
		if (!(t < 0.5))
		{
			return -1.0 + (4.0 - 2.0 * t) * t;
		}
		return 2.0 * t * t;
	}

	/// <summary>
	/// 生成贝塞尔曲线控制点
	/// 为完整的移动路径生成贝塞尔曲线的四个控制点
	/// </summary>
	/// <param name="startX">起始 X 坐标</param>
	/// <param name="startY">起始 Y 坐标</param>
	/// <param name="endX">目标 X 坐标</param>
	/// <param name="endY">目标 Y 坐标</param>
	/// <param name="distance">移动距离</param>
	/// <param name="rand">随机数生成器</param>
	/// <returns>贝塞尔曲线控制点</returns>
	private BezierControlPoints GenerateBezierControlPoints(int startX, int startY, int endX, int endY, double distance, Random rand)
	{
		BezierControlPoints result = new BezierControlPoints
		{
			P0 = new BezierPoint(startX, startY),
			P3 = new BezierPoint(endX, endY)
		};
		double num = endX - startX;
		double num2 = endY - startY;
		double num3 = Math.Min(distance * 0.25, 100.0);
		double num4 = (double)startX + num * 0.33;
		double num5 = (double)startY + num2 * 0.33;
		double num6 = (0.0 - num2) / distance;
		double num7 = num / distance;
		double num8 = (rand.NextDouble() - 0.5) * num3;
		num4 += num6 * num8;
		num5 += num7 * num8;
		result.P1 = new BezierPoint(num4, num5);
		double num9 = (double)startX + num * 0.67;
		double num10 = (double)startY + num2 * 0.67;
		double num11 = (rand.NextDouble() - 0.5) * num3;
		num9 += num6 * num11;
		num10 += num7 * num11;
		result.P2 = new BezierPoint(num9, num10);
		return result;
	}

	/// <summary>
	/// 计算贝塞尔曲线上的点
	/// 使用三次贝塞尔曲线公式计算指定参数 t 对应的点坐标
	/// </summary>
	/// <param name="t">曲线参数（0.0-1.0，0为起点，1为终点）</param>
	/// <param name="controlPoints">贝塞尔曲线控制点</param>
	/// <returns>曲线上的点坐标</returns>
	private BezierPoint CalculateBezierPoint(double t, BezierControlPoints controlPoints)
	{
		// 三次贝塞尔曲线公式：B(t) = (1-t)³P₀ + 3(1-t)²tP₁ + 3(1-t)t²P₂ + t³P₃
		double num = 1.0 - t;
		double num2 = t * t;
		double num3 = num * num;
		double num4 = num3 * num; // (1-t)³
		double num5 = num2 * t;   // t³
		// 计算 X 坐标
		double x = num4 * controlPoints.P0.X + 3.0 * num3 * t * controlPoints.P1.X + 3.0 * num * num2 * controlPoints.P2.X + num5 * controlPoints.P3.X;
		// 计算 Y 坐标
		double y = num4 * controlPoints.P0.Y + 3.0 * num3 * t * controlPoints.P1.Y + 3.0 * num * num2 * controlPoints.P2.Y + num5 * controlPoints.P3.Y;
		return new BezierPoint(x, y);
	}

	/// <summary>
	/// Calculate拖拽Delay。
	/// </summary>
	private int CalculateDragDelay(double distance, int currentStep, int totalSteps, int baseStepDelay, Random rand)
	{
		int num = Math.Max(baseStepDelay, 5);
		double t = (double)currentStep / (double)totalSteps;
		double num2 = 0.8 + 0.4 * EaseInOutQuad(t);
		int num3 = (int)((double)num / num2);
		num3 += rand.Next(-baseStepDelay / 3, baseStepDelay / 3 + 1);
		return Math.Max(1, num3);
	}
}
