using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SbudETorNaD1NcbNFmu;
using GeneratedNamespace_0024;
using TEgiIpq4XelSMI4I2c7;

namespace kcs_common;

public class clsFunc_Net
{
	public const string SYS_Message_Http_Error = "ERR_INTERNET_DISCONNECTED";

	private static clsFunc_Net OKrNAJ6edWyEJtRXGRMv;

	public clsFunc_Net()
	{
		LetBIuqOruLeKeHSpX0.E3nqpVor3Y();
		v79HsyoJ0cHiOkSOJLF.Duw7DkFfSeC();
		// Constructor call supplied by C#.

	}

	public static bool Check_Internet_Connection()
	{
		// License time probing is quarantined in archive/license-ipc-20261124.
		return false;
	}

	public static string Http_Post_Command(string link, ArrayList value_array)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (object item in value_array)
		{
			clsSYS_DATA_Tag.STR_DATA_TAG sTR_DATA_TAG = ((item != null) ? ((clsSYS_DATA_Tag.STR_DATA_TAG)item) : default(clsSYS_DATA_Tag.STR_DATA_TAG));
			dictionary.Add(sTR_DATA_TAG.data_tag, sTR_DATA_TAG.data_value);
		}
		FormUrlEncodedContent content = new FormUrlEncodedContent(dictionary);
		HttpClientHandler httpClientHandler = new HttpClientHandler();
		httpClientHandler.UseDefaultCredentials = true;
		ServicePointManager.Expect100Continue = true;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
		HttpClient httpClient = new HttpClient(httpClientHandler);
		string result3;
		try
		{
			HttpResponseMessage result = httpClient.PostAsync(new Uri(link), content).GetAwaiter().GetResult();
			if (result.IsSuccessStatusCode)
			{
				string result2 = result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				result3 = result2;
			}
			else
			{
				result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				result3 = "";
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result3 = "";
			ProjectData.ClearProjectError();
		}
		return result3;
	}

