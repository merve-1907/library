using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace LibraryOtomation
{
	/// <summary>
	/// Information about a signed-in user (Users + Roles tables).
	/// </summary>
	internal class UserInfo
	{
		public int UserId { get; set; }
		public string FullName { get; set; }
		public string Email { get; set; }
		public int RoleId { get; set; }
		public string RoleName { get; set; }
		public int MemberRuleId { get; set; }
		public bool MustChangePassword { get; set; }
	}

	/// <summary>
	/// All database connection and query code lives here.
	/// Every method opens and closes its own connection and uses parameterized SQL.
	/// </summary>
	internal static class DatabaseFunctions
	{
		private const string ConnectionStringName = "LibraryDb";

		// SQL Server error numbers that mean "could not reach / log in to the database"
		private static readonly int[] ConnectionErrorNumbers = { -2, -1, 2, 53, 4060, 18456 };

		#region Connection

		private static string ConnectionString
		{
			get
			{
				ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings[ConnectionStringName];
				if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
					throw new InvalidOperationException("App.config dosyasında '" + ConnectionStringName + "' bağlantı ayarı bulunamadı.");
				return settings.ConnectionString;
			}
		}

		public static SqlConnection GetConnection()
		{
			return new SqlConnection(ConnectionString);
		}

		public static bool TestConnection(out string errorMessage)
		{
			try
			{
				using (SqlConnection connection = GetConnection())
				{
					connection.Open();
				}
				errorMessage = null;
				return true;
			}
			catch (Exception ex)
			{
				errorMessage = GetErrorMessage(ex);
				return false;
			}
		}

		#endregion

		#region Core helpers

		/// <summary>Creates a parameter; null values are sent as DBNull.</summary>
		public static SqlParameter Param(string name, object value)
		{
			return new SqlParameter(name, value ?? DBNull.Value);
		}

		private static SqlCommand CreateCommand(SqlConnection connection, string commandText, CommandType commandType, SqlParameter[] parameters)
		{
			SqlCommand command = new SqlCommand(commandText, connection);
			command.CommandType = commandType;
			if (parameters != null)
				command.Parameters.AddRange(parameters);
			return command;
		}

		private static DataTable Fill(string commandText, CommandType commandType, SqlParameter[] parameters)
		{
			using (SqlConnection connection = GetConnection())
			using (SqlCommand command = CreateCommand(connection, commandText, commandType, parameters))
			using (SqlDataAdapter adapter = new SqlDataAdapter(command))
			{
				DataTable table = new DataTable();
				adapter.Fill(table);
				return table;
			}
		}

		private static int NonQuery(string commandText, CommandType commandType, SqlParameter[] parameters)
		{
			using (SqlConnection connection = GetConnection())
			using (SqlCommand command = CreateCommand(connection, commandText, commandType, parameters))
			{
				connection.Open();
				return command.ExecuteNonQuery();
			}
		}

		/// <summary>Runs a SELECT and returns the result as a DataTable (can be bound to a DataGridView).</summary>
		public static DataTable ExecuteQuery(string sql, params SqlParameter[] parameters)
		{
			return Fill(sql, CommandType.Text, parameters);
		}

		/// <summary>Runs INSERT/UPDATE/DELETE and returns the number of affected rows.</summary>
		public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
		{
			return NonQuery(sql, CommandType.Text, parameters);
		}

		/// <summary>Returns the first column of the first row (or null).</summary>
		public static object ExecuteScalar(string sql, params SqlParameter[] parameters)
		{
			using (SqlConnection connection = GetConnection())
			using (SqlCommand command = CreateCommand(connection, sql, CommandType.Text, parameters))
			{
				connection.Open();
				object result = command.ExecuteScalar();
				return result == DBNull.Value ? null : result;
			}
		}

		/// <summary>Runs a stored procedure that returns rows.</summary>
		public static DataTable ExecuteStoredProcedure(string procedureName, params SqlParameter[] parameters)
		{
			return Fill(procedureName, CommandType.StoredProcedure, parameters);
		}

		/// <summary>Runs a stored procedure that does not return rows.</summary>
		public static int ExecuteStoredProcedureNonQuery(string procedureName, params SqlParameter[] parameters)
		{
			return NonQuery(procedureName, CommandType.StoredProcedure, parameters);
		}

		#endregion

		#region Passwords

		/// <summary>
		/// SHA-256 of the UTF-16 bytes, as uppercase hex.
		/// Same result as HASHBYTES('SHA2_256', N'...') in SQL Server, which the seed data uses.
		/// </summary>
		public static string HashPassword(string plainText)
		{
			using (SHA256 sha = SHA256.Create())
			{
				byte[] bytes = sha.ComputeHash(Encoding.Unicode.GetBytes(plainText ?? string.Empty));
				StringBuilder builder = new StringBuilder(bytes.Length * 2);
				foreach (byte b in bytes)
					builder.Append(b.ToString("X2"));
				return builder.ToString();
			}
		}

		private static string NormalizeEmail(string email)
		{
			return (email ?? string.Empty).Trim().ToLowerInvariant();
		}

		#endregion

		#region Authentication / account

		/// <summary>Returns the user if the email/password are correct and the account is active, otherwise null.</summary>
		public static UserInfo Login(string email, string password)
		{
			const string sql = @"SELECT u.UserId, u.FullName, u.Email, u.RoleId, r.RoleName, u.MemberRuleId, u.MustChangePassword
								 FROM dbo.Users u
								 INNER JOIN dbo.Roles r ON u.RoleId = r.RoleId
								 WHERE u.Email = @Email AND u.PasswordHash = @PasswordHash AND u.IsActive = 1";

			DataTable table = ExecuteQuery(sql,
				Param("@Email", NormalizeEmail(email)),
				Param("@PasswordHash", HashPassword(password)));

			if (table.Rows.Count == 0)
				return null;

			DataRow row = table.Rows[0];
			return new UserInfo
			{
				UserId = Convert.ToInt32(row["UserId"]),
				FullName = Convert.ToString(row["FullName"]),
				Email = Convert.ToString(row["Email"]),
				RoleId = Convert.ToInt32(row["RoleId"]),
				RoleName = Convert.ToString(row["RoleName"]),
				MemberRuleId = Convert.ToInt32(row["MemberRuleId"]),
				MustChangePassword = Convert.ToBoolean(row["MustChangePassword"])
			};
		}

		/// <summary>Self-registration with a school e-mail. Returns the new UserId.</summary>
		public static int RegisterMember(string fullName, string email, string password, string studentOrStaffNo = null, string phone = null)
		{
			DataTable table = ExecuteStoredProcedure("dbo.sp_RegisterMember",
				Param("@FullName", fullName),
				Param("@Email", email),
				Param("@PasswordHash", HashPassword(password)),
				Param("@StudentOrStaffNo", studentOrStaffNo),
				Param("@Phone", phone));

			return Convert.ToInt32(table.Rows[0]["NewUserId"]);
		}

		/// <summary>Stores a (hashed) reset code for the user. Sending the code by e-mail is up to the caller.</summary>
		public static void RequestPasswordReset(string email, string code, int validMinutes = 5)
		{
			ExecuteStoredProcedureNonQuery("dbo.sp_RequestPasswordReset",
				Param("@Email", email),
				Param("@CodeHash", HashPassword(code)),
				Param("@ValidMinutes", validMinutes));
		}

		public static void ResetPasswordByCode(string email, string code, string newPassword)
		{
			ExecuteStoredProcedureNonQuery("dbo.sp_ResetPasswordByCode",
				Param("@Email", email),
				Param("@CodeHash", HashPassword(code)),
				Param("@NewPasswordHash", HashPassword(newPassword)));
		}

		/// <summary>Changes e-mail, password and/or phone. Pass null for anything that should not change.</summary>
		public static void UpdateAccountCredentials(int userId, string currentPassword, string newEmail = null, string newPassword = null, string phone = null)
		{
			ExecuteStoredProcedureNonQuery("dbo.sp_UpdateAccountCredentials",
				Param("@UserId", userId),
				Param("@CurrentPasswordHash", HashPassword(currentPassword)),
				Param("@NewEmail", newEmail),
				Param("@NewPasswordHash", string.IsNullOrEmpty(newPassword) ? null : HashPassword(newPassword)),
				Param("@Phone", phone));
		}

		#endregion

		#region Catalog

		public static DataTable GetCategories()
		{
			return ExecuteQuery("SELECT CategoryId, CategoryName, ParentCategoryId FROM dbo.Categories ORDER BY CategoryName");
		}

		/// <summary>Searches title, author, publisher, ISBN/ISSN and barcode. An empty keyword returns everything.</summary>
		public static DataTable SearchCatalog(string keyword)
		{
			const string sql = @"SELECT * FROM dbo.vw_CatalogSearch
								 WHERE @Keyword = N''
									OR Title LIKE @Pattern OR Author LIKE @Pattern OR Publisher LIKE @Pattern
									OR ISBN_ISSN LIKE @Pattern OR Barcode LIKE @Pattern
								 ORDER BY Title";

			string trimmed = (keyword ?? string.Empty).Trim();
			return ExecuteQuery(sql,
				Param("@Keyword", trimmed),
				Param("@Pattern", "%" + trimmed + "%"));
		}

		#endregion

		#region Loans

		public static void CreateLoan(string barcode, int userId, int issuedByUserId)
		{
			ExecuteStoredProcedureNonQuery("dbo.sp_CreateLoan",
				Param("@Barcode", barcode),
				Param("@UserId", userId),
				Param("@IssuedByUserId", issuedByUserId));
		}

		public static void RenewLoan(int loanId, int userId)
		{
			ExecuteStoredProcedureNonQuery("dbo.sp_RenewLoan",
				Param("@LoanId", loanId),
				Param("@UserId", userId));
		}

		public static void ReturnLoan(int loanId, int returnedByUserId, bool isDamaged = false, string damageNote = null)
		{
			ExecuteStoredProcedureNonQuery("dbo.sp_ReturnLoan",
				Param("@LoanId", loanId),
				Param("@ReturnedByUserId", returnedByUserId),
				Param("@IsDamaged", isDamaged),
				Param("@DamageNote", damageNote));
		}

		/// <summary>Active (not returned) loans of a user, including overdue days and calculated late fine.</summary>
		public static DataTable GetActiveLoansByUser(int userId)
		{
			return ExecuteQuery("SELECT * FROM dbo.vw_LoansCalculation WHERE UserId = @UserId AND ReturnDate IS NULL ORDER BY DueDate",
				Param("@UserId", userId));
		}

		public static DataTable GetAllActiveLoans()
		{
			return ExecuteQuery("SELECT * FROM dbo.vw_LoansCalculation WHERE ReturnDate IS NULL ORDER BY DueDate");
		}

		#endregion

		#region Fines / reservations

		public static DataTable GetFinesByUser(int userId)
		{
			const string sql = @"SELECT f.FineId, f.LoanId, r.Title, f.FineType, f.LateDays, f.Amount, f.IsPaid, f.PaidAt, f.CreatedAt
								 FROM dbo.Fines f
								 LEFT JOIN dbo.Loans l ON f.LoanId = l.LoanId
								 LEFT JOIN dbo.PhysicalCopies pc ON l.CopyId = pc.CopyId
								 LEFT JOIN dbo.Resources r ON pc.ResourceId = r.ResourceId
								 WHERE f.UserId = @UserId
								 ORDER BY f.CreatedAt DESC";
			return ExecuteQuery(sql, Param("@UserId", userId));
		}

		public static decimal GetUnpaidFineTotal(int userId)
		{
			object result = ExecuteScalar("SELECT SUM(Amount) FROM dbo.Fines WHERE UserId = @UserId AND IsPaid = 0",
				Param("@UserId", userId));
			return result == null ? 0m : Convert.ToDecimal(result);
		}

		public static DataTable GetReservationsByUser(int userId)
		{
			const string sql = @"SELECT rv.ReservationId, rv.ResourceId, r.Title, r.Author, rv.AssignedCopyId,
										rv.ReservedAt, rv.ReadyUntil, rv.Status
								 FROM dbo.Reservations rv
								 INNER JOIN dbo.Resources r ON rv.ResourceId = r.ResourceId
								 WHERE rv.UserId = @UserId
								 ORDER BY rv.ReservedAt DESC";
			return ExecuteQuery(sql, Param("@UserId", userId));
		}

		#endregion

		#region Lookups / maintenance

		public static DataTable GetRoles()
		{
			return ExecuteQuery("SELECT RoleId, RoleName, Description FROM dbo.Roles ORDER BY RoleId");
		}

		public static DataTable GetMemberRules()
		{
			return ExecuteQuery("SELECT * FROM dbo.MemberRules ORDER BY MemberRuleId");
		}

		/// <summary>Queues due-date reminders and overdue fine e-mails.</summary>
		public static void ProcessNotificationsAndLostItems()
		{
			ExecuteStoredProcedureNonQuery("dbo.sp_ProcessNotificationsAndLostItems");
		}

		#endregion

		#region Errors

		/// <summary>Turns an exception into a message that can be shown to the user.</summary>
		public static string GetErrorMessage(Exception ex)
		{
			SqlException sqlEx = ex as SqlException;
			if (sqlEx != null)
			{
				// Business rule errors raised by the stored procedures (THROW 50001, ...)
				if (sqlEx.Number >= 50000)
					return sqlEx.Message;

				if (Array.IndexOf(ConnectionErrorNumbers, sqlEx.Number) >= 0)
					return "Veritabanına bağlanılamadı. SQL Server'ın çalıştığından ve App.config içindeki bağlantı ayarlarının doğru olduğundan emin olun.";

				return "Veritabanı hatası: " + sqlEx.Message;
			}

			return ex.Message;
		}

		#endregion
	}
}
