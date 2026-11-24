using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualBasic.CompilerServices;
using SbudETorNaD1NcbNFmu;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common;

public class clsFunc_NamePipes
{
	public class cSTR_NamePipeMessage
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private bool booleanField_0547;

		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private string stringField_0548;

		internal static cSTR_NamePipeMessage cqFoyS6oBmTTpwlPdhff;

		public bool status
		{
			[CompilerGenerated]
			get
			{
				return booleanField_0547;
			}
			[CompilerGenerated]
			set
			{
				booleanField_0547 = value;
			}
		}

		public string message
		{
			[CompilerGenerated]
			get
			{
				return stringField_0548;
			}
			[CompilerGenerated]
			set
			{
				stringField_0548 = value;
			}
		}

		public cSTR_NamePipeMessage()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		static cSTR_NamePipeMessage()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool AMVV626ok2T8GEBLWaxe()
		{
			return cqFoyS6oBmTTpwlPdhff == null;
		}

		internal static cSTR_NamePipeMessage D04GRD6oQWLJqDOC6jLS()
		{
			return cqFoyS6oBmTTpwlPdhff;
		}
	}

	[CompilerGenerated]
	private sealed class VB_0024StateMachine_13_NamePipe_CallPipe : IAsyncStateMachine
	{
		public int _0024State;

		public AsyncTaskMethodBuilder<cSTR_NamePipeMessage> _0024Builder;

		internal string _0024VB_0024Local_PipeName;

		internal string _0024VB_0024Local_xQuery;

		internal cSTR_NamePipeMessage _0024VB_0024ResumableLocal_xobject_00240;

		internal NamedPipeClientStream _0024VB_0024ResumableLocal_pipeClient_00241;

		internal Exception _0024VB_0024ResumableLocal_ex_00242;

		internal StreamReader _0024VB_0024ResumableLocal_reader_00243;

		internal string _0024VB_0024ResumableLocal_data_00244;

		internal TaskAwaiter _0024A0;

		internal TaskAwaiter<string> _0024A1;

		private static VB_0024StateMachine_13_NamePipe_CallPipe kZ6cMP6opmEAyRBucv92;

		public VB_0024StateMachine_13_NamePipe_CallPipe()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		[CompilerGenerated]
		internal void MoveNext()
		{
			int num = _0024State;
			cSTR_NamePipeMessage result;
			try
			{
				if ((uint)(num - -4) > 1u && (uint)num > 2u)
				{
					_0024VB_0024ResumableLocal_xobject_00240 = new cSTR_NamePipeMessage();
					SYS_NamePipes_Query = _0024VB_0024Local_xQuery;
					if (Operators.CompareString(_0024VB_0024Local_PipeName, "", TextCompare: false) == 0)
					{
						_0024VB_0024Local_PipeName = SYS_NamePipes_PipeName;
					}
					_0024VB_0024ResumableLocal_pipeClient_00241 = new NamedPipeClientStream(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(4456), _0024VB_0024Local_PipeName, PipeDirection.In);
				}
				try
				{
					switch (num)
					{
					default:
						try
						{
							if (num == -3)
							{
								num = -1;
								_0024State = -1;
								return;
							}
							TaskAwaiter awaiter;
							if (num != 0)
							{
								awaiter = _0024VB_0024ResumableLocal_pipeClient_00241.ConnectAsync(SYS_NamePipes_TimeOut).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									num = 0;
									_0024State = 0;
									_0024A0 = awaiter;
									ref AsyncTaskMethodBuilder<cSTR_NamePipeMessage> reference = ref _0024Builder;
									VB_0024StateMachine_13_NamePipe_CallPipe stateMachine = this;
									reference.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
									return;
								}
							}
							else
							{
								num = -1;
								_0024State = -1;
								awaiter = _0024A0;
								_0024A0 = default;
							}
							awaiter.GetResult();
							awaiter = default;
						}
						catch (Exception ex)
						{
							ProjectData.SetProjectError(ex);
							Exception ex2 = ex;
							_0024VB_0024ResumableLocal_ex_00242 = ex2;
							_0024VB_0024ResumableLocal_xobject_00240.status = false;
							result = _0024VB_0024ResumableLocal_xobject_00240;
							ProjectData.ClearProjectError();
							goto end_IL_0069;
						}
						_0024VB_0024ResumableLocal_reader_00243 = new StreamReader(_0024VB_0024ResumableLocal_pipeClient_00241, Encoding.UTF8);
						break;
					case -4:
					case 1:
					case 2:
						break;
					}
					try
					{
						if (num != -4)
						{
							string result2;
							TaskAwaiter<string> awaiter2;
							if (num != 1)
							{
								if (num == 2)
								{
									num = -1;
									_0024State = -1;
									TaskAwaiter<string> taskAwaiter = _0024A1;
									_0024A1 = default;
									result2 = taskAwaiter.GetResult();
									taskAwaiter = default;
									_0024VB_0024ResumableLocal_data_00244 = result2;
									goto IL_0233;
								}
								awaiter2 = _0024VB_0024ResumableLocal_reader_00243.ReadLineAsync().GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = 1;
									_0024State = 1;
									_0024A1 = awaiter2;
									ref AsyncTaskMethodBuilder<cSTR_NamePipeMessage> reference2 = ref _0024Builder;
									VB_0024StateMachine_13_NamePipe_CallPipe stateMachine = this;
									reference2.AwaitUnsafeOnCompleted(ref awaiter2, ref stateMachine);
									return;
								}
							}
							else
							{
								num = -1;
								_0024State = -1;
								awaiter2 = _0024A1;
								_0024A1 = default;
							}
							result2 = awaiter2.GetResult();
							awaiter2 = default;
							_0024VB_0024ResumableLocal_data_00244 = result2;
							goto IL_0233;
						}
						num = -1;
						_0024State = -1;
						return;
						IL_0233:
						if (string.IsNullOrEmpty(_0024VB_0024ResumableLocal_data_00244))
						{
							goto end_IL_0166;
						}
						_0024VB_0024ResumableLocal_xobject_00240.status = true;
						_0024VB_0024ResumableLocal_xobject_00240.message = _0024VB_0024ResumableLocal_data_00244;
						result = _0024VB_0024ResumableLocal_xobject_00240;
						goto end_IL_0069;
						end_IL_0166:;
					}
					finally
					{
						if (num < 0 && _0024VB_0024ResumableLocal_reader_00243 != null)
						{
							((IDisposable)_0024VB_0024ResumableLocal_reader_00243).Dispose();
						}
					}
					goto IL_02ac;
					end_IL_0069:;
				}
				finally
				{
					if (num < 0 && _0024VB_0024ResumableLocal_pipeClient_00241 != null)
					{
						((IDisposable)_0024VB_0024ResumableLocal_pipeClient_00241).Dispose();
					}
				}
				goto end_IL_0008;
				IL_02ac:
				result = _0024VB_0024ResumableLocal_xobject_00240;
				end_IL_0008:;
			}
			catch (Exception ex3)
			{
				ProjectData.SetProjectError(ex3);
				Exception exception = ex3;
				_0024State = -2;
				_0024Builder.SetException(exception);
				ProjectData.ClearProjectError();
				return;
			}
			num = -2;
			_0024State = -2;
			_0024Builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerNonUserCode]
		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		static VB_0024StateMachine_13_NamePipe_CallPipe()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool fPnXX86oIvb38sLLX2oC()
		{
			return kZ6cMP6opmEAyRBucv92 == null;
		}

		internal static VB_0024StateMachine_13_NamePipe_CallPipe STysQc6osxRbmwBAcK9J()
		{
			return kZ6cMP6opmEAyRBucv92;
		}
	}

	[CompilerGenerated]
	private sealed class VB_0024StateMachine_14_NamePipe_StartNamedPipeServer_Query : IAsyncStateMachine
	{
		public int _0024State;

		public AsyncVoidMethodBuilder _0024Builder;

		internal string _0024VB_0024Local_PipeName;

		internal string _0024VB_0024ResumableLocal_PipeName_for_Query_00240;

		internal NamedPipeServerStream _0024VB_0024ResumableLocal_pipeServer_00241;

		internal StreamWriter _0024VB_0024ResumableLocal_writer_00242;

		internal Exception _0024VB_0024ResumableLocal_ex_00243;

		internal Exception _0024VB_0024ResumableLocal_ex_00244;

		internal TaskAwaiter _0024A0;

		internal static VB_0024StateMachine_14_NamePipe_StartNamedPipeServer_Query V1L9uK6odT3wMdM8muPY;

		public VB_0024StateMachine_14_NamePipe_StartNamedPipeServer_Query()
		{
			LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
			v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
			// Constructor call supplied by C#.

		}

		[CompilerGenerated]
		internal void MoveNext()
		{
			int num = _0024State;
			try
			{
				if ((uint)(num - -4) <= 1u || (uint)num <= 1u)
				{
					goto IL_0057;
				}
				if (Operators.CompareString(_0024VB_0024Local_PipeName, "", TextCompare: false) != 0)
				{
					SYS_NamePipes_PipeName = _0024VB_0024Local_PipeName;
				}
				_0024VB_0024ResumableLocal_PipeName_for_Query_00240 = Get_NamePipes_PipeName_for_Query();
				if (!SYS_NamePiles_ExistServer.Contains(_0024VB_0024ResumableLocal_PipeName_for_Query_00240))
				{
					goto IL_0057;
				}
				goto end_IL_0008;
				IL_0057:
				try
				{
					if ((uint)(num - -4) > 1u && (uint)num > 1u)
					{
						goto IL_0228;
					}
					goto IL_006f;
					IL_006f:
					try
					{
						TaskAwaiter awaiter;
						switch (num)
						{
						case -3:
							num = -1;
							_0024State = -1;
							return;
						default:
							awaiter = _0024VB_0024ResumableLocal_pipeServer_00241.WaitForConnectionAsync().GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = 0;
								_0024State = 0;
								_0024A0 = awaiter;
								ref AsyncVoidMethodBuilder reference = ref _0024Builder;
								VB_0024StateMachine_14_NamePipe_StartNamedPipeServer_Query stateMachine = this;
								reference.AwaitUnsafeOnCompleted(ref awaiter, ref stateMachine);
								return;
							}
							goto IL_0104;
						case 0:
							num = -1;
							_0024State = -1;
							awaiter = _0024A0;
							_0024A0 = default;
							goto IL_0104;
						case -4:
						case 1:
							break;
							IL_0104:
							awaiter.GetResult();
							awaiter = default;
							_0024VB_0024ResumableLocal_writer_00242 = new StreamWriter(_0024VB_0024ResumableLocal_pipeServer_00241, Encoding.UTF8);
							break;
						}
						try
						{
							if (num == -4)
							{
								num = -1;
								_0024State = -1;
								return;
							}
							TaskAwaiter awaiter2;
							if (num != 1)
							{
								_0024VB_0024ResumableLocal_writer_00242.AutoFlush = true;
								awaiter2 = _0024VB_0024ResumableLocal_writer_00242.WriteLineAsync(SYS_NamePipes_Query).GetAwaiter();
								if (!awaiter2.IsCompleted)
								{
									num = 1;
									_0024State = 1;
									_0024A0 = awaiter2;
									ref AsyncVoidMethodBuilder reference2 = ref _0024Builder;
									VB_0024StateMachine_14_NamePipe_StartNamedPipeServer_Query stateMachine = this;
									reference2.AwaitUnsafeOnCompleted(ref awaiter2, ref stateMachine);
									return;
								}
							}
							else
							{
								num = -1;
								_0024State = -1;
								awaiter2 = _0024A0;
								_0024A0 = default;
							}
							awaiter2.GetResult();
							awaiter2 = default;
						}
						finally
						{
							if (num < 0 && _0024VB_0024ResumableLocal_writer_00242 != null)
							{
								((IDisposable)_0024VB_0024ResumableLocal_writer_00242).Dispose();
							}
						}
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						_0024VB_0024ResumableLocal_ex_00243 = ex2;
						ProjectData.ClearProjectError();
					}
					finally
					{
						if (num < 0)
						{
							if (_0024VB_0024ResumableLocal_pipeServer_00241.IsConnected)
							{
								_0024VB_0024ResumableLocal_pipeServer_00241.Disconnect();
							}
							_0024VB_0024ResumableLocal_pipeServer_00241.Close();
						}
					}
					goto IL_0228;
					IL_0228:
					SYS_NamePiles_ExistServer.Add(_0024VB_0024ResumableLocal_PipeName_for_Query_00240);
					_0024VB_0024ResumableLocal_pipeServer_00241 = new NamedPipeServerStream(_0024VB_0024ResumableLocal_PipeName_for_Query_00240, PipeDirection.Out, 1, PipeTransmissionMode.Message, PipeOptions.Asynchronous);
					goto IL_006f;
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					_0024VB_0024ResumableLocal_ex_00244 = ex4;
					clsFunc.MsgBox_Thong_bao(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(31448));
					ProjectData.ClearProjectError();
				}
				end_IL_0008:;
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception exception = ex5;
				_0024State = -2;
				_0024Builder.SetException(exception);
				ProjectData.ClearProjectError();
				return;
			}
			num = -2;
			_0024State = -2;
			_0024Builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerNonUserCode]
		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		static VB_0024StateMachine_14_NamePipe_StartNamedPipeServer_Query()
		{
			LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		}

		internal static bool xWIIik6oxWTMhWH6W4Mq()
		{
			return V1L9uK6odT3wMdM8muPY == null;
		}

		internal static VB_0024StateMachine_14_NamePipe_StartNamedPipeServer_Query l6dWFX6obTOgN2QPj1iF()
		{
			return V1L9uK6odT3wMdM8muPY;
		}
	}

	public static int SYS_NamePipes_TimeOut;

	public static string SYS_NamePipes_Query;

	public static string SYS_NamePipes_PipeName;

	public static ArrayList SYS_NamePiles_ExistServer;

	public const string SYS_TEXT_NamePipes_PipeName_KCSInside_LisenceService = "KCS_Inside_LisenceService";

	public const string SYS_TEXT_NamePipes_PipeName_WDL_EtabsGEN = "KCS_WDL_EtabsGEN";

	public const string SYS_TEXT_NamePipes_PipeName_TMT_EtabsGEN = "KCS_TMT_EtabsGEN";

	public const int SYS_ID_NamePipes_ActionID_101_SoftCounter = 101;

	public const int SYS_ID_NamePipes_ActionID_111_CheckLisenceApiToken = 111;

	private static clsFunc_NamePipes L1jU7n69qTc7YDOYVxL5;

	static clsFunc_NamePipes()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		SYS_NamePipes_TimeOut = 3000;
		SYS_NamePiles_ExistServer = new ArrayList();
	}

	public clsFunc_NamePipes()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public static string Get_NamePipes_PipeName_for_Query()
	{
		return SYS_NamePipes_PipeName + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23398);
	}

	[DebuggerStepThrough]
	[AsyncStateMachine(typeof(VB_0024StateMachine_13_NamePipe_CallPipe))]
	public static Task<cSTR_NamePipeMessage> NamePipe_CallPipe(string PipeName = "", string xQuery = "")
	{
		VB_0024StateMachine_13_NamePipe_CallPipe stateMachine = new VB_0024StateMachine_13_NamePipe_CallPipe();
		stateMachine._0024VB_0024Local_PipeName = PipeName;
		stateMachine._0024VB_0024Local_xQuery = xQuery;
		stateMachine._0024State = -1;
		stateMachine._0024Builder = AsyncTaskMethodBuilder<cSTR_NamePipeMessage>.Create();
		stateMachine._0024Builder.Start(ref stateMachine);
		return stateMachine._0024Builder.Task;
	}

	[DebuggerStepThrough]
	[AsyncStateMachine(typeof(VB_0024StateMachine_14_NamePipe_StartNamedPipeServer_Query))]
	public static void NamePipe_StartNamedPipeServer_Query(string PipeName = "")
	{
		VB_0024StateMachine_14_NamePipe_StartNamedPipeServer_Query stateMachine = new VB_0024StateMachine_14_NamePipe_StartNamedPipeServer_Query();
		stateMachine._0024VB_0024Local_PipeName = PipeName;
		stateMachine._0024State = -1;
		stateMachine._0024Builder = AsyncVoidMethodBuilder.Create();
		stateMachine._0024Builder.Start(ref stateMachine);
	}

	public async void NamePipe_StartNamedPipeServer(string PipeName = "")
	{
		if (Operators.CompareString(PipeName, "", TextCompare: false) != 0)
		{
			SYS_NamePipes_PipeName = PipeName;
		}
		while (true)
		{
			NamedPipeServerStream namedPipeServerStream = new NamedPipeServerStream(SYS_NamePipes_PipeName, PipeDirection.Out, 1, PipeTransmissionMode.Message, PipeOptions.Asynchronous);
			try
			{
				await namedPipeServerStream.WaitForConnectionAsync();
				using StreamWriter streamWriter = new StreamWriter(namedPipeServerStream, Encoding.UTF8);
				streamWriter.AutoFlush = true;
				string namePipes_PipeName_for_Query = Get_NamePipes_PipeName_for_Query();
				string value = generatedMethod_0546((await NamePipe_CallPipe(namePipes_PipeName_for_Query)).message);
				await streamWriter.WriteLineAsync(value);
			}
			catch (Exception projectError)
			{
				ProjectData.SetProjectError(projectError);
				ProjectData.ClearProjectError();
			}
			finally
			{
				if (namedPipeServerStream.IsConnected)
				{
					namedPipeServerStream.Disconnect();
				}
				namedPipeServerStream.Close();
			}
		}
	}

	private string generatedMethod_0546(string P_0)
	{
		return LetBIuqOruLeKeHSpX0.MWUqsW1pSe(23420);
	}

	internal static bool PNNWVU69o17YfZcBJP83()
	{
		return L1jU7n69qTc7YDOYVxL5 == null;
	}

	internal static clsFunc_NamePipes RtiHk469fMM9KDoUN1AT()
	{
		return L1jU7n69qTc7YDOYVxL5;
	}
}
