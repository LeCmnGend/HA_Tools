using System;
using System.Collections.Generic;
using System.Linq;
using CYJNnyMJ6nK08TNYbtw;
using Microsoft.VisualBasic.CompilerServices;
using b3vSW1gwF4lElEDwdse;
using kcs_common;
using kcs_project_manager;

namespace rPMJH5sDbvGuO94AGZy;

[StandardModule]
internal sealed class hSe58ZsEnpEA2NYeDPw
{
	public struct kNb9wBMe2jHq2Wc5CLr
	{
		public string PM_WorkingFolder;

		public string PM_LastProjectTemplete;

		public string PM_LastProjectGroup;

		public bool PM_NewProject_NameIsSlug;

		public bool PM_NewProject_NameWithDate;

		private static object o4WAH5wX0rsEhcpO2oAD;

		public void OQpMMXPlsV()
		{
			int num = 3;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					int num3 = num2;
					while (true)
					{
						switch (num3)
						{
						default:
							if (num2 != 11)
							{
								if (num2 == 992)
								{
									goto end_IL_0014;
								}
								goto case 3;
							}
							PM_LastProjectGroup = "";
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4688d12b6f1048e7b99dfc9799da527e == 0)
							{
								num3 = 1;
							}
							continue;
						case 1:
							PM_NewProject_NameIsSlug = true;
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b4a49aa117dc499cbed913281c1184cb != 0)
							{
								num3 = 1;
							}
							continue;
						case 4:
							return;
						case 0:
							PM_NewProject_NameWithDate = true;
							num3 = 4;
							continue;
						case 3:
							PM_WorkingFolder = "";
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 != 0)
							{
								num3 = 9;
							}
							continue;
						case 2:
							break;
						}
						goto end_IL_0010;
						continue;
						end_IL_0014:
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				PM_LastProjectTemplete = "";
				num = 11;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
				{
					num = 9;
				}
			}
		}

		public bool lEMMvYuUYr(string P_0)
		{
			int num = 13;
			checked
			{
				int num4 = default;
				bool result = default;
				int num5 = default;
				bool flag = default;
				string[] array2 = default;
				bool flag2 = default;
				string[] array = default;
				while (true)
				{
					int num2 = num;
					while (true)
					{
						int num3 = num2;
						while (true)
						{
							switch (num3)
							{
							default:
								if (num2 != 25)
								{
									if (num2 == 1006)
									{
										goto end_IL_0014;
									}
									goto case 3;
								}
								goto case 1;
							case 15:
								num4 = 0;
								num = 18;
								break;
							case 11:
								result = false;
								num3 = 4;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
								{
									num3 = 22;
								}
								continue;
							case 5:
							case 18:
								if (num4 <= num5)
								{
									num3 = 14;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
									{
										num3 = 21;
									}
									continue;
								}
								goto case 10;
							case 7:
								if (!flag)
								{
									num3 = 6;
									continue;
								}
								goto case 11;
							case 3:
								num5 = array2.Count() - 1;
								num3 = 15;
								continue;
							case 16:
								flag2 = array.Count() < array2.Count();
								num = 8;
								break;
							case 2:
							case 6:
								num4++;
								num3 = 5;
								continue;
							case 8:
								if (flag2)
								{
									num3 = 0;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
									{
										num3 = 8;
									}
									continue;
								}
								goto case 3;
							case 10:
								result = true;
								num = 25;
								break;
							case 13:
								array2 = h0RvJPTTJLnFXKx9UAfK.DwUTAOlWLtI(PM_WorkingFolder, new char[1] { '\\' }, h0RvJPTTJLnFXKx9UAfK.DvQTTFQetyu);
								num3 = 12;
								continue;
							case 1:
							case 4:
							case 17:
								return result;
							case 0:
								result = false;
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
								{
									num3 = 18;
								}
								continue;
							case 9:
							case 14:
								flag = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(LuAUjPTujyPCIkHd3CuM.DwUTAOlWLtI(array2[num4], LuAUjPTujyPCIkHd3CuM.B2CTu5lWchi), LuAUjPTujyPCIkHd3CuM.DwUTAOlWLtI(array[num4], LuAUjPTujyPCIkHd3CuM.B2CTu5lWchi), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
								num3 = 13;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_538de49ea47e4a51a6998fa9434fb7da != 0)
								{
									num3 = 7;
								}
								continue;
							case 12:
								array = h0RvJPTTJLnFXKx9UAfK.DwUTAOlWLtI(P_0, new char[1] { '\\' }, h0RvJPTTJLnFXKx9UAfK.DvQTTFQetyu);
								num3 = 16;
								continue;
							}
							goto end_IL_0010;
							continue;
							end_IL_0014:
							break;
						}
						continue;
						end_IL_0010:
						break;
					}
				}
			}
		}

		public void GIiMghCLSS()
		{
			int num = 18;
			bool flag6 = default;
			kcs_project_manager.Helper_File.KCS_File_Object kCS_File_Object = default;
			bool flag5 = default;
			bool flag3 = default;
			bool flag4 = default;
			int num5 = default;
			int num8 = default;
			bool flag2 = default;
			bool flag = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					int num3 = num2;
					while (true)
					{
						switch (num3)
						{
						default:
							if (num2 != 30)
							{
								if (num2 == 1011)
								{
									goto end_IL_0014;
								}
								goto case 20;
							}
							goto case 6;
						case 1:
							if (flag6)
							{
								num3 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 == 0)
								{
									num3 = 15;
								}
								continue;
							}
							goto case 19;
						case 17:
							flag6 = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(SYS_File_Program_Config, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
							num3 = 1;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
							{
								num3 = 9;
							}
							continue;
						case 16:
							PM_LastProjectGroup = "";
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
							{
								num3 = 13;
							}
							continue;
						case 23:
							kCS_File_Object.Load();
							num3 = 10;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c != 0)
							{
								num3 = 22;
							}
							continue;
						case 22:
							if (!flag5)
							{
								num3 = 6;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_b8609f61831d402f97d55b937402e060 == 0)
								{
									num3 = 14;
								}
								continue;
							}
							goto case 3;
						case 15:
							Hy6sRKArJA();
							num3 = 13;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
							{
								num3 = 3;
							}
							continue;
						case 9:
							if (flag3)
							{
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 == 0)
								{
									num3 = 16;
								}
								continue;
							}
							return;
						case 4:
							flag5 = !FjpAFLT5HbcLWZ6lJ8wW.DwUTAOlWLtI(PM_WorkingFolder, FjpAFLT5HbcLWZ6lJ8wW.vA1T5Ni9uep);
							num3 = 22;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_67d004ec0d4744ca8918fbd2ae595513 == 0)
							{
								num3 = 10;
							}
							continue;
						case 3:
							PM_WorkingFolder = "";
							num = 30;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
							{
								num = 3;
							}
							break;
						case 20:
							if (flag4)
							{
								num3 = 4;
								continue;
							}
							goto case 2;
						case 19:
							kCS_File_Object = new kcs_project_manager.Helper_File.KCS_File_Object(SYS_File_Program_Config);
							num = 23;
							break;
						case 11:
							try
							{
								kNb9wBMe2jHq2Wc5CLr kNb9wBMe2jHq2Wc5CLr2 = clsFunc_JSON.JSON_Convert_StringToClass<kNb9wBMe2jHq2Wc5CLr>(kCS_File_Object.Get_First());
								int num4 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df == 0)
								{
									num4 = 3;
								}
								while (true)
								{
									switch (num4)
									{
									default:
										if (num5 != 12)
										{
											if (num5 == 992)
											{
												goto IL_027d;
											}
											goto case 1;
										}
										goto end_IL_0281;
									case 1:
										PM_NewProject_NameIsSlug = kNb9wBMe2jHq2Wc5CLr2.PM_NewProject_NameIsSlug;
										num4 = 4;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d06cc2d2891f4ee59886def7ea0352cc == 0)
										{
											num4 = 9;
										}
										break;
									case 4:
									{
										PM_NewProject_NameWithDate = kNb9wBMe2jHq2Wc5CLr2.PM_NewProject_NameWithDate;
										int num6 = 12;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5bc7c95051b64af39d1d24724088cfc0 != 0)
										{
											num6 = 3;
										}
										num5 = num6;
										goto IL_027d;
									}
									case 0:
										PM_LastProjectTemplete = kNb9wBMe2jHq2Wc5CLr2.PM_LastProjectTemplete;
										num4 = 2;
										break;
									case 2:
										PM_LastProjectGroup = kNb9wBMe2jHq2Wc5CLr2.PM_LastProjectGroup;
										num4 = 0;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aa8f592bdeed4b6dae887e54238fed6a == 0)
										{
											num4 = 1;
										}
										break;
									case 3:
										{
											PM_WorkingFolder = kNb9wBMe2jHq2Wc5CLr2.PM_WorkingFolder;
											num4 = 11;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 != 0)
											{
												num4 = 0;
											}
											break;
										}
										IL_027d:
										num4 = num5;
										break;
									}
									continue;
									end_IL_0281:
									break;
								}
							}
							catch (Exception ex)
							{
								Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
								Exception ex2 = ex;
								int num7 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51a08cf5c7d942db802b3e9457aacae3 != 0)
								{
									num7 = 8;
								}
								while (true)
								{
									switch (num7)
									{
									default:
										if (num8 == 990)
										{
											num7 = num8;
											continue;
										}
										goto case 0;
									case 0:
										OQpMMXPlsV();
										num7 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_596ed5500a204718afc678b65ab233df != 0)
										{
											num7 = 3;
										}
										continue;
									case 1:
										OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
										num7 = 2;
										continue;
									case 2:
										break;
									}
									break;
								}
							}
							goto case 8;
						case 7:
							if (flag2)
							{
								num3 = 21;
								continue;
							}
							goto case 5;
						case 12:
							if (flag)
							{
								num3 = 11;
								continue;
							}
							goto case 8;
						case 0:
							return;
						case 13:
							return;
						case 10:
							flag = kCS_File_Object.xlist.Count > 0;
							num = 12;
							break;
						case 21:
							PM_LastProjectTemplete = "";
							num3 = 5;
							continue;
						case 5:
							flag3 = PM_LastProjectGroup == null;
							num3 = 9;
							continue;
						case 8:
							flag4 = PM_WorkingFolder != null;
							num3 = 20;
							continue;
						case 2:
							PM_WorkingFolder = "";
							num3 = 4;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8f1a41c0864d4a709ce192f7110298de != 0)
							{
								num3 = 14;
							}
							continue;
						case 18:
							OQpMMXPlsV();
							num3 = 17;
							continue;
						case 6:
						case 14:
							flag2 = PM_LastProjectTemplete == null;
							num = 7;
							break;
						}
						goto end_IL_0010;
						continue;
						end_IL_0014:
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
			}
		}

		public void Save()
		{
			int num = 1;
			kcs_project_manager.Helper_File.KCS_File_Object kCS_File_Object = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					int num3 = num2;
					while (true)
					{
						switch (num3)
						{
						case 1:
							kCS_File_Object = new kcs_project_manager.Helper_File.KCS_File_Object(SYS_File_Program_Config);
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c6a4a1f7520a457e9b2ec7057cb9fb2f == 0)
							{
								num3 = 8;
							}
							continue;
						case 0:
							goto end_IL_0010;
						case 2:
							return;
						}
						switch (num2)
						{
						case 990:
							break;
						default:
							return;
						case 9:
							kCS_File_Object.Save();
							num3 = 2;
							continue;
						}
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				kCS_File_Object.Add_Row(clsFunc_JSON.JSON_Convert_Class_to_String(this));
				num = 0;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_51ad0c2a7f044df6900a62534403fde0 == 0)
				{
					num = 9;
				}
			}
		}

		static kNb9wBMe2jHq2Wc5CLr()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool k8yjhgwXcvp1crBGcWOa()
		{
			return o4WAH5wX0rsEhcpO2oAD == null;
		}

		internal static object Atuwe4wXEgJLX9MRH0U4()
		{
			return o4WAH5wX0rsEhcpO2oAD;
		}
	}

	public struct TRth2ZMdNAZJ49XPwHg
	{
		public List<string> FileSearch_Folders;

		public string PM_WorkingFolder;

		public string PM_LastProjectTemplete;

		public string PM_LastProjectGroup;

		public bool PM_NewProject_NameIsSlug;

		public bool PM_NewProject_NameWithDate;

		internal static object GTN5sAwXDiiPi8wRMI0L;

		public void TFeM8Br7HX()
		{
			int num = 1;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					int num3 = num2;
					while (true)
					{
						switch (num3)
						{
						default:
							if (num2 != 12)
							{
								if (num2 == 993)
								{
									goto end_IL_0014;
								}
								goto case 0;
							}
							PM_NewProject_NameIsSlug = true;
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
							{
								num3 = 12;
							}
							continue;
						case 2:
							PM_NewProject_NameWithDate = true;
							num3 = 4;
							continue;
						case 3:
							break;
						case 1:
							FileSearch_Folders = new List<string> { DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x34F64515 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_aecfb509894f48f486cac5fb91304f70) };
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
							{
								num3 = 1;
							}
							continue;
						case 4:
							return;
						case 0:
							PM_WorkingFolder = "";
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf != 0)
							{
								num3 = 11;
							}
							continue;
						case 5:
							PM_LastProjectTemplete = "";
							num3 = 3;
							continue;
						}
						goto end_IL_0010;
						continue;
						end_IL_0014:
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				PM_LastProjectGroup = "";
				num = 12;
			}
		}

		public bool xZIMU42QNq(string P_0)
		{
			int num = 15;
			checked
			{
				bool result = default;
				int num5 = default;
				int num4 = default;
				bool flag = default;
				string[] array2 = default;
				string[] array = default;
				bool flag2 = default;
				while (true)
				{
					int num2 = num;
					while (true)
					{
						int num3 = num2;
						while (true)
						{
							switch (num3)
							{
							default:
								if (num2 != 24)
								{
									if (num2 == 1005)
									{
										goto end_IL_0014;
									}
									goto case 6;
								}
								result = false;
								num3 = 23;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
								{
									num3 = 6;
								}
								break;
							case 0:
							case 1:
								if (num5 > num4)
								{
									num3 = 10;
									break;
								}
								goto case 2;
							case 7:
								result = false;
								num3 = 9;
								break;
							case 6:
							case 9:
							case 13:
							case 17:
								return result;
							case 3:
								num5++;
								num3 = 22;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1842ba346697422384e0798548d7d7be == 0)
								{
									num3 = 0;
								}
								break;
							case 5:
								flag = array2.Count() < array.Count();
								num3 = 11;
								break;
							case 10:
								result = true;
								num3 = 17;
								break;
							case 14:
								array2 = h0RvJPTTJLnFXKx9UAfK.DwUTAOlWLtI(P_0, new char[1] { '\\' }, h0RvJPTTJLnFXKx9UAfK.DvQTTFQetyu);
								num3 = 5;
								break;
							case 4:
								num5 = 0;
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_57203ca04b0246d18ff8d250e537cf0f == 0)
								{
									num3 = 20;
								}
								break;
							case 16:
								if (flag2)
								{
									goto end_IL_0010;
								}
								goto case 3;
							case 11:
								if (!flag)
								{
									num3 = 23;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_59995789bf7d4754be82ad45626eadf4 == 0)
									{
										num3 = 12;
									}
									break;
								}
								goto case 7;
							case 8:
							case 12:
								num4 = array.Count() - 1;
								num3 = 4;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_74f928c0a26c40109c6ee29b99052cd7 != 0)
								{
									num3 = 19;
								}
								break;
							case 2:
								flag2 = P7pj4JTwpTbqjNIkBbLN.DwUTAOlWLtI(LuAUjPTujyPCIkHd3CuM.DwUTAOlWLtI(array[num5], LuAUjPTujyPCIkHd3CuM.B2CTu5lWchi), LuAUjPTujyPCIkHd3CuM.DwUTAOlWLtI(array2[num5], LuAUjPTujyPCIkHd3CuM.B2CTu5lWchi), false, P7pj4JTwpTbqjNIkBbLN.rm3TwVlSeu3) != 0;
								num3 = 16;
								break;
							case 15:
								array = h0RvJPTTJLnFXKx9UAfK.DwUTAOlWLtI(PM_WorkingFolder, new char[1] { '\\' }, h0RvJPTTJLnFXKx9UAfK.DvQTTFQetyu);
								num3 = 14;
								break;
							}
							continue;
							end_IL_0014:
							break;
						}
						continue;
						end_IL_0010:
						break;
					}
					num = 24;
				}
			}
		}

		public void smRMLvJuxK()
		{
			int num = 17;
			bool flag2 = default;
			bool flag8 = default;
			kcs_project_manager.Helper_File.KCS_File_Object kCS_File_Object = default;
			int num10 = default;
			int num12 = default;
			bool flag = default;
			bool flag7 = default;
			bool flag5 = default;
			bool flag6 = default;
			List<string>.Enumerator enumerator = default;
			bool flag3 = default;
			string current = default;
			bool flag4 = default;
			int num8 = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					int num3 = num2;
					while (true)
					{
						switch (num3)
						{
						default:
							if (num2 != 34)
							{
								if (num2 == 1015)
								{
									goto end_IL_0014;
								}
								goto case 18;
							}
							return;
						case 13:
							return;
						case 17:
							TFeM8Br7HX();
							num3 = 16;
							continue;
						case 8:
							flag2 = !FjpAFLT5HbcLWZ6lJ8wW.DwUTAOlWLtI(PM_WorkingFolder, FjpAFLT5HbcLWZ6lJ8wW.vA1T5Ni9uep);
							num3 = 10;
							continue;
						case 20:
							if (flag8)
							{
								num = 6;
								break;
							}
							goto case 9;
						case 16:
							kCS_File_Object = new kcs_project_manager.Helper_File.KCS_File_Object(SYS_File_Program_Config_Assistant);
							num3 = 12;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f83cdafed90943f5912ec502501280ea == 0)
							{
								num3 = 15;
							}
							continue;
						case 1:
							try
							{
								TRth2ZMdNAZJ49XPwHg tRth2ZMdNAZJ49XPwHg = clsFunc_JSON.JSON_Convert_StringToClass<TRth2ZMdNAZJ49XPwHg>(kCS_File_Object.Get_First());
								int num9 = 0;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_94b78f36c2574cb8b7a7cd0977580ce9 == 0)
								{
									num9 = 13;
								}
								while (true)
								{
									switch (num9)
									{
									default:
										if (num10 != 13)
										{
											if (num10 == 993)
											{
												goto IL_015a;
											}
											goto case 1;
										}
										PM_NewProject_NameIsSlug = tRth2ZMdNAZJ49XPwHg.PM_NewProject_NameIsSlug;
										num9 = 4;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763 != 0)
										{
											num9 = 3;
										}
										continue;
									case 2:
										PM_LastProjectTemplete = tRth2ZMdNAZJ49XPwHg.PM_LastProjectTemplete;
										num9 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4f2424493f6e4206b32a4acadba08638 == 0)
										{
											num9 = 7;
										}
										continue;
									case 1:
										PM_LastProjectGroup = tRth2ZMdNAZJ49XPwHg.PM_LastProjectGroup;
										num10 = 13;
										goto IL_015a;
									case 5:
										PM_WorkingFolder = tRth2ZMdNAZJ49XPwHg.PM_WorkingFolder;
										num9 = 2;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_84ff3e9fd8dc4792bc3fa07312b488bb == 0)
										{
											num9 = 11;
										}
										continue;
									case 0:
										FileSearch_Folders = tRth2ZMdNAZJ49XPwHg.FileSearch_Folders;
										num9 = 5;
										continue;
									case 3:
										PM_NewProject_NameWithDate = tRth2ZMdNAZJ49XPwHg.PM_NewProject_NameWithDate;
										num9 = 4;
										continue;
									case 4:
										break;
										IL_015a:
										num9 = num10;
										continue;
									}
									break;
								}
							}
							catch (Exception ex)
							{
								Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
								Exception ex2 = ex;
								int num11 = 2;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_062e20dfe1ff4ebb84e58cba9054973b == 0)
								{
									num11 = 1;
								}
								while (true)
								{
									switch (num11)
									{
									default:
										if (num12 == 990)
										{
											num11 = num12;
											continue;
										}
										break;
									case 0:
										OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
										num11 = 1;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e685ee044a049979ba6561634de94f0 == 0)
										{
											num11 = 1;
										}
										continue;
									case 2:
										break;
									case 1:
										goto end_IL_02a8;
									}
									TFeM8Br7HX();
									num11 = 5;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ee4be3c1adb0474dad7dd4140e8741be == 0)
									{
										num11 = 0;
									}
									continue;
									end_IL_02a8:
									break;
								}
							}
							goto case 27;
						case 2:
						case 3:
						case 26:
							flag = PM_LastProjectTemplete == null;
							num3 = 22;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_cf20d5e499664e5d99ce1b5b2830db8b == 0)
							{
								num3 = 0;
							}
							continue;
						case 23:
						case 24:
							flag7 = PM_LastProjectGroup == null;
							num3 = 15;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_2783ccef59444b54941dd24714cb30b6 != 0)
							{
								num3 = 16;
							}
							continue;
						case 9:
							FileSearch_Folders = new List<string>();
							num3 = 18;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef3370afc8ff468181614f42aa32c911 != 0)
							{
								num3 = 14;
							}
							continue;
						case 25:
							PM_WorkingFolder = "";
							num3 = 2;
							continue;
						case 5:
							if (!flag5)
							{
								num3 = 33;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_367d6d5c2ae8497eb7607750e9b08285 == 0)
								{
									num3 = 0;
								}
								continue;
							}
							goto case 8;
						case 15:
							if (!flag7)
							{
								num = 34;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_1cb84cac32534d1db5a48cbf8f4787d0 == 0)
								{
									num = 15;
								}
								break;
							}
							goto case 4;
						case 4:
							PM_LastProjectGroup = "";
							num = 13;
							break;
						case 27:
							flag8 = FileSearch_Folders != null;
							num3 = 20;
							continue;
						case 7:
							flag6 = kCS_File_Object.xlist.Count > 0;
							num3 = 18;
							continue;
						case 11:
						case 14:
							flag5 = PM_WorkingFolder != null;
							num3 = 5;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8c4edb7aed2e4df38051f82201d457d8 == 0)
							{
								num3 = 10;
							}
							continue;
						case 0:
						case 19:
							PM_WorkingFolder = "";
							num3 = 3;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_5017f7aac7614b629d191bc45157a7bb == 0)
							{
								num3 = 21;
							}
							continue;
						case 10:
							if (!flag2)
							{
								num3 = 26;
								continue;
							}
							goto case 25;
						case 21:
							PM_LastProjectTemplete = "";
							num3 = 23;
							continue;
						case 6:
							try
							{
								enumerator = FileSearch_Folders.ToList().GetEnumerator();
								int num4 = 5;
								while (true)
								{
									IL_0583:
									int num5 = num4;
									do
									{
										int num6 = num5;
										while (true)
										{
											switch (num6)
											{
											case 0:
												break;
											default:
												goto IL_05b0;
											case 1:
												if (!flag3)
												{
													num6 = 2;
													if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_c7184e91ea364f39967022feb66501cb == 0)
													{
														num6 = 0;
													}
													continue;
												}
												goto IL_0606;
											case 3:
												goto IL_0606;
											case 6:
												FileSearch_Folders.Remove(current);
												num6 = 2;
												continue;
											case 7:
												if (!flag4)
												{
													num6 = 4;
													continue;
												}
												goto case 6;
											case 2:
											case 4:
											case 5:
												flag3 = enumerator.MoveNext();
												num6 = 14;
												if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad != 0)
												{
													num6 = 1;
												}
												continue;
											}
											break;
										}
										break;
										IL_05b0:
										if (num5 == 15)
										{
											flag4 = !FjpAFLT5HbcLWZ6lJ8wW.DwUTAOlWLtI(current, FjpAFLT5HbcLWZ6lJ8wW.vA1T5Ni9uep);
											num4 = 7;
											goto IL_0583;
										}
										continue;
										IL_0606:
										current = enumerator.Current;
										num4 = 11;
										if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d7d2111a272d4155af80136a72bf7566 != 0)
										{
											num4 = 15;
										}
										goto IL_0583;
									}
									while (num5 == 995);
									break;
								}
							}
							finally
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								int num7 = 6;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_89c31cb777a24cae82d046707dcf89e2 == 0)
								{
									num7 = 0;
								}
								while (true)
								{
									switch (num7)
									{
									default:
										if (num8 == 988)
										{
											num7 = num8;
											continue;
										}
										break;
									case 0:
										break;
									}
									break;
								}
							}
							goto case 11;
						case 12:
							kCS_File_Object.Load();
							num3 = 7;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_79bba1c6773a49c29b999a6ff4043a2c == 0)
							{
								num3 = 13;
							}
							continue;
						case 22:
							if (!flag)
							{
								num3 = 15;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_ef231ceefdd54273ac4dd9b017dfca4a == 0)
								{
									num3 = 24;
								}
								continue;
							}
							goto case 21;
						case 18:
							if (flag6)
							{
								num3 = 1;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
								{
									num3 = 13;
								}
								continue;
							}
							goto case 27;
						}
						goto end_IL_0010;
						continue;
						end_IL_0014:
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
			}
		}

		public void Save()
		{
			int num = 1;
			kcs_project_manager.Helper_File.KCS_File_Object kCS_File_Object = default;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					int num3 = num2;
					while (true)
					{
						switch (num3)
						{
						default:
							if (num2 != 9)
							{
								if (num2 == 990)
								{
									goto end_IL_0014;
								}
								goto case 2;
							}
							kCS_File_Object.Add_Row(clsFunc_JSON.JSON_Convert_Class_to_String(this));
							num3 = 2;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_4e297b437c314a68b0e8febb223ec52f == 0)
							{
								num3 = 3;
							}
							continue;
						case 2:
							kCS_File_Object.Save();
							num3 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_abf0cac306784ef69e8a0d2c79eb6d27 == 0)
							{
								num3 = 9;
							}
							continue;
						case 0:
							return;
						case 1:
							break;
						}
						goto end_IL_0010;
						continue;
						end_IL_0014:
						break;
					}
					continue;
					end_IL_0010:
					break;
				}
				kCS_File_Object = new kcs_project_manager.Helper_File.KCS_File_Object(SYS_File_Program_Config);
				num = 9;
				if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_bc18210c2c5d431da5c16e2b8da89c15 == 0)
				{
					num = 5;
				}
			}
		}

		static TRth2ZMdNAZJ49XPwHg()
		{
			DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
		}

		internal static bool gfGBoEwXRcYoJJtHSfwC()
		{
			return GTN5sAwXDiiPi8wRMI0L == null;
		}

		internal static object BgtDA1wXYag6t7LIR140()
		{
			return GTN5sAwXDiiPi8wRMI0L;
		}
	}

	public static string SYS_Link_Help_PM;

	public static string SYS_File_Program_Config;

	public static string SYS_File_Program_Config_Assistant;

	public static kNb9wBMe2jHq2Wc5CLr SYS_Program_Config;

	internal static hSe58ZsEnpEA2NYeDPw CllI4pwUxCxg9X6w5Utr;

	static hSe58ZsEnpEA2NYeDPw()
	{
		int num = 2;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					default:
						if (num2 != 12)
						{
							if (num2 == 993)
							{
								goto end_IL_0014;
							}
							goto case 0;
						}
						return;
					case 3:
						SYS_File_Program_Config = kcs_project_manager.Helper_Func.Get_Config_Folder(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F69184 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x68D16F32 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_d719f9338a71498fa46641eddad9c763));
						num3 = 7;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_8e208f3d2a6149ce9e2e73afde468b54 != 0)
						{
							num3 = 0;
						}
						continue;
					case 0:
						SYS_File_Program_Config_Assistant = kcs_project_manager.Helper_Func.Get_Config_Folder(DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B4610E ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870), DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x78F6BAB2 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7b004ea250b54075be0264efad17f122));
						num = 12;
						break;
					case 2:
						DxbEHgMG8cqVmv7r6Hn.NGdv5FppBs();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_88f0c9fb3f7d43c4951d04e79feb90f7 == 0)
						{
							num3 = 1;
						}
						continue;
					case 5:
						SYS_Link_Help_PM = DxbEHgMG8cqVmv7r6Hn.XJfv7Mblqe(0x7B46090 ^ _003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_35a1a318bb4c4c30a63b3391e87a0870);
						num3 = 3;
						continue;
					case 1:
						DxbEHgMG8cqVmv7r6Hn.F3SvxE6CVe();
						num = 4;
						break;
					case 4:
						Ba4qY0gT2SiFbWohhln.WnYwJcaBspd();
						num = 5;
						break;
					}
					goto end_IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
		}
	}

	private static void Hy6sRKArJA()
	{
		int num = 6;
		kcs_project_manager.Helper_File.KCS_File_Object kCS_File_Object = default;
		int num8 = default;
		bool flag2 = default;
		bool flag = default;
		while (true)
		{
			int num2 = num;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					default:
						if (num2 != 15)
						{
							if (num2 == 996)
							{
								goto end_IL_0014;
							}
							goto case 1;
						}
						try
						{
							TRth2ZMdNAZJ49XPwHg tRth2ZMdNAZJ49XPwHg = clsFunc_JSON.JSON_Convert_StringToClass<TRth2ZMdNAZJ49XPwHg>(kCS_File_Object.Get_First());
							int num4 = 3;
							while (true)
							{
								int num5 = num4;
								while (true)
								{
									int num6 = num5;
									while (true)
									{
										switch (num6)
										{
										case 2:
											return;
										default:
											if (num5 != 12)
											{
												if (num5 == 992)
												{
													goto end_IL_0130;
												}
												goto case 3;
											}
											SYS_Program_Config.PM_NewProject_NameWithDate = tRth2ZMdNAZJ49XPwHg.PM_NewProject_NameWithDate;
											num6 = 2;
											continue;
										case 0:
											SYS_Program_Config.PM_LastProjectGroup = tRth2ZMdNAZJ49XPwHg.PM_LastProjectGroup;
											num6 = 8;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_f2642c65ab384e4ea39441855ca1c48c == 0)
											{
												num6 = 4;
											}
											continue;
										case 4:
											break;
										case 3:
											SYS_Program_Config.PM_WorkingFolder = tRth2ZMdNAZJ49XPwHg.PM_WorkingFolder;
											num6 = 1;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_a2c0929811d243f694e9165530c14290 == 0)
											{
												num6 = 0;
											}
											continue;
										case 1:
											SYS_Program_Config.PM_LastProjectTemplete = tRth2ZMdNAZJ49XPwHg.PM_LastProjectTemplete;
											num6 = 3;
											if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7936a9fe505c4c03981a11c6055acf2f == 0)
											{
												num6 = 0;
											}
											continue;
										}
										goto end_IL_012c;
										continue;
										end_IL_0130:
										break;
									}
									continue;
									end_IL_012c:
									break;
								}
								SYS_Program_Config.PM_NewProject_NameIsSlug = tRth2ZMdNAZJ49XPwHg.PM_NewProject_NameIsSlug;
								num4 = 8;
								if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_7a0f60767e8a47569e8635660db024cf == 0)
								{
									num4 = 12;
								}
							}
						}
						catch (Exception ex)
						{
							Bg4t3RTTf6g9qlWgXZps.DwUTAOlWLtI(ex, Bg4t3RTTf6g9qlWgXZps.cv2TTsPtW6g);
							Exception ex2 = ex;
							int num7 = 0;
							if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_71b23f174fb546b29a0ee4243cfa9fad == 0)
							{
								num7 = 4;
							}
							while (true)
							{
								switch (num7)
								{
								case 1:
									return;
								default:
									if (num8 != 989)
									{
										return;
									}
									num7 = num8;
									break;
								case 0:
									OFgUi1TTgGr7QhQUyZNf.DwUTAOlWLtI(OFgUi1TTgGr7QhQUyZNf.dKYTTdeVbvc);
									num7 = 1;
									if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_515b42dd35e542939f9909ec24cc9b04 != 0)
									{
										num7 = 2;
									}
									break;
								}
							}
						}
					case 0:
						return;
					case 7:
						return;
					case 8:
						kCS_File_Object.Load();
						num3 = 1;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_e40e5ab7b3f5447b83c762a2dccfd805 != 0)
						{
							num3 = 4;
						}
						continue;
					case 3:
					case 4:
						kCS_File_Object = new kcs_project_manager.Helper_File.KCS_File_Object(SYS_File_Program_Config_Assistant);
						num3 = 11;
						if (_003CModule_003E_007B58156833_002Df065_002D4a3e_002Db088_002D76dd2732e10a_007D.m_656bf93bcb544a65a72d3dd5d04df1d2.m_0ecd59a8a4734598ae70a919c129607c != 0)
						{
							num3 = 8;
						}
						continue;
					case 5:
						if (flag2)
						{
							return;
						}
						num3 = 3;
						continue;
					case 6:
						flag2 = !gopiwgTT6je2BsZFpJgR.DwUTAOlWLtI(SYS_File_Program_Config_Assistant, gopiwgTT6je2BsZFpJgR.SlpTTOGYflw);
						num = 5;
						break;
					case 1:
						flag = kCS_File_Object.xlist.Count > 0;
						num3 = 2;
						continue;
					case 2:
						if (!flag)
						{
							return;
						}
						num = 15;
						break;
					}
					goto end_IL_0010;
					continue;
					end_IL_0014:
					break;
				}
				continue;
				end_IL_0010:
				break;
			}
		}
	}

	internal static bool t9HDa5wU4mbeH5VBJYuP()
	{
		return CllI4pwUxCxg9X6w5Utr == null;
	}

	internal static hSe58ZsEnpEA2NYeDPw roQgEWwU751LHtAvKKCS()
	{
		return CllI4pwUxCxg9X6w5Utr;
	}
}
