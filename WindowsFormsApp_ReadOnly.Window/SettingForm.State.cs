using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp_ReadOnly.Game;
using WindowsFormsApp_ReadOnly.Tool;

namespace WindowsFormsApp_ReadOnly.Window;

/// <summary>
/// 编译器生成的异步状态机和闭包。不要手改。
/// </summary>
public partial class SettingForm
{

	/// <summary>
	/// 编译器生成的异步状态机，不要手改。
	/// </summary>
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal sealed class A515BC81 : IAsyncStateMachine
	{
		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public int E682C7AE;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public AsyncTaskMethodBuilder _92177822;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public SettingForm _7F301223;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		internal TaskAwaiter _341C68A3;

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		internal void _881E2622()
		{
			int num = E682C7AE;
			SettingForm CS_0024_003C_003E8__locals0 = _7F301223;
			try
			{
				try
				{
					TaskAwaiter awaiter;
					if (num != 0)
					{
						awaiter = CS_0024_003C_003E8__locals0.C837C811(CS_0024_003C_003E8__locals0._65A2DDBD.Token).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (E682C7AE = 0);
							_341C68A3 = awaiter;
							IAsyncStateMachine __sm42 = this;
							_92177822.AwaitUnsafeOnCompleted(ref awaiter, ref __sm42);
							return;
						}
					}
					else
					{
						awaiter = _341C68A3;
						_341C68A3 = default(TaskAwaiter);
						num = (E682C7AE = -1);
					}
					awaiter.GetResult();
				}
				catch (OperationCanceledException)
				{
				}
				catch (Exception ex2)
				{
					_6B10F114 CS_0024_003C_003E8__locals1 = new _6B10F114();
					Exception _4FBA6D8A = ex2;
					CS_0024_003C_003E8__locals1._4FBA6D8A = _4FBA6D8A;
					CS_0024_003C_003E8__locals0.Invoke((Action)delegate
					{
						MessageBox.Show("分解线程异常：" + CS_0024_003C_003E8__locals1._4FBA6D8A.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					});
				}
				finally
				{
					if (num < 0)
					{
						CS_0024_003C_003E8__locals0.Invoke((Action)delegate
						{
							CS_0024_003C_003E8__locals0._0D181299(CS_0024_003C_003E8__locals0.D886EB0D);
						});
					}
				}
			}
			catch (Exception exception)
			{
				E682C7AE = -2;
				_92177822.SetException(exception);
				return;
			}
			E682C7AE = -2;
			_92177822.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in 881E2622
			this._881E2622();
		}

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		[DebuggerHidden]
		internal void _751B602A(IAsyncStateMachine D3198F87)
		{
			_92177822.SetStateMachine(D3198F87);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine D3198F87)
		{
			//ILSpy generated this explicit interface implementation from .override directive in 751B602A
			this._751B602A(D3198F87);
		}
	}