	public static string Http_Post_Command(string link, clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object value_array)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Value item in value_array.value_array)
		{
			dictionary.Add(item.data_tag, item.data_value);
		}
		FormUrlEncodedContent content = new FormUrlEncodedContent(dictionary);
		HttpClientHandler httpClientHandler = new HttpClientHandler();
		httpClientHandler.UseDefaultCredentials = true;
		ServicePointManager.Expect100Continue = true;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
		HttpClient httpClient = new HttpClient(httpClientHandler);
		string result2;
		try
		{
			HttpResponseMessage result = httpClient.PostAsync(new Uri(link), content).GetAwaiter().GetResult();
			if (!result.IsSuccessStatusCode)
			{
				result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				result2 = "";
			}
			else
			{
				string result3 = result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				result2 = result3;
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result2 = "";
			ProjectData.ClearProjectError();
		}
		return result2;
	}

	public static string Http_Post_Command(string link, clsKCS_DATA_Tag_v3.KCS_DATA_Tag_Object value_array)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		foreach (string key in value_array.Keys)
		{
			dictionary.Add(key, Conversions.ToString(value_array[key]));
		}
		FormUrlEncodedContent content = new FormUrlEncodedContent(dictionary);
		HttpClientHandler httpClientHandler = new HttpClientHandler();
		httpClientHandler.UseDefaultCredentials = true;
		ServicePointManager.Expect100Continue = true;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
		HttpClient httpClient = new HttpClient(httpClientHandler);
		string result2;
		try
		{
			HttpResponseMessage result = httpClient.PostAsync(new Uri(link), content).GetAwaiter().GetResult();
			if (!result.IsSuccessStatusCode)
			{
				result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				result2 = "";
			}
			else
			{
				string result3 = result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				result2 = result3;
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result2 = "";
			ProjectData.ClearProjectError();
		}
		return result2;
	}

	public static string Http_Upload_File(string link, string local_path, clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object value_array)
	{
		HttpClientHandler httpClientHandler = new HttpClientHandler();
		httpClientHandler.UseDefaultCredentials = true;
		ServicePointManager.Expect100Continue = true;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
		HttpClient httpClient = new HttpClient(httpClientHandler);
		MultipartFormDataContent multipartFormDataContent = new MultipartFormDataContent();
		StreamContent content = new StreamContent(File.OpenRead(local_path));
		string fileName = GeneratedType_0103.QMUBYR6mdQ(Path.GetFileName(local_path));
		multipartFormDataContent.Add(content, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25706), fileName);
		new Dictionary<string, string>();
		foreach (clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Value item in value_array.value_array)
		{
			multipartFormDataContent.Add(new StringContent(item.data_value), item.data_tag);
		}
		string result3;
		try
		{
			HttpResponseMessage result = httpClient.PostAsync(new Uri(link), multipartFormDataContent).GetAwaiter().GetResult();
			if (result.IsSuccessStatusCode)
			{
				string result2 = result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				result3 = result2;
			}
			else
			{
				result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				result3 = "";
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result3 = "";
			ProjectData.ClearProjectError();
		}
		return result3;
	}

	public static string Http_Upload_File(string link, string local_path, string api_token = "")
	{
		HttpClientHandler httpClientHandler = new HttpClientHandler();
		httpClientHandler.UseDefaultCredentials = true;
		ServicePointManager.Expect100Continue = true;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
		HttpClient httpClient = new HttpClient(httpClientHandler);
		MultipartFormDataContent multipartFormDataContent = new MultipartFormDataContent();
		StreamContent content = new StreamContent(File.OpenRead(local_path));
		string fileName = GeneratedType_0103.QMUBYR6mdQ(Path.GetFileName(local_path));
		multipartFormDataContent.Add(content, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25706), fileName);
		if (Operators.CompareString(api_token, "", TextCompare: false) != 0)
		{
			multipartFormDataContent.Add(new StringContent(api_token), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(20746));
		}
		string result3;
		try
		{
			HttpResponseMessage result = httpClient.PostAsync(new Uri(link), multipartFormDataContent).GetAwaiter().GetResult();
			if (result.IsSuccessStatusCode)
			{
				string result2 = result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				result3 = result2;
			}
			else
			{
				result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				result3 = "";
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result3 = "";
			ProjectData.ClearProjectError();
		}
		return result3;
	}

	public static bool Http_Download_File(string file_url, string local_path)
	{
		bool result2;
		try
		{
			using HttpClient httpClient = new HttpClient();
			byte[] result = httpClient.GetByteArrayAsync(file_url).Result;
			File.WriteAllBytes(local_path, result);
			result2 = true;
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result2 = false;
			ProjectData.ClearProjectError();
		}
		return result2;
	}

	public static string Http_Upload_Image_KCS(string filename, int user_id, string server_folder = "")
	{
		// The tokenized KCS image-upload path is quarantined with kZBWIxiFKJ.
		return "";
	}

	public static string Http_Get_Command(string link)
	{
		HttpClientHandler httpClientHandler = new HttpClientHandler();
		httpClientHandler.UseDefaultCredentials = true;
		ServicePointManager.Expect100Continue = true;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
		HttpClient httpClient = new HttpClient(httpClientHandler);
		string result3;
		try
		{
			HttpResponseMessage result = httpClient.GetAsync(new Uri(link)).GetAwaiter().GetResult();
			if (result.IsSuccessStatusCode)
			{
				string result2 = result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				result3 = result2;
			}
			else
			{
				result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				result3 = "";
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			ServicePointManager.ServerCertificateValidationCallback = [SpecialName] (object sender, X509Certificate cert, X509Chain chain, SslPolicyErrors sslPolicyErrors) => true;
			httpClient = new HttpClient(httpClientHandler);
			try
			{
				HttpResponseMessage result4 = httpClient.GetAsync(new Uri(link)).GetAwaiter().GetResult();
				if (result4.IsSuccessStatusCode)
				{
					string result5 = result4.Content.ReadAsStringAsync().GetAwaiter().GetResult();
					result3 = result5;
					ProjectData.ClearProjectError();
				}
				else
				{
					result4.Content.ReadAsStringAsync().GetAwaiter().GetResult();
					result3 = "";
					ProjectData.ClearProjectError();
				}
			}
			catch (Exception projectError2)
			{
				ProjectData.SetProjectError(projectError2);
				result3 = LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25748);
				ProjectData.ClearProjectError();
			}
		}
		return result3;
	}

	public static clsSYS_TYPE.STR_OpenAI_Result Http_OpenAI_SendRequest(string link, string apiKey, object query_object)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected Obj, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected Obj, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected Obj, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Expected Obj, but got Unknown
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Expected Obj, but got Unknown
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected Obj, but got Unknown
		string content = JsonConvert.SerializeObject(RuntimeHelpers.GetObjectValue(query_object), (Formatting)1);
		StringContent content2 = new StringContent(content, Encoding.UTF8, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25802));
		HttpClientHandler httpClientHandler = new HttpClientHandler();
		httpClientHandler.UseDefaultCredentials = true;
		HttpClient httpClient = new HttpClient(httpClientHandler);
		httpClient.DefaultRequestHeaders.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25838), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25868) + apiKey);
		clsSYS_TYPE.STR_OpenAI_Result result3;
		try
		{
			HttpResponseMessage result = httpClient.PostAsync(new Uri(link), content2).GetAwaiter().GetResult();
			if (result.IsSuccessStatusCode)
			{
				string result2 = result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				JObject val = JObject.Parse(result2);
				JValue val2 = (JValue)((JToken)val).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21960));
				clsSYS_TYPE.STR_OpenAI_Result sTR_OpenAI_Result = new clsSYS_TYPE.STR_OpenAI_Result
				{
					connection_status = true
				};
				if ((string)(JToken)(object)val2 == LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25886))
				{
					sTR_OpenAI_Result.status = true;
					JArray val3 = (JArray)((JToken)val).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22112));
					foreach (JObject item in val3)
					{
						JObject val4 = item;
						if (!((string)((JToken)val4).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22016)) == LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25908)))
						{
							continue;
						}
						JArray val5 = (JArray)((JToken)val4).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(21998));
						foreach (JObject item2 in val5)
						{
							JObject val6 = item2;
							if ((string)((JToken)val6).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22016)) == LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25926))
							{
								sTR_OpenAI_Result.msg = (string)((JToken)val6).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22028));
							}
						}
					}
					JObject val7 = (JObject)((JToken)val).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(22054));
					sTR_OpenAI_Result.input_tokens = (int)((JToken)val7).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25952));
					sTR_OpenAI_Result.output_tokens = (int)((JToken)val7).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25980));
				}
				result3 = sTR_OpenAI_Result;
			}
			else
			{
				string result4 = result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				result3 = new clsSYS_TYPE.STR_OpenAI_Result
				{
					connection_status = true,
					status = false,
					msg = result4
				};
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result3 = new clsSYS_TYPE.STR_OpenAI_Result
			{
				connection_status = false,
				msg = ex2.Message
			};
			ProjectData.ClearProjectError();
		}
		return result3;
	}

	public static string Http_OpenAI_SendRequest_org(string link, string apiKey, object query_object)
	{
		string content = JsonConvert.SerializeObject(RuntimeHelpers.GetObjectValue(query_object), (Formatting)1);
		StringContent content2 = new StringContent(content, Encoding.UTF8, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25802));
		HttpClientHandler httpClientHandler = new HttpClientHandler();
		httpClientHandler.UseDefaultCredentials = true;
		HttpClient httpClient = new HttpClient(httpClientHandler);
		httpClient.DefaultRequestHeaders.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25838), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25868) + apiKey);
		string result2;
		try
		{
			HttpResponseMessage result = httpClient.PostAsync(new Uri(link), content2).GetAwaiter().GetResult();
			if (!result.IsSuccessStatusCode)
			{
				result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				result2 = "";
			}
			else
			{
				string result3 = result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				result2 = result3;
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result2 = "";
			ProjectData.ClearProjectError();
		}
		return result2;
	}

	public static clsSYS_TYPE.STR_OpenAI_Result Http_OpenAI_UploadFile(string request_link, string apiKey, string local_path, string file_purpose = "assistants")
	{
		clsSYS_TYPE.STR_OpenAI_Result result2;
		try
		{
			HttpClientHandler httpClientHandler = new HttpClientHandler();
			httpClientHandler.UseDefaultCredentials = true;
			using HttpClient httpClient = new HttpClient(httpClientHandler);
			httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26010), apiKey);
			MultipartFormDataContent multipartFormDataContent = new MultipartFormDataContent();
			multipartFormDataContent.Add(new StringContent(file_purpose), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26026));
			ByteArrayContent byteArrayContent = new ByteArrayContent(File.ReadAllBytes(local_path));
			byteArrayContent.Headers.ContentType = MediaTypeHeaderValue.Parse(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26044));
			multipartFormDataContent.Add(byteArrayContent, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25706), Path.GetFileName(local_path));
			HttpResponseMessage result = httpClient.PostAsync(request_link, multipartFormDataContent).Result;
			if (result.IsSuccessStatusCode)
			{
				JObject val = JObject.Parse(result.Content.ReadAsStringAsync().Result);
				result2 = new clsSYS_TYPE.STR_OpenAI_Result
				{
					connection_status = true,
					status = true,
					msg = val[LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310)].ToString()
				};
			}
			else
			{
				string result3 = result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				result2 = new clsSYS_TYPE.STR_OpenAI_Result
				{
					status = false,
					msg = result3
				};
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			result2 = new clsSYS_TYPE.STR_OpenAI_Result
			{
				connection_status = false,
				msg = ex2.Message
			};
			ProjectData.ClearProjectError();
		}
		return result2;
	}

	public static string Http_OpenAI_Assistant_Post_Request(string link, string apiKey, object query_object)
	{
		HttpClientHandler httpClientHandler = new HttpClientHandler();
		httpClientHandler.UseDefaultCredentials = true;
		HttpClient httpClient = new HttpClient(httpClientHandler);
		httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26010), apiKey);
		httpClient.DefaultRequestHeaders.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26096), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26122));
		string result2;
		try
		{
			object result;
			if (query_object != null)
			{
				string content = JsonConvert.SerializeObject(RuntimeHelpers.GetObjectValue(query_object), (Formatting)1);
				StringContent content2 = new StringContent(content, Encoding.UTF8, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(25802));
				result = httpClient.PostAsync(new Uri(link), content2).GetAwaiter().GetResult();
			}
			else
			{
				result = httpClient.PostAsync(new Uri(link), null).GetAwaiter().GetResult();
			}
			if (!Conversions.ToBoolean(NewLateBinding.LateGet(result, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26152), new object[0], null, null, null)))
			{
				RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(result, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26194), new object[0], null, null, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26212), new object[0], null, null, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26250), new object[0], null, null, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26274), new object[0], null, null, null));
				result2 = "";
			}
			else
			{
				object objectValue = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(NewLateBinding.LateGet(result, null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26194), new object[0], null, null, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26212), new object[0], null, null, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26250), new object[0], null, null, null), null, LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26274), new object[0], null, null, null));
				JObject val = JObject.Parse(Conversions.ToString(objectValue));
				string text = (string)((JToken)val).SelectToken(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(9310));
				result2 = text;
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result2 = "";
			ProjectData.ClearProjectError();
		}
		return result2;
	}

	public static string Http_OpenAI_Assistant_Get_Request(string link, string apiKey)
	{
		HttpClientHandler httpClientHandler = new HttpClientHandler();
		httpClientHandler.UseDefaultCredentials = true;
		ServicePointManager.Expect100Continue = true;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
		HttpClient httpClient = new HttpClient(httpClientHandler);
		httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26010), apiKey);
		httpClient.DefaultRequestHeaders.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26096), LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26122));
		string result2;
		try
		{
			HttpResponseMessage result = httpClient.GetAsync(new Uri(link)).GetAwaiter().GetResult();
			if (!result.IsSuccessStatusCode)
			{
				result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				result2 = "";
			}
			else
			{
				string result3 = result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				result2 = result3;
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result2 = "";
			ProjectData.ClearProjectError();
		}
		return result2;
	}

	public static string Http_OpenAI_Get_Request(string link, string apiKey)
	{
		HttpClientHandler httpClientHandler = new HttpClientHandler();
		httpClientHandler.UseDefaultCredentials = true;
		ServicePointManager.Expect100Continue = true;
		ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
		HttpClient httpClient = new HttpClient(httpClientHandler);
		httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26010), apiKey);
		string result3;
		try
		{
			HttpResponseMessage result = httpClient.GetAsync(new Uri(link)).GetAwaiter().GetResult();
			if (result.IsSuccessStatusCode)
			{
				string result2 = result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				result3 = result2;
			}
			else
			{
				result.Content.ReadAsStringAsync().GetAwaiter().GetResult();
				result3 = "";
			}
		}
		catch (Exception projectError)
		{
			ProjectData.SetProjectError(projectError);
			result3 = "";
			ProjectData.ClearProjectError();
		}
		return result3;
	}

	public static clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Array Http_Get_Soft_Versions(string softname)
	{
		string link = clsSYS_VAR.SYS_SERVER_NAME + LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26510);
		clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Array kCS_DATA_Tag_Array = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Array();
		clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object();
		kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26562), softname);
		string text = Http_Post_Command(link, kCS_DATA_Tag_Object);
		if (Operators.CompareString(text, "", TextCompare: false) == 0 || !clsFunc_JSON.Return_JSON_status_from_result(text))
		{
			return null;
		}
		return clsFunc_JSON.DataTag_JArray_to_Array(clsFunc_JSON.Return_JSON_data_from_result(text));
	}

	public static ArrayList Http_API_Get_Soft_List()
	{
		ArrayList arrayList = new ArrayList();
		string sYS_Link_API_Soft_Get_Softlist_Short = clsSYS_VAR.SYS_Link_API_Soft_Get_Softlist_Short;
		string text = Http_Get_Command(sYS_Link_API_Soft_Get_Softlist_Short);
		if (Operators.CompareString(text, "", TextCompare: false) == 0 || !clsFunc_JSON.Return_JSON_status_from_result(text))
		{
			return arrayList;
		}
		string xobject = clsFunc_JSON.Return_JSON_data_from_result(text);
		clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Array kCS_DATA_Tag_Array = clsFunc_JSON.DataTag_JArray_to_Array(xobject);
		foreach (clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object item in kCS_DATA_Tag_Array.object_array)
		{
			if (Conversions.ToDouble(item.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26582))) == 0.0)
			{
				string value = item.Get_Value_by_Tag(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26606));
				arrayList.Add(value);
			}
		}
		arrayList.Sort();
		return arrayList;
	}

	public static clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object Http_API_Get_Soft_Info(string softname)
	{
		string sYS_Link_API_Soft_Get_SoftInfo = clsSYS_VAR.SYS_Link_API_Soft_Get_SoftInfo;
		clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object kCS_DATA_Tag_Object = new clsKCS_DATA_Tag_v2.KCS_DATA_Tag_Object();
		kCS_DATA_Tag_Object.Add(LetBIuqOruLeKeHSpX0.MWUqsW1pSe(26562), softname);
		string text = Http_Post_Command(sYS_Link_API_Soft_Get_SoftInfo, kCS_DATA_Tag_Object);
		if (Operators.CompareString(text, "", TextCompare: false) != 0 && clsFunc_JSON.Return_JSON_status_from_result(text))
		{
			string xobject = clsFunc_JSON.Return_JSON_data_from_result(text);
			return clsFunc_JSON.DataTag_JObject_to_Object(xobject);
		}
		return null;
	}

	static clsFunc_Net()
	{
		LetBIuqOruLeKeHSpX0.vgMqY7qJ9n();
	}

	internal static bool afgBMC6exu5TPiyD6wl0()
	{
		return OKrNAJ6edWyEJtRXGRMv == null;
	}

	internal static clsFunc_Net NrHZCY6ebcvfc4vCWSRi()
	{
		return OKrNAJ6edWyEJtRXGRMv;
	}
}
