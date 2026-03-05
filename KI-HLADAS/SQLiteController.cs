using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace KI_HLADAS
{
	public class DB_DATA
	{
		public const int COL_COUNT = 129;
		public string[] ColName;
		public string[] ColValue;

		public DB_DATA()
		{
			ColName = new string[COL_COUNT];
			ColValue = new string[COL_COUNT];

			ColName[COL_COUNT - 1] = "SendFlag";
		}
	}
	public class SQLiteController
	{


		public const int SQLITE_INTEGER = 1;
		public const int SQLITE_FLOAT = 2;
		public const int SQLITE_TEXT = 3;
		public const int SQLITE_BLOB = 4;
		public const int SQLITE_NULL = 5;


		static IntPtr _db = IntPtr.Zero;
		/////////////////////////////////////////////////////////////////////////////////////////////////////
		const string DLL = "sqlite3.dll";
		const string TableName = "tMeasurement";

		public const int SQLITE_ROW = 100;
		public const int SQLITE_DONE = 101;

		[DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
		public static extern int sqlite3_open(string file, out IntPtr db);



		[DllImport("sqlite3.dll", CallingConvention = CallingConvention.Cdecl)]
		public static extern int sqlite3_open16(
	[MarshalAs(UnmanagedType.LPWStr)] string file,
	out IntPtr db
);

		[DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
		public static extern int sqlite3_close(IntPtr db);

		[DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
		public static extern int sqlite3_prepare_v2(
			IntPtr db, string sql, int nByte, out IntPtr stmt, IntPtr tail);

		[DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
		public static extern int sqlite3_step(IntPtr stmt);

		[DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr sqlite3_column_text(IntPtr stmt, int col);

		[DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
		public static extern int sqlite3_column_int(IntPtr stmt, int col);

		[DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
		public static extern int sqlite3_column_count(IntPtr stmt);

		[DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr sqlite3_column_name(IntPtr stmt, int col);


		[DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
		public static extern IntPtr sqlite3_column_blob(IntPtr stmt, int col);

		[DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
		public static extern int sqlite3_column_bytes(IntPtr stmt, int col);

		[DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
		public static extern int sqlite3_column_type(IntPtr stmt, int col);

		[DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
		public static extern int sqlite3_bind_blob(
			IntPtr stmt,
			int index,
			byte[] value,
			int n,
			IntPtr destructor
		);


		[DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
		public static extern int sqlite3_exec(
												IntPtr db,
												string sql,
												IntPtr callback,
												IntPtr arg,
												IntPtr errMsg);

		[DllImport(DLL, CallingConvention = CallingConvention.Cdecl)]
		public static extern int sqlite3_finalize(IntPtr stmt);

		/////////////////////////////////////////////////////////////////////////////////////////////////////



		public int Open(String strFile)
		{
			if (_db != IntPtr.Zero)
			{
				sqlite3_close(_db);
				_db = IntPtr.Zero;
			}

			int nRet = sqlite3_open16(strFile, out _db);
			if (nRet != 0)
			{
				sqlite3_close(_db);
				_db = IntPtr.Zero;
				return nRet;
			}

			return 0;
		}

		public string PtrToStringUTF8(IntPtr ptr)
		{
			if (ptr == IntPtr.Zero) return null;

			int len = 0;
			while (Marshal.ReadByte(ptr, len) != 0) len++;

			byte[] buffer = new byte[len];
			Marshal.Copy(ptr, buffer, 0, len);

			return System.Text.Encoding.UTF8.GetString(buffer);
		}
		public string[] GetColumnNames(IntPtr stmt)
		{
			
			int count = sqlite3_column_count(stmt);
			var names = new string[count];

			for (int i = 0; i < count; i++)
			{
				IntPtr ptr = sqlite3_column_name(stmt, i);
				names[i] = PtrToStringUTF8(ptr);
			}
			return names;
		}
		public int Exec( string strSQL)
		{
			if (_db == IntPtr.Zero) return 0;
			int rc = sqlite3_exec(_db, strSQL, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
			return rc;
		}
		//		public List<DB_DATA> LoadData( string strSQL)
		//		{
		//			List<DB_DATA> dbRows = new List<DB_DATA>();

		//			if (_db == IntPtr.Zero)
		//			{
		//				GWA.STM("_db == IntPtr.Zero");
		//				return dbRows;
		//			}

		//			int rc = sqlite3_prepare_v2(_db, strSQL, -1, out var stmt, IntPtr.Zero);
		//			//if (rc != 0)
		////				return dbRows;

		//			int colCount = sqlite3_column_count(stmt);
		//			var colNames = GetColumnNames(stmt);

		//			while (sqlite3_step(stmt) == SQLITE_ROW)
		//			{
		//				DB_DATA dbData = new DB_DATA();




		//				for (int i = 0; i < colCount; i++)
		//				{

		//					int type = sqlite3_column_type(stmt, i);

		//					if(type == SQLITE_BLOB)
		//					{
		//						IntPtr ptr = sqlite3_column_blob(stmt, i);
		//						int len = sqlite3_column_bytes(stmt, i);
		//						byte[] blob = new byte[len];
		//						Marshal.Copy(ptr, blob, 0, len);



		//						string value;

		//						if (ptr == IntPtr.Zero)
		//						{
		//							//value = "";
		//							value = null;
		//						}
		//						else
		//						{
		//							value = BitConverter.ToString(blob).Replace("-", " ");
		//						}

		//						dbData.ColName[i] = colNames[i];
		//						dbData.ColValue[i] = value;

		//					}
		//					else
		//					{
		//						IntPtr ptr = sqlite3_column_text(stmt, i);
		//						string value;

		//						if (ptr == IntPtr.Zero)
		//						{
		//							//value = "";
		//							value = null;
		//						}
		//						else
		//						{
		//							value = PtrToStringUTF8(ptr);
		//						}

		//						dbData.ColName[i] = colNames[i];
		//						dbData.ColValue[i] = value;
		//					}


		//				}

		//				dbRows.Add(dbData);
		//			}

		//			sqlite3_finalize(stmt);
		//			return dbRows;
		//		}
		public List<DB_DATA> LoadData(string strSQL)
		{
			List<DB_DATA> dbRows = new List<DB_DATA>();

			if (_db == IntPtr.Zero)
			{
				GWA.STM("_db == IntPtr.Zero");
				return dbRows;
			}

			int rc = sqlite3_prepare_v2(_db, strSQL, -1, out var stmt, IntPtr.Zero);
			if (rc != 0)
				return dbRows;

			int colCount = sqlite3_column_count(stmt);
			var colNames = GetColumnNames(stmt);

			while (sqlite3_step(stmt) == SQLITE_ROW)
			{
				DB_DATA dbData = new DB_DATA();

				for (int i = 0; i < colCount; i++)
				{
					dbData.ColName[i] = colNames[i];

					int type = sqlite3_column_type(stmt, i);

					switch (type)
					{
						case SQLITE_NULL:
							dbData.ColValue[i] = null;
							break;

						case SQLITE_BLOB:
							{

								GWA.STM("BLOB DATA");
								IntPtr ptr = sqlite3_column_blob(stmt, i);
								int len = sqlite3_column_bytes(stmt, i);

								if (ptr == IntPtr.Zero || len <= 0)
								{
									dbData.ColValue[i] = null;
									GWA.STM("NULL DATA");
								}
								else
								{
									byte[] blob = new byte[len];
									Marshal.Copy(ptr, blob, 0, len);

									// ✔ 디버그용 HEX 문자열
									dbData.ColValue[i] = BitConverter
															.ToString(blob)
															.Replace("-", " ");

									dbData.ColValue[i] = Convert.ToBase64String(blob);
									dbData.ColValue[i] = Encoding.UTF8.GetString(blob);
								}
								break;
							}

						case SQLITE_TEXT:
							{
								IntPtr ptr = sqlite3_column_text(stmt, i);
								int len = sqlite3_column_bytes(stmt, i);
								dbData.ColValue[i] = ptr == IntPtr.Zero
									? null
									: PtrToStringUTF8(ptr);


								byte[] blob = new byte[len];
								Marshal.Copy(ptr, blob, 0, len);

								if(len > 0)
								{
									//if(blob[0] > 128)
									{
										dbData.ColValue[i] = Convert.ToBase64String(blob);
										//dbData.ColValue[i] = Encoding.UTF8.GetString(blob);

										dbData.ColValue[i] = BitConverter
																	.ToString(blob)
																	.Replace("-", " ");

										dbData.ColValue[i] = Encoding.GetEncoding("euc-kr").GetString(blob);

									}

								}


								break;
							}

						case SQLITE_INTEGER:
						case SQLITE_FLOAT:
						default:
							{
								// 숫자도 TEXT로 안전 변환
								IntPtr ptr = sqlite3_column_text(stmt, i);
								dbData.ColValue[i] = ptr == IntPtr.Zero
									? null
									: PtrToStringUTF8(ptr);
								break;
							}
					}
				}

				dbRows.Add(dbData);
			}

			sqlite3_finalize(stmt);
			return dbRows;
		}
		public string EscapeSql(string value)
		{
			return value.Replace("'", "''");
		}

        public int UpdateSendFlag(string strKey)
        {
            if (_db == IntPtr.Zero) return 0;
            if (string.IsNullOrEmpty(strKey)) return 0;
			int nTemp = Int32.Parse(strKey);
            string sql = $@"
				UPDATE {TableName}
				SET cNotUsed = 'Y'
				WHERE cKey = {nTemp} ;
			";
			GWA.STM(sql);
            int rc = sqlite3_exec(_db, sql, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
            return rc;
        }
        public int GetNextCKey()
        {
            if (_db == IntPtr.Zero) return 1;

            int nextKey = 1;
            IntPtr stmt;

            string sql = "SELECT IFNULL(MAX(cKey), 0) FROM tMeasurement;";

            if (sqlite3_prepare_v2(_db, sql, -1, out stmt, IntPtr.Zero) == 0)
            {
                if (sqlite3_step(stmt) == SQLITE_ROW)
                {
                    int maxKey = sqlite3_column_int(stmt, 0);
                    nextKey = maxKey + 1;
                }
            }

            sqlite3_finalize(stmt);
            return nextKey;
        }
		public String GetSeqNo(String strVehicleNum)
		{
			if (_db == IntPtr.Zero) return "";

			String strSeqNo = "";
			IntPtr stmt;

			string sql = "SELECT cSeqNo FROM Mes219Data WHERE cVehicleNum = '" + strVehicleNum + "';";

			GWA.STM(sql);

			if (sqlite3_prepare_v2(_db, sql, -1, out stmt, IntPtr.Zero) == 0)
			{
				if (sqlite3_step(stmt) == SQLITE_ROW)
				{
					IntPtr ptr = sqlite3_column_text(stmt, 0);
					int len = sqlite3_column_bytes(stmt, 0);
					strSeqNo = ptr == IntPtr.Zero
						? null
						: PtrToStringUTF8(ptr);


					byte[] blob = new byte[len];
					Marshal.Copy(ptr, blob, 0, len);

					if (len > 0)
					{
	
						strSeqNo = Encoding.GetEncoding("euc-kr").GetString(blob);
	
					}


				}
			}

			sqlite3_finalize(stmt);
			return strSeqNo;
		}
		public String GetFuel(String strVehicleNum)
		{
			if (_db == IntPtr.Zero) return "";

			String strFuel = "";
			String str219Data = "";
			IntPtr stmt;

			string sql = "SELECT c219Data FROM Mes219Data WHERE cVehicleNum = '" + strVehicleNum + "';";
			GWA.STM(sql);
			if (sqlite3_prepare_v2(_db, sql, -1, out stmt, IntPtr.Zero) == 0)
			{
				if (sqlite3_step(stmt) == SQLITE_ROW)
				{
					IntPtr ptr = sqlite3_column_text(stmt, 0);
					int len = sqlite3_column_bytes(stmt, 0);
					str219Data = ptr == IntPtr.Zero
						? null
						: PtrToStringUTF8(ptr);


					byte[] blob = new byte[len];
					Marshal.Copy(ptr, blob, 0, len);

					if (len > 0)
					{

						str219Data = Encoding.GetEncoding("euc-kr").GetString(blob);
						strFuel = str219Data.Substring(40, 1);
					}


				}
			}

			sqlite3_finalize(stmt);

			HashSet<string> fuelCodes = new HashSet<string> { "9", "I", "J", "Q", "X", "Z" };

			if (string.IsNullOrWhiteSpace(strFuel))
			{
				strFuel = "I";
			}
			else if (fuelCodes.Contains(strFuel))
			{
				//strFuel = "FCEV";
				strFuel = "F";
			}
			else
			{
				//strFuel = "ICE";
				strFuel = "I";
			}

			return strFuel;
		}
		public int InsertRow(DB_DATA row)
        {
            if (_db == IntPtr.Zero) return 0;
            if (row == null) return 0;

            StringBuilder colBuilder = new StringBuilder();
            StringBuilder valBuilder = new StringBuilder();

            for (int i = 0; i < DB_DATA.COL_COUNT; i++)
            {
                if (string.IsNullOrEmpty(row.ColName[i]))
                    continue;

                if (colBuilder.Length > 0)
                {
                    colBuilder.Append(", ");
                    valBuilder.Append(", ");
                }

                colBuilder.Append(row.ColName[i]);

                if (row.ColValue[i] == null)
                {
                    valBuilder.Append("NULL");
                }
                else
                {
                    valBuilder.Append("'");
                    valBuilder.Append(EscapeSql(row.ColValue[i]));
                    valBuilder.Append("'");
                }
            }

            string sql =
                $"INSERT INTO {TableName} ({colBuilder}) VALUES ({valBuilder});";

            int rc = sqlite3_exec(_db, sql, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
            return rc;
        }

        public int DeleteRows(List<DB_DATA> dbRows)
        {
            if (_db == IntPtr.Zero) return 0;
            if (dbRows == null || dbRows.Count == 0)
                return 0;

            // 트랜잭션 시작
            sqlite3_exec(_db, "BEGIN TRANSACTION;", IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);

            foreach (var row in dbRows)
            {

				string sql =$"Delete from {TableName} where cKey = {row.ColValue[0]}" ;
                int rc = sqlite3_exec(_db, sql, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
                Console.WriteLine(sql);
                
            }

            // 트랜잭션 커밋
            sqlite3_exec(_db, "COMMIT;", IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
            return 0;
        }



        public int InsertRows(List<DB_DATA> dbRows)
		{
			if (_db == IntPtr.Zero) return 0;
			if (dbRows == null || dbRows.Count == 0)
				return 0;

			// 트랜잭션 시작
			sqlite3_exec(_db, "BEGIN TRANSACTION;", IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);

			foreach (var row in dbRows)
			{
				StringBuilder colBuilder = new StringBuilder();
				StringBuilder valBuilder = new StringBuilder();

				for (int i = 0; i < DB_DATA.COL_COUNT; i++)
				{
					if (string.IsNullOrEmpty(row.ColName[i]))
						continue;

					if (colBuilder.Length > 0)
					{
						colBuilder.Append(", ");
						valBuilder.Append(", ");
					}

					colBuilder.Append(row.ColName[i]);

					if (row.ColValue[i] == null)
					{
						valBuilder.Append("NULL");
					}
					else
					{
						valBuilder.Append("'");
						valBuilder.Append(EscapeSql(row.ColValue[i]));
						valBuilder.Append("'");
					}
				}

				string sql =
					$"INSERT INTO {TableName} ({colBuilder}) VALUES ({valBuilder});";
				Console.WriteLine(sql);
				int rc = sqlite3_exec(_db, sql, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
				if (rc != 0)
				{
					sqlite3_exec(_db, "ROLLBACK;", IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
					return rc;
				}
			}

			// 트랜잭션 커밋
			sqlite3_exec(_db, "COMMIT;", IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
			return 0;
		}


		public String IsTable(String strTableName)
		{
			
			if (_db == IntPtr.Zero) return "";

			String strIsTable = "N";
			IntPtr stmt;

			String strSQL = "SELECT name FROM sqlite_master WHERE type = 'table'  AND name = '" + strTableName + "'";

			GWA.STM(strSQL);

			if (sqlite3_prepare_v2(_db, strSQL, -1, out stmt, IntPtr.Zero) == 0)
			{
				if (sqlite3_step(stmt) == SQLITE_ROW)
				{
					strIsTable = "Y";
				}
			}

			sqlite3_finalize(stmt);
			return strIsTable;
		}


		public void Close()
		{
			if (_db != IntPtr.Zero)
			{
				sqlite3_close(_db);
				_db = IntPtr.Zero;
			}
		}


	}
}