	/// <summary>
	/// 编译器生成的异步状态机，不要手改。
	/// </summary>
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal sealed class F887B607 : IAsyncStateMachine
	{
		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public int _3818EF9D;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public AsyncTaskMethodBuilder _5BB466A5;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public SettingForm E327331A;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		internal TaskAwaiter _6D8E293B;

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		internal void _750D941B()
		{
			int num = _3818EF9D;
			SettingForm CS_0024_003C_003E8__locals0 = E327331A;
			try
			{
				try
				{
					TaskAwaiter awaiter;
					if (num != 0)
					{
						awaiter = CS_0024_003C_003E8__locals0.A0AD9B91(CS_0024_003C_003E8__locals0.FC2CE22D.Token).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_3818EF9D = 0);
							_6D8E293B = awaiter;
							IAsyncStateMachine __sm135 = this;
							_5BB466A5.AwaitUnsafeOnCompleted(ref awaiter, ref __sm135);
							return;
						}
					}
					else
					{
						awaiter = _6D8E293B;
						_6D8E293B = default(TaskAwaiter);
						num = (_3818EF9D = -1);
					}
					awaiter.GetResult();
				}
				catch (OperationCanceledException)
				{
				}
				catch (Exception ex2)
				{
					DA872E0A CS_0024_003C_003E8__locals1 = new DA872E0A();
					Exception _93A30D = ex2;
					CS_0024_003C_003E8__locals1._93A30D87 = _93A30D;
					CS_0024_003C_003E8__locals0.Invoke((Action)delegate
					{
						MessageBox.Show("满怪线程异常：" + CS_0024_003C_003E8__locals1._93A30D87.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					});
				}
				finally
				{
					if (num < 0)
					{
						CS_0024_003C_003E8__locals0.Invoke((Action)delegate
						{
							CS_0024_003C_003E8__locals0.E58015A5(CS_0024_003C_003E8__locals0._211FD7BF);
						});
					}
				}
			}
			catch (Exception exception)
			{
				_3818EF9D = -2;
				_5BB466A5.SetException(exception);
				return;
			}
			_3818EF9D = -2;
			_5BB466A5.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in 750D941B
			this._750D941B();
		}

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		[DebuggerHidden]
		internal void _94331193(IAsyncStateMachine CC133900)
		{
			_5BB466A5.SetStateMachine(CC133900);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine CC133900)
		{
			//ILSpy generated this explicit interface implementation from .override directive in 94331193
			this._94331193(CC133900);
		}
	}

	/// <summary>
	/// 编译器生成的异步状态机，不要手改。
	/// </summary>
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal sealed class ACA5480D : IAsyncStateMachine
	{
		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public int A5281207;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public AsyncTaskMethodBuilder CF0FE59B;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public SettingForm _931D488F;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		internal TaskAwaiter _4B81862A;

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		internal void _0E1ABC8F()
		{
			int num = A5281207;
			SettingForm CS_0024_003C_003E8__locals0 = _931D488F;
			try
			{
				try
				{
					TaskAwaiter awaiter;
					if (num != 0)
					{
						awaiter = CS_0024_003C_003E8__locals0._4F05B1BF(CS_0024_003C_003E8__locals0._7235D9A1.Token).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (A5281207 = 0);
							_4B81862A = awaiter;
							IAsyncStateMachine __sm228 = this;
							CF0FE59B.AwaitUnsafeOnCompleted(ref awaiter, ref __sm228);
							return;
						}
					}
					else
					{
						awaiter = _4B81862A;
						_4B81862A = default(TaskAwaiter);
						num = (A5281207 = -1);
					}
					awaiter.GetResult();
				}
				catch (OperationCanceledException)
				{
				}
				catch (Exception ex2)
				{
					_4626EEBD CS_0024_003C_003E8__locals1 = new _4626EEBD();
					Exception _9D3CF71D = ex2;
					CS_0024_003C_003E8__locals1._9D3CF71D = _9D3CF71D;
					CS_0024_003C_003E8__locals0.Invoke((Action)delegate
					{
						MessageBox.Show("上票线程异常：" + CS_0024_003C_003E8__locals1._9D3CF71D.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					});
				}
				finally
				{
					if (num < 0)
					{
						CS_0024_003C_003E8__locals0.Invoke((Action)delegate
						{
							CS_0024_003C_003E8__locals0._10BCC486(CS_0024_003C_003E8__locals0.C603D39B);
						});
					}
				}
			}
			catch (Exception exception)
			{
				A5281207 = -2;
				CF0FE59B.SetException(exception);
				return;
			}
			A5281207 = -2;
			CF0FE59B.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in 0E1ABC8F
			this._0E1ABC8F();
		}

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		[DebuggerHidden]
		internal void _1AA93018(IAsyncStateMachine _1631B997)
		{
			CF0FE59B.SetStateMachine(_1631B997);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _1631B997)
		{
			//ILSpy generated this explicit interface implementation from .override directive in 1AA93018
			this._1AA93018(_1631B997);
		}
	}

	/// <summary>
	/// 编译器生成的异步状态机，不要手改。
	/// </summary>
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal sealed class FBA8C035 : IAsyncStateMachine
	{
		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public int _6C08D984;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public AsyncTaskMethodBuilder A1867812;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public SettingForm _7005729C;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		internal TaskAwaiter _2C09200E;

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		internal void _940BA127()
		{
			int num = _6C08D984;
			SettingForm CS_0024_003C_003E8__locals0 = _7005729C;
			try
			{
				try
				{
					TaskAwaiter awaiter;
					if (num != 0)
					{
						awaiter = CS_0024_003C_003E8__locals0._723380B2(CS_0024_003C_003E8__locals0._4F2D673B.Token).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_6C08D984 = 0);
							_2C09200E = awaiter;
							IAsyncStateMachine __sm321 = this;
							A1867812.AwaitUnsafeOnCompleted(ref awaiter, ref __sm321);
							return;
						}
					}
					else
					{
						awaiter = _2C09200E;
						_2C09200E = default(TaskAwaiter);
						num = (_6C08D984 = -1);
					}
					awaiter.GetResult();
				}
				catch (OperationCanceledException)
				{
				}
				catch (Exception ex2)
				{
					_0708920B CS_0024_003C_003E8__locals1 = new _0708920B();
					Exception _192A2D = ex2;
					CS_0024_003C_003E8__locals1._192A2D82 = _192A2D;
					CS_0024_003C_003E8__locals0.Invoke((Action)delegate
					{
						MessageBox.Show("洗票线程异常：" + CS_0024_003C_003E8__locals1._192A2D82.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					});
				}
				finally
				{
					if (num < 0)
					{
						CS_0024_003C_003E8__locals0.Invoke((Action)delegate
						{
							CS_0024_003C_003E8__locals0._95116CAC(CS_0024_003C_003E8__locals0._501C4B29);
						});
					}
				}
			}
			catch (Exception exception)
			{
				_6C08D984 = -2;
				A1867812.SetException(exception);
				return;
			}
			_6C08D984 = -2;
			A1867812.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in 940BA127
			this._940BA127();
		}

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		[DebuggerHidden]
		internal void _5FAA2191(IAsyncStateMachine A8AF4A9B)
		{
			A1867812.SetStateMachine(A8AF4A9B);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine A8AF4A9B)
		{
			//ILSpy generated this explicit interface implementation from .override directive in 5FAA2191
			this._5FAA2191(A8AF4A9B);
		}
	}

	/// <summary>
	/// 编译器生成的异步状态机，不要手改。
	/// </summary>
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal sealed class B9053C93 : IAsyncStateMachine
	{
		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public int _5D9D6BB5;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public AsyncTaskMethodBuilder AA99EB8E;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public SettingForm _8AB26B25;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		internal TaskAwaiter<bool> _2F240228;

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		internal void _9C18A90E()
		{
			int num = _5D9D6BB5;
			SettingForm CS_0024_003C_003E8__locals0 = _8AB26B25;
			try
			{
				try
				{
					TaskAwaiter<bool> awaiter;
					if (num != 0)
					{
						awaiter = Task.Run(() => CS_0024_003C_003E8__locals0.D886EB0D.Wait(TimeSpan.FromSeconds(5.0))).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_5D9D6BB5 = 0);
							_2F240228 = awaiter;
							IAsyncStateMachine __sm414 = this;
							AA99EB8E.AwaitUnsafeOnCompleted(ref awaiter, ref __sm414);
							return;
						}
					}
					else
					{
						awaiter = _2F240228;
						_2F240228 = default(TaskAwaiter<bool>);
						num = (_5D9D6BB5 = -1);
					}
					awaiter.GetResult();
				}
				catch (AggregateException ex) when (ex.InnerException is OperationCanceledException)
				{
				}
				catch (OperationCanceledException)
				{
				}
				catch (Exception ex3)
				{
					_53B4592B CS_0024_003C_003E8__locals1 = new _53B4592B();
					Exception _40968DA = ex3;
					CS_0024_003C_003E8__locals1._40968DA8 = _40968DA;
					CS_0024_003C_003E8__locals0.Invoke((Action)delegate
					{
						MessageBox.Show("停止分解线程失败：" + CS_0024_003C_003E8__locals1._40968DA8.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					});
				}
				finally
				{
					if (num < 0)
					{
						CS_0024_003C_003E8__locals0.Invoke((Action)delegate
						{
							CS_0024_003C_003E8__locals0._0D181299(CS_0024_003C_003E8__locals0.D886EB0D);
						});
					}
				}
			}
			catch (Exception exception)
			{
				_5D9D6BB5 = -2;
				AA99EB8E.SetException(exception);
				return;
			}
			_5D9D6BB5 = -2;
			AA99EB8E.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in 9C18A90E
			this._9C18A90E();
		}

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		[DebuggerHidden]
		internal void B620CCA7(IAsyncStateMachine D6AE142C)
		{
			AA99EB8E.SetStateMachine(D6AE142C);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine D6AE142C)
		{
			//ILSpy generated this explicit interface implementation from .override directive in B620CCA7
			this.B620CCA7(D6AE142C);
		}
	}

	/// <summary>
	/// 编译器生成的异步状态机，不要手改。
	/// </summary>
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal sealed class B3303F1F : IAsyncStateMachine
	{
		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public int _1DA7A685;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public AsyncTaskMethodBuilder _23B99834;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public SettingForm _67A0C639;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		internal TaskAwaiter<bool> _7799E087;

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		internal void AB2DBF31()
		{
			int num = _1DA7A685;
			SettingForm CS_0024_003C_003E8__locals0 = _67A0C639;
			try
			{
				try
				{
					TaskAwaiter<bool> awaiter;
					if (num != 0)
					{
						awaiter = Task.Run(() => CS_0024_003C_003E8__locals0._211FD7BF.Wait(TimeSpan.FromSeconds(5.0))).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_1DA7A685 = 0);
							_7799E087 = awaiter;
							IAsyncStateMachine __sm510 = this;
							_23B99834.AwaitUnsafeOnCompleted(ref awaiter, ref __sm510);
							return;
						}
					}
					else
					{
						awaiter = _7799E087;
						_7799E087 = default(TaskAwaiter<bool>);
						num = (_1DA7A685 = -1);
					}
					awaiter.GetResult();
				}
				catch (AggregateException ex) when (ex.InnerException is OperationCanceledException)
				{
				}
				catch (OperationCanceledException)
				{
				}
				catch (Exception ex3)
				{
					_0F947814 CS_0024_003C_003E8__locals1 = new _0F947814();
					Exception _450D36BD = ex3;
					CS_0024_003C_003E8__locals1._450D36BD = _450D36BD;
					CS_0024_003C_003E8__locals0.Invoke((Action)delegate
					{
						MessageBox.Show("停止满怪线程失败：" + CS_0024_003C_003E8__locals1._450D36BD.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					});
				}
				finally
				{
					if (num < 0)
					{
						CS_0024_003C_003E8__locals0.Invoke((Action)delegate
						{
							CS_0024_003C_003E8__locals0.E58015A5(CS_0024_003C_003E8__locals0._211FD7BF);
						});
					}
				}
			}
			catch (Exception exception)
			{
				_1DA7A685 = -2;
				_23B99834.SetException(exception);
				return;
			}
			_1DA7A685 = -2;
			_23B99834.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in AB2DBF31
			this.AB2DBF31();
		}

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		[DebuggerHidden]
		internal void DB10CA0B(IAsyncStateMachine F0B8B89D)
		{
			_23B99834.SetStateMachine(F0B8B89D);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine F0B8B89D)
		{
			//ILSpy generated this explicit interface implementation from .override directive in DB10CA0B
			this.DB10CA0B(F0B8B89D);
		}
	}

	/// <summary>
	/// 编译器生成的异步状态机，不要手改。
	/// </summary>
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal sealed class ED905B02 : IAsyncStateMachine
	{
		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public int _5F8764AC;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public AsyncTaskMethodBuilder E7B29F35;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public SettingForm _3BA9323A;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		internal TaskAwaiter<bool> _693F59BC;

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		internal void EFA61716()
		{
			int num = _5F8764AC;
			SettingForm CS_0024_003C_003E8__locals0 = _3BA9323A;
			try
			{
				try
				{
					TaskAwaiter<bool> awaiter;
					if (num != 0)
					{
						awaiter = Task.Run(() => CS_0024_003C_003E8__locals0.C603D39B.Wait(TimeSpan.FromSeconds(5.0))).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_5F8764AC = 0);
							_693F59BC = awaiter;
							IAsyncStateMachine __sm606 = this;
							E7B29F35.AwaitUnsafeOnCompleted(ref awaiter, ref __sm606);
							return;
						}
					}
					else
					{
						awaiter = _693F59BC;
						_693F59BC = default(TaskAwaiter<bool>);
						num = (_5F8764AC = -1);
					}
					awaiter.GetResult();
				}
				catch (AggregateException ex) when (ex.InnerException is OperationCanceledException)
				{
				}
				catch (OperationCanceledException)
				{
				}
				catch (Exception ex3)
				{
					_1E110E88 CS_0024_003C_003E8__locals1 = new _1E110E88();
					Exception a49DA89A = ex3;
					CS_0024_003C_003E8__locals1.A49DA89A = a49DA89A;
					CS_0024_003C_003E8__locals0.Invoke((Action)delegate
					{
						MessageBox.Show("停止上票线程失败：" + CS_0024_003C_003E8__locals1.A49DA89A.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					});
				}
				finally
				{
					if (num < 0)
					{
						CS_0024_003C_003E8__locals0.Invoke((Action)delegate
						{
							CS_0024_003C_003E8__locals0._10BCC486(CS_0024_003C_003E8__locals0.C603D39B);
						});
					}
				}
			}
			catch (Exception exception)
			{
				_5F8764AC = -2;
				E7B29F35.SetException(exception);
				return;
			}
			_5F8764AC = -2;
			E7B29F35.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in EFA61716
			this.EFA61716();
		}

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		[DebuggerHidden]
		internal void _7C803881(IAsyncStateMachine _8B0FA502)
		{
			E7B29F35.SetStateMachine(_8B0FA502);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _8B0FA502)
		{
			//ILSpy generated this explicit interface implementation from .override directive in 7C803881
			this._7C803881(_8B0FA502);
		}
	}

	/// <summary>
	/// 编译器生成的异步状态机，不要手改。
	/// </summary>
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal sealed class A83DD20F : IAsyncStateMachine
	{
		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public int _2B20B83F;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public AsyncTaskMethodBuilder B3882B8C;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public SettingForm _2F9AB70F;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		internal TaskAwaiter<bool> EAA23613;

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		internal void _1A948D8C()
		{
			int num = _2B20B83F;
			SettingForm CS_0024_003C_003E8__locals0 = _2F9AB70F;
			try
			{
				try
				{
					TaskAwaiter<bool> awaiter;
					if (num != 0)
					{
						awaiter = Task.Run(() => CS_0024_003C_003E8__locals0._501C4B29.Wait(TimeSpan.FromSeconds(5.0))).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_2B20B83F = 0);
							EAA23613 = awaiter;
							IAsyncStateMachine __sm702 = this;
							B3882B8C.AwaitUnsafeOnCompleted(ref awaiter, ref __sm702);
							return;
						}
					}
					else
					{
						awaiter = EAA23613;
						EAA23613 = default(TaskAwaiter<bool>);
						num = (_2B20B83F = -1);
					}
					awaiter.GetResult();
				}
				catch (AggregateException ex) when (ex.InnerException is OperationCanceledException)
				{
				}
				catch (OperationCanceledException)
				{
				}
				catch (Exception ex3)
				{
					_0E32AA9A CS_0024_003C_003E8__locals1 = new _0E32AA9A();
					Exception _6833B3B = ex3;
					CS_0024_003C_003E8__locals1._6833B3B6 = _6833B3B;
					CS_0024_003C_003E8__locals0.Invoke((Action)delegate
					{
						MessageBox.Show("停止洗票线程失败：" + CS_0024_003C_003E8__locals1._6833B3B6.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					});
				}
				finally
				{
					if (num < 0)
					{
						CS_0024_003C_003E8__locals0.Invoke((Action)delegate
						{
							CS_0024_003C_003E8__locals0._95116CAC(CS_0024_003C_003E8__locals0._501C4B29);
						});
					}
				}
			}
			catch (Exception exception)
			{
				_2B20B83F = -2;
				B3882B8C.SetException(exception);
				return;
			}
			_2B20B83F = -2;
			B3882B8C.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in 1A948D8C
			this._1A948D8C();
		}

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		[DebuggerHidden]
		internal void E5132B94(IAsyncStateMachine _672D85AE)
		{
			B3882B8C.SetStateMachine(_672D85AE);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _672D85AE)
		{
			//ILSpy generated this explicit interface implementation from .override directive in E5132B94
			this.E5132B94(_672D85AE);
		}
	}

	/// <summary>
	/// 编译器生成的异步状态机，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal sealed class _0708920B
	{
		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public Exception _192A2D82;

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		internal void _5A8AAB19()
		{
			MessageBox.Show("洗票线程异常：" + _192A2D82.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	/// <summary>
	/// 编译器生成的异步状态机，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal sealed class _0E32AA9A
	{
		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public Exception _6833B3B6;

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		internal void C59AC1B5()
		{
			MessageBox.Show("停止洗票线程失败：" + _6833B3B6.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	/// <summary>
	/// 编译器生成的异步状态机，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal sealed class _4626EEBD
	{
		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public Exception _9D3CF71D;

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		internal void _74B04682()
		{
			MessageBox.Show("上票线程异常：" + _9D3CF71D.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	/// <summary>
	/// 编译器生成的异步状态机，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal sealed class _1E110E88
	{
		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public Exception A49DA89A;

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		internal void _1E39D111()
		{
			MessageBox.Show("停止上票线程失败：" + A49DA89A.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	/// <summary>
	/// 编译器生成的异步状态机，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal sealed class DA872E0A
	{
		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public Exception _93A30D87;

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		internal void FF1DC53F()
		{
			MessageBox.Show("满怪线程异常：" + _93A30D87.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	/// <summary>
	/// 编译器生成的异步状态机，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal sealed class _0F947814
	{
		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public Exception _450D36BD;

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		internal void _4A213F24()
		{
			MessageBox.Show("停止满怪线程失败：" + _450D36BD.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	/// <summary>
	/// 编译器生成的异步状态机，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal sealed class _6B10F114
	{
		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public Exception _4FBA6D8A;

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		internal void BC0AFE3A()
		{
			MessageBox.Show("分解线程异常：" + _4FBA6D8A.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	/// <summary>
	/// 编译器生成的异步状态机，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal sealed class _53B4592B
	{
		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public Exception _40968DA8;

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		internal void _2885EEA3()
		{
			MessageBox.Show("停止分解线程失败：" + _40968DA8.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	/// <summary>
	/// 编译器生成的异步状态机，不要手改。
	/// </summary>
	[CompilerGenerated]
	internal sealed class _01208CB7
	{
		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public SettingForm _18319795;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public System.Windows.Forms.Timer _2E1B7E07;

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		internal void _1204BD33(object _229FC9A3, EventArgs F717D00D)
		{
			if (_18319795.Opacity < 1.0)
			{
				_18319795.Opacity += 0.05;
				return;
			}
			_18319795.Opacity = 1.0;
			_2E1B7E07.Stop();
			_2E1B7E07.Dispose();
		}
	}

	/// <summary>
	/// 编译器生成的异步状态机，不要手改。
	/// </summary>
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal sealed class CEA37EB7 : IAsyncStateMachine
	{
		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public int C532B102;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public AsyncTaskMethodBuilder AB9FABB2;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public CancellationToken _75A94790;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		internal TaskAwaiter E90C5DAC;

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		internal void _6612532B()
		{
			int c532B = C532B102;
			try
			{
				try
				{
					TaskAwaiter awaiter;
					if (c532B != 0)
					{
						Log.ToMainInfo("🔄 执行手动分解任务...");
						HandleWy.RunManualDecomposition(_75A94790);
						awaiter = Task.Delay(100, _75A94790).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							c532B = (C532B102 = 0);
							E90C5DAC = awaiter;
							IAsyncStateMachine __sm907 = this;
							AB9FABB2.AwaitUnsafeOnCompleted(ref awaiter, ref __sm907);
							return;
						}
					}
					else
					{
						awaiter = E90C5DAC;
						E90C5DAC = default(TaskAwaiter);
						c532B = (C532B102 = -1);
					}
					awaiter.GetResult();
					Log.ToMainSuccess("✅ 分解任务执行完成！");
				}
				catch (OperationCanceledException)
				{
					Log.ToMainError("❌ 手动取消分解任务！");
				}
				catch (Exception ex2)
				{
					Log.ToMainError("❌ 分解线程发生异常：" + ex2.Message);
					throw;
				}
			}
			catch (Exception exception)
			{
				C532B102 = -2;
				AB9FABB2.SetException(exception);
				return;
			}
			C532B102 = -2;
			AB9FABB2.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in 6612532B
			this._6612532B();
		}

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		[DebuggerHidden]
		internal void A73AE29E(IAsyncStateMachine E99DEB29)
		{
			AB9FABB2.SetStateMachine(E99DEB29);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine E99DEB29)
		{
			//ILSpy generated this explicit interface implementation from .override directive in A73AE29E
			this.A73AE29E(E99DEB29);
		}
	}

	/// <summary>
	/// 编译器生成的异步状态机，不要手改。
	/// </summary>
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal sealed class B2117BB4 : IAsyncStateMachine
	{
		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public int _6D34B20E;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public AsyncTaskMethodBuilder _5385F329;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public CancellationToken _0C3912B5;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		internal CoordinateType _5D14F319;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		internal CoordinateType EA20FA27;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		internal TaskAwaiter _6904BF18;

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		internal void E835A31E()
		{
			int num = _6D34B20E;
			try
			{
				try
				{
					if (num != 0)
					{
						_5D14F319 = Data.GetWindowPosition(Address.司南背包ID);
						EA20FA27 = new CoordinateType(_5D14F319.X + 28, _5D14F319.Y + 300);
						_5D14F319.X += 160;
						_5D14F319.Y += 327;
						Global.g_isCleared = false;
						Log.ToMainInfo("🔄 执行手动满怪任务...");
						goto IL_0120;
					}
					TaskAwaiter awaiter = _6904BF18;
					_6904BF18 = default(TaskAwaiter);
					num = (_6D34B20E = -1);
					goto IL_010a;
					IL_010a:
					awaiter.GetResult();
					goto IL_0120;
					IL_0120:
					if (!_0C3912B5.IsCancellationRequested && !Global.g_isCleared)
					{
						if (HandleWy.是否有符合满怪条件玉荣())
						{
							HandleWy.RunManualFullMonster(_0C3912B5, _5D14F319, EA20FA27, isAuto: false);
							awaiter = Task.Delay(100, _0C3912B5).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_6D34B20E = 0);
								_6904BF18 = awaiter;
								IAsyncStateMachine __sm1010 = this;
								_5385F329.AwaitUnsafeOnCompleted(ref awaiter, ref __sm1010);
								return;
							}
							goto IL_010a;
						}
						Log.ToMainError("❌ 背包里没有合适的玉荣，停止满怪!");
					}
				}
				catch (OperationCanceledException)
				{
					Log.ToMainError("❌ 手动取消满怪任务！");
				}
				catch (Exception ex2)
				{
					Log.ToMainError("❌ 满怪线程发生异常：" + ex2.Message);
					throw;
				}
			}
			catch (Exception exception)
			{
				_6D34B20E = -2;
				_5385F329.SetException(exception);
				return;
			}
			_6D34B20E = -2;
			_5385F329.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in E835A31E
			this.E835A31E();
		}

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		[DebuggerHidden]
		internal void _1A9926A6(IAsyncStateMachine EC39171D)
		{
			_5385F329.SetStateMachine(EC39171D);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine EC39171D)
		{
			//ILSpy generated this explicit interface implementation from .override directive in 1A9926A6
			this._1A9926A6(EC39171D);
		}
	}

	/// <summary>
	/// 编译器生成的异步状态机，不要手改。
	/// </summary>
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal sealed class D23E0F1D : IAsyncStateMachine
	{
		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public int _0F01A791;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public AsyncTaskMethodBuilder D3B9E5B0;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public CancellationToken _4F33ED1E;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		internal TaskAwaiter _1E221394;

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		internal void _5612A91F()
		{
			int num = _0F01A791;
			try
			{
				try
				{
					if (num != 0)
					{
						Log.ToMainInfo("🔄 执行手动上票任务...");
						goto IL_0089;
					}
					TaskAwaiter awaiter = _1E221394;
					_1E221394 = default(TaskAwaiter);
					num = (_0F01A791 = -1);
					goto IL_0082;
					IL_0082:
					awaiter.GetResult();
					goto IL_0089;
					IL_0089:
					if (!_4F33ED1E.IsCancellationRequested && HandleWy.RunManualTicketOnce(_4F33ED1E))
					{
						awaiter = Task.Delay(100, _4F33ED1E).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_0F01A791 = 0);
							_1E221394 = awaiter;
							IAsyncStateMachine __sm1096 = this;
							D3B9E5B0.AwaitUnsafeOnCompleted(ref awaiter, ref __sm1096);
							return;
						}
						goto IL_0082;
					}
				}
				catch (OperationCanceledException)
				{
					Log.ToMainError("❌ 手动取消上票任务！");
				}
				catch (Exception ex2)
				{
					Log.ToMainError("❌ 上票线程发生异常：" + ex2.Message);
					throw;
				}
			}
			catch (Exception exception)
			{
				_0F01A791 = -2;
				D3B9E5B0.SetException(exception);
				return;
			}
			_0F01A791 = -2;
			D3B9E5B0.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in 5612A91F
			this._5612A91F();
		}

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		[DebuggerHidden]
		internal void DE3C7B8C(IAsyncStateMachine _9894CF0A)
		{
			D3B9E5B0.SetStateMachine(_9894CF0A);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _9894CF0A)
		{
			//ILSpy generated this explicit interface implementation from .override directive in DE3C7B8C
			this.DE3C7B8C(_9894CF0A);
		}
	}

	/// <summary>
	/// 编译器生成的异步状态机，不要手改。
	/// </summary>
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal sealed class E9AC7332 : IAsyncStateMachine
	{
		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public int C313AF8A;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public AsyncTaskMethodBuilder _373FA700;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		public CancellationToken _62B809BE;

		/// <summary>
		/// 编译器生成的状态机字段，不要手改。
		/// </summary>
		internal TaskAwaiter E6B2E02B;

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		internal void C3B03704()
		{
			int c313AF8A = C313AF8A;
			try
			{
				try
				{
					if (c313AF8A != 0)
					{
						Global.g_isPolished = false;
						Log.ToMainInfo("🔄 执行手动洗票任务...");
						goto IL_00a6;
					}
					TaskAwaiter awaiter = E6B2E02B;
					E6B2E02B = default(TaskAwaiter);
					c313AF8A = (C313AF8A = -1);
					goto IL_0090;
					IL_0090:
					awaiter.GetResult();
					goto IL_00a6;
					IL_00a6:
					if (!_62B809BE.IsCancellationRequested && !Global.g_isPolished)
					{
						if (HandleWy.是否有玉碎片())
						{
							HandleWy.洗票(_62B809BE);
							awaiter = Task.Delay(100, _62B809BE).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								c313AF8A = (C313AF8A = 0);
								E6B2E02B = awaiter;
								IAsyncStateMachine __sm1184 = this;
								_373FA700.AwaitUnsafeOnCompleted(ref awaiter, ref __sm1184);
								return;
							}
							goto IL_0090;
						}
						Log.ToMainError("❌ 背包里没有辟邪玉碎片或者小于设置的预留碎片，停止洗票!");
					}
				}
				catch (OperationCanceledException)
				{
					Log.ToMainError("❌ 手动取消洗票任务！");
				}
				catch (Exception ex2)
				{
					Log.ToMainError("❌ 洗票线程发生异常：" + ex2.Message);
					throw;
				}
			}
			catch (Exception exception)
			{
				C313AF8A = -2;
				_373FA700.SetException(exception);
				return;
			}
			C313AF8A = -2;
			_373FA700.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in C3B03704
			this.C3B03704();
		}

		/// <summary>
		/// 编译器生成的状态机方法，不要手改。
		/// </summary>
		[DebuggerHidden]
		internal void _31370F2D(IAsyncStateMachine _4C1A1B38)
		{
			_373FA700.SetStateMachine(_4C1A1B38);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine _4C1A1B38)
		{
			//ILSpy generated this explicit interface implementation from .override directive in 31370F2D
			this._31370F2D(_4C1A1B38);
		}
	}
}
